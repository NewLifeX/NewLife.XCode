#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
PROJECT="$ROOT/Samples/MobileSmoke/MobileSmoke.csproj"
CONFIGURATION="${CONFIGURATION:-Release}"
RUNTIME="${RUNTIME:-iossimulator-arm64}"
BUNDLE_ID="com.newlife.smoke.xcode"
TIMEOUT="${TIMEOUT:-180}"
ARTIFACTS="$ROOT/Bin/MobileSmoke/artifacts"

# macOS runner 不提供 GNU timeout；用 Python 子进程超时封装，避免命令缺失或卡死。
run_with_timeout() {
  local seconds="$1"
  shift
  python3 -c '
import subprocess, sys
seconds = int(sys.argv[1])
command = sys.argv[2:]
try:
    result = subprocess.run(command, timeout=seconds)
except subprocess.TimeoutExpired:
    print(f"Timed out after {seconds}s: {command}", file=sys.stderr)
    sys.exit(124)
sys.exit(result.returncode)
' "$seconds" "$@"
}

mkdir -p "$ARTIFACTS"
# 整个冒烟有硬时限，不能把构建遗留的文件当作本次结果
rm -f "$ARTIFACTS/ios-smoke.json"
SIM_BOOTED=0
collect_logs() {
  if [ -n "${UDID:-}" ] && [ "$SIM_BOOTED" = 1 ]; then
    run_with_timeout 60 xcrun simctl spawn "$UDID" log show --last 3m --style compact --predicate 'process == "MobileSmoke"' > "$ARTIFACTS/ios.log" 2>&1 || true
  fi
}
trap collect_logs EXIT

# 模拟器冒烟使用工具链提供的 CoreCLR 执行路径（锁定 Xcode 27.2 对应的 workload）；iOS 原生 AOT 由 AotSmoke 的设备构建覆盖
dotnet build "$PROJECT" -c "$CONFIGURATION" -f net11.0-ios -p:MobileSmokeTarget=ios -p:RuntimeIdentifier="$RUNTIME" -p:UseMonoRuntime=false -p:PublishReadyToRun=false -p:EnableAssemblyILStripping=false --nologo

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
if [ -n "${SIM_UDID:-}" ]; then
  UDID="$SIM_UDID"
else
  DEVICES="$(run_with_timeout 30 xcrun simctl list devices available)"
  echo "Available iPhone simulators:"
  printf '%s\n' "$DEVICES" | awk '/iPhone/ { print }'
  UDID="$(printf '%s\n' "$DEVICES" | awk -F '[()]' '/iPhone/ && /Booted/ { print $2; exit }')"
  if [ -z "$UDID" ]; then
    UDID="$(printf '%s\n' "$DEVICES" | awk -F '[()]' '/iPhone/ { print $2; exit }')"
  fi
fi
if [ -z "$UDID" ]; then
  echo "No iPhone simulator available."
  exit 1
fi
echo "Simulator: $UDID, bundle: $BUNDLE_ID"
echo "Booting simulator..."
run_with_timeout 180 xcrun simctl boot "$UDID" 2>/dev/null || true
SIM_BOOTED=1
run_with_timeout 600 xcrun simctl bootstatus "$UDID" -b
echo "Installing app..."
run_with_timeout 300 xcrun simctl install "$UDID" "$APP"
run_with_timeout 30 xcrun simctl terminate "$UDID" "$BUNDLE_ID" 2>/dev/null || true
echo "Launching app..."
run_with_timeout 120 xcrun simctl launch "$UDID" "$BUNDLE_ID"
DEADLINE=$((SECONDS + TIMEOUT))
RESULT=""
while [ "$SECONDS" -lt "$DEADLINE" ]; do
  DATA_DIR="$(run_with_timeout 15 xcrun simctl get_app_container "$UDID" "$BUNDLE_ID" data 2>/dev/null || true)"
  if [ -n "$DATA_DIR" ]; then
    RESULT="$(run_with_timeout 15 find "$DATA_DIR" -name smoke.json -print -quit 2>/dev/null || true)"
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
