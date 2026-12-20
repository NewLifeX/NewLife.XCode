#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
PROJECT="$ROOT/Samples/MobileSmoke/MobileSmoke.csproj"
CONFIGURATION="${CONFIGURATION:-Release}"
RUNTIME="${RUNTIME:-iossimulator-arm64}"
BUNDLE_ID="com.newlife.smoke.xcode"
TIMEOUT="${TIMEOUT:-180}"
ARTIFACTS="$ROOT/Bin/MobileSmoke/artifacts"

mkdir -p "$ARTIFACTS"
# 整个冒烟有硬时限，不能把构建遗留的文件当作本次结果
rm -f "$ARTIFACTS/ios-smoke.json"
trap 'if [ -n "${UDID:-}" ]; then xcrun simctl spawn "$UDID" log show --last 3m --style compact --predicate '\''process == "MobileSmoke"'\'' > "$ARTIFACTS/ios.log" 2>&1 || true; fi' EXIT

# 模拟器冒烟使用工具链提供的 CoreCLR；iOS 原生 AOT 由 AotSmoke 的设备构建覆盖
dotnet build "$PROJECT" -c "$CONFIGURATION" -f net10.0-ios -p:MobileSmokeTarget=ios -p:RuntimeIdentifier="$RUNTIME" -p:UseMonoRuntime=true -p:PublishReadyToRun=false -p:RunAotCompilation=false -p:EnableAssemblyILStripping=false --nologo

APP="$(find "$ROOT/Bin/MobileSmoke" -maxdepth 6 -name "*.app" -print -quit)"
if [ -z "$APP" ]; then
  echo "iOS app bundle not found."
  exit 1
fi

APP_PLIST="$APP/Info.plist"
if [ ! -f "$APP_PLIST" ]; then
  echo "iOS app plist not found: $APP_PLIST"
  exit 1
fi
BUNDLE_ID="$(/usr/libexec/PlistBuddy -c 'Print :CFBundleIdentifier' "$APP_PLIST")"
UDID="${SIM_UDID:-$(xcrun simctl list devices available | awk -F '[()]' '/iPhone/ {print $2; exit}')}"
if [ -z "$UDID" ]; then
  echo "No iPhone simulator available."
  exit 1
fi
DEADLINE=$((SECONDS + TIMEOUT))

echo "Simulator: $UDID, bundle: $BUNDLE_ID"
xcrun simctl boot "$UDID" 2>/dev/null || true
timeout 120 xcrun simctl bootstatus "$UDID" -b
timeout 30 xcrun simctl install "$UDID" "$APP"
xcrun simctl terminate "$UDID" "$BUNDLE_ID" 2>/dev/null || true
timeout 30 xcrun simctl launch "$UDID" "$BUNDLE_ID"
RESULT=""
while [ "$SECONDS" -lt "$DEADLINE" ]; do
  DATA_DIR="$(xcrun simctl get_app_container "$UDID" "$BUNDLE_ID" data 2>/dev/null || true)"
  if [ -n "$DATA_DIR" ]; then
    RESULT="$(find "$DATA_DIR" -name smoke.json -print -quit 2>/dev/null || true)"
    if [ -n "$RESULT" ]; then break; fi
  fi
  sleep 1
done
if [ -z "$RESULT" ]; then
  echo "smoke.json not found after launch (${TIMEOUT}s)."
  exit 1
fi
cp "$RESULT" "$ARTIFACTS/ios-smoke.json"
cat "$RESULT"
if ! python3 -c 'import json, sys; r = json.load(open(sys.argv[1])); sys.exit(not (r.get("pass", 0) > 0 and r.get("fail") == 0))' "$RESULT"; then
  echo "iOS smoke failed or had no successful checks."
  exit 1
fi
echo "iOS smoke passed."
