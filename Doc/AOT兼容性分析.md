# NewLife.XCode AOT 兼容性分析

> 基线：v12.4（依赖 NewLife.Core 12.1.2026.1201、NewLife.MySql 1.7.2026.1201）｜更新：2026-12-09
> 验证方式：分析器（net8.0/net10.0 常驻 `IsAotCompatible`）+ NativeAOT 真实发布 + 原生运行冒烟（win-x64/linux-x64/linux-arm64，.NET 10；linux-la64 QEMU JIT）
> 冒烟工程：`AotSmoke/`（18 场景 JIT/AOT 双跑，`.github/workflows/aot.yml` 自动执行）
> 下游接入：见 [§7 下游接入指南](#7-下游接入指南)，含手工注册 `DbProviderFactory` 与驱动包选型

---

## 1. 支持现状

- 目标框架：`net45;net461;netstandard2.0;netstandard2.1;net8.0;net10.0;net11.0`，net8+ 常驻 `IsAotCompatible`
- 适配包：`XCode.TDengine`/`XCode.Presto` 已补 `net8.0;net10.0` 目标并启用 `IsAotCompatible`，纳入分析器门禁
- 库内 AOT/裁剪分析器告警 **0 条**（XCode net8.0/net10.0/net11.0 + 两个适配包 net10.0），CI 以 `-warnaserror` 硬约束防回归
- NativeAOT 发布：XCode 源侧告警 **0 条**；原生运行冒烟 **18/18 全通过**（MySQL/SqlServer 场景在提供 `XCode_mysql`/`XCode_sqlserver` 环境变量时执行，否则跳过）
- 驱动工厂手工注册：`DbFactory.RegisterFactory(DatabaseType, DbProviderFactory)`，AOT 下推荐的首选接入方式（见 §7.3）
- 驱动侧告警：发布时 `NewLife.MySql`（`MySqlDataAdapter.Update`）、`MySql.Data`、`System.Data.SqlClient` 与 `System.Configuration.ConfigurationManager` 会报其程序集自身的 IL2104/IL3053 告警，属驱动内部未标注裁剪语义的既有代码，不涉及 XCode 使用路径

---

## 2. 已支持功能（NativeAOT 原生实测）

| 功能 | 说明 |
|------|------|
| 实体属性/索引器 | 生成代码静态访问（`this[name]` switch） |
| 实体元数据 `Meta.Table` | 字段扫描完整（`DynamicallyAccessedMembers` 保留注解传导） |
| 实体工厂 `Meta.Factory` | `Create()` 可用（静态工厂路径） |
| 实体行映射 | `Accessor.LoadData<T>`（DataTable → 实体列表） |
| 实体 CRUD | NovaDb 嵌入库：建表/Insert/FindByKey/Update/Delete |
| 表达式查询 | `FindAll(_.Field == value)` 等 WhereExpression 条件 |
| 实体 LINQ（IQueryable） | Where/OrderBy/Skip/Take/First/Count；闭包变量与方法调用求值（AOT 下运行时解释器回退） |
| 实体列表转字典 | `ToDictionary()`（运行时构造 `Dictionary<主键类型, 实体类型>`） |
| 泛型属性拷贝 | `DataConversion.CopyProperty<TSource,TTarget>`（AOT/裁剪下自动保留源与目标的公开属性） |
| 实体缓存 | `FindAllWithCache` |
| SQLite 嵌入库 | Microsoft.Data.Sqlite（SQLitePCLRaw）路线：建表/CRUD/反向工程；System.Data.SQLite 为混合编译不支持 AOT |
| MySQL 真库（NewLife.MySql） | NewLife.MySql 1.5.2026.1024（XCode.MySql 适配包默认驱动）：建表/CRUD/DAL 查询/实体映射零拷贝入口（`ReadTableAsync`、`ReadModelsAsync<T>`），数组参数批量更新（`ExecuteArrayBatch`）；裁剪根含 `NewLife.MySql` |
| MySQL 真库（官方连接器） | 官方 MySql.Data 26.7.0：原始 ADO.NET 建表/查询；裁剪根需含 `MySql.Data` 与 `System.Configuration.ConfigurationManager` |
| SqlServer 真库 | 官方 System.Data.SqlClient 4.9.1：建表/CRUD/DAL 查询（本机 LocalDB 实例实测）；裁剪根需含 `System.Data.SqlClient` |
| 数据库访问 | DAL 元数据对象创建、SQL 执行 |
| 驱动加载 | 静态引用驱动（工程引用/deps）按程序集限定名降级加载 |
| 驱动工厂注册 | `DbFactory.RegisterFactory` 手工注册 `DbProviderFactory`，完全绕过自动加载与反射（场景 18） |
| 基础能力 | Utility 类型转换、XTrace 日志 |

---

## 3. 未实现功能（AOT 待办）

| 功能 | 现状 | 方向 |
|------|------|------|
| 驱动矩阵 AOT 验证 | 已验证：NovaDb、SQLite（Microsoft.Data.Sqlite，场景 13）、MySQL（NewLife.MySql 1.7 + 官方 MySql.Data 双驱动）、SqlServer（System.Data.SqlClient，本机 LocalDB 实测、CI MySQL/SqlServer 服务容器常态化验证）、手工注册工厂（场景 18）；MySQL/SqlServer 场景连接串分别经 `XCode_mysql`/`XCode_sqlserver` 环境变量提供，未设置时冒烟自动跳过；PostgreSQL/Oracle/达梦/人大金仓/瀚高/TDengine/Presto 需外部服务器，未做原生运行验证；瀚高内置 `Nhgdb.dll` 为 .NET Framework 4.5.1 构建，现代 .NET 需厂商提供新驱动 | 具备服务器环境时逐个验证；在此之前按 §7 的驱动选型表手工注册工厂 |
| 静态化通道（可选增强） | 未实施（暂缓，待真实诉求） | XCodeTool 生成静态元数据表与工厂注册；配套全实体扫描的注册表替代 |

---

## 4. 已知边界（设计性不支持与使用条件）

| 项 | 位置 | 说明 |
|----|------|------|
| 驱动在线下载/动态装载 | `DriverLoader` | 设计性不支持（`Assembly.LoadFrom`）；静态引用驱动可正常加载，探测失败自动回退 |
| 运行时反射面 | `StatModel.Fill`、`ClassBuilder`、`TableItem.GetFields`、`EntityFactory.LoadEntities` | 依赖运行时类型成员，无静态类型可泛型化；AOT/裁剪下由应用侧保证保留（`DAL_Mapper.Query<T>`、`DataConversion.CopyProperty<TSource,TTarget>` 已提供泛型入口） |
| 设计器/ComponentModel 场景 | `EntityBase_Interface` | 主链不依赖；相关成员已声明裁剪语义 |
| 范围外 | 动态加载驱动的数据库（Firebird 通过 DriverLoader 装载 FirebirdSql.Data.FirebirdClient）、SqlCe 等未注册驱动、XCodeTool 开发期工具 | 不纳入 AOT 范围 |

---

## 5. 复现与 CI

```powershell
# 分析器（应为 0 告警）
dotnet build XCode\XCode.csproj -f net8.0 -c Release
dotnet build XCode\XCode.csproj -f net10.0 -c Release
dotnet build XCode.TDengine\XCode.TDengine.csproj -f net10.0 -c Release
dotnet build XCode.Presto\XCode.Presto.csproj -f net10.0 -c Release

# 冒烟（18 场景 JIT/AOT 双跑；任一失败即非 0 退出码）
# MySQL/SqlServer 场景分别读取环境变量 XCode_mysql/XCode_sqlserver，未设置时自动跳过
dotnet run -c Release --project AotSmoke/AotSmoke.csproj
dotnet publish AotSmoke/AotSmoke.csproj -c Release -r win-x64 -o AotSmoke/bin/aot-out
.\AotSmoke\bin\aot-out\AotSmoke.exe
```

> 判真探针：原生发布件 `IsDynamicCodeSupported=False` 且 `Assembly.Location` 为空。
> CI：`.github/workflows/aot.yml`（`aot-analyzer` IL 告警 `-warnaserror` 阻断 + 四 RID 原生发布矩阵：win-x64/linux-arm64 基础场景、linux-x64 附 MySQL/SqlServer 真库场景、linux-la64 QEMU JIT 冒烟；均随 push/PR 触发）。

---

## 6. 多 RID 支持矩阵与 CI

> 目标：单元测试与 AOT 冒烟覆盖 **win-x64 / linux-x64 / linux-arm64 / linux-la64（龙芯）**。
> 前提：**NativeAOT 官方不支持跨 OS 编译**，每个 RID 均使用原生 runner 发布运行；linux-la64 无托管 runner、无 NativeAOT 后端，采用 QEMU 用户态仿真跑 JIT 冒烟与单元测试。

### 6.1 覆盖分层

| 目标 RID | 单元测试（test.yml） | AOT 冒烟（aot.yml） | runner / 载体 | 排除项 |
|---|---|---|---|---|
| win-x64 | 全量（镜像自带 MySQL 8.0/PostgreSQL 17 + LocalDB 支撑真库组） | JIT + NativeAOT | windows-latest | 无 |
| linux-x64 | 全量（services：MySQL/PostgreSQL/SQL Server） | JIT + NativeAOT（真库场景含 MySQL/SqlServer） | ubuntu-latest | 无 |
| linux-arm64 | 全量（services：MySQL/PostgreSQL，均有 arm64 官方镜像） | JIT + NativeAOT | ubuntu-24.04-arm | SQL Server 无 arm64 镜像 |
| linux-la64 | 除外部数据库组和 DuckDB 嵌入式组 | JIT 冒烟 | ubuntu-latest + QEMU（ghcr.io/loong64/debian:trixie 容器） | MySQL/PostgreSQL/SQL Server 与 DuckDB |

- **NovaDb 网络组**在测试进程内启动 `NewLife.NovaServer`（随机端口、临时目录），无需外部服务；也可用环境变量 `XCode_novadb` 指向外部实例。
- win-x64 的三类真库为**尽力启用**：任一不可用时自动降级为排除该组，不阻塞任务。
- **SQLite 驱动分层**：x86/x64（win/linux）由 `XCode.SQLite` 适配包提供 System.Data.SQLite；arm64/loongarch64 缺少该驱动原生库，自动降级为 Microsoft.Data.Sqlite（SQLitePCLRaw），单元测试按驱动分支断言连接串与 DataAdapter 能力。

### 6.2 LA64（linux-loongarch64，社区支持平台）

- **现状**：官方不发 runtime pack、无 NativeAOT 支持；龙芯 [loongson/dotnet](https://github.com/loongson/dotnet) 提供 .NET 8/9/10 SDK（当前 v10.0.113）。
- **CI 方案**：`ghcr.io/loong64/binfmt` 注册 QEMU 用户态仿真 + `ghcr.io/loong64/debian:trixie`（loong64 社区官方镜像移植）容器内运行龙芯 SDK；
  - 原生库缺口：SQLitePCLRaw 未提供 linux-loongarch64 包，容器内安装 `libsqlite3-0` 并软链为 `libe_sqlite3.so` 供 Microsoft.Data.Sqlite 使用；
  - `DuckDB.NET.Data.Full` 也没有 LA64 原生库；CI 用 `-noclass` 排除 `DuckDBTests`，该组的方言与格式用例随类跳过。其它 RID 启用完整 DuckDB 组；本地误跑缺少原生驱动的连接用例会明确提示排除方法，不隐藏真实数据库异常；
  - 无 LA64 原生 ICU，以 `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` 运行；
  - 单元测试 `timeout 300m` 守护（QEMU 较慢，实测时长以 CI 日志为准）。
- **自托管接入（有真机后升级为原生阻断）**：龙芯机器接入 GitHub Actions self-hosted runner 后，替换容器步骤并去掉仿真环境变量即可。

### 6.3 单元测试稳定性保障

- `dotnet test` 统一启用 `--blame-crash --blame-crash-dump-type mini --blame-hang-timeout 10m --blame-hang-dump-type mini`：崩溃或挂起时自动产出 mini 转储与 `Sequence_*.xml`，随 `TestResults/**` 一并上传，并打印逐用例日志（`console;verbosity=detailed`）便于定位崩溃点。
- **三个 dotnet test 任务（win-x64 / linux-x64 / linux-arm64）失败均自动重试一次**（`--no-build`，重试结果另存 `*-retry.trx`）：偶发 SQLite 原生崩溃、驱动联网下载超时、慢库命令超时等环境抖动不再直接判红；重试成功仅告警，重试仍失败则任务失败，转储与日志保留在制品中。
- 驱动（Oracle / HANA / MySQL 等）缺失时由 `DriverLoader` 联网下载，网络抖动会导致工厂创建失败；各驱动的 `InitTest` 已统一在驱动不可用时跳过（`XCodeException` / `FileNotFoundException` / `FileLoadException` / `BadImageFormatException`）。
- 已知观察：首次全绿（2026-10-16）前，linux-x64 曾出现一次 testhost 原生崩溃（执行 25/1109 后中止，候选 `DataSimulationTests.CreateInstance` / `ConnectionPoolTests.GetReturn_BasicFlow`），WSL linux-x64 连续 6 轮全量（1109 用例）未复现；暂不调整 SQLite 驱动分层，复发时以转储定位。

### 6.4 明确排除（避免反复讨论）

| 目标 | 排除理由 |
|---|---|
| Android / iOS / tvOS / WASM | 应用模型类目标，无法用 `dotnet test` 在本仓验证 |
| win-arm64 / osx-x64 / osx-arm64 / linux-musl | 非本仓要求范围；需要时按同一配方扩展 |
| Windows x64→Linux 交叉 NativeAOT | 官方不支持跨 OS 编译 |

---

## 7. 下游接入指南

> 面向"下游项目依赖 XCode 并开启 `PublishAot=true`"的场景。核心结论：**实体读写不需要额外配置；驱动接入必须走静态引用 + 工厂注册，不能依赖反射自动加载。**

### 7.1 为什么实体读写不是难点

`xcode` 生成的实体类自带 `this[String name]` 索引器（`switch` 静态分发），XCode 的行映射（`LoadData<T>`/`ReadData`）一律通过索引器赋值，不反射 `PropertyInfo.SetValue`。`Meta.Table`/`Meta.Factory` 的字段扫描已通过 `DynamicallyAccessedMembers` 注解把保留需求传导给应用侧，AOT 冒烟场景 3/4/5/7 实测通过。

只有两类实体相关代码需要额外注意：

| 场景 | 症状 | 处理 |
|---|---|---|
| 动态扩展字段（`entity.Extends["Xxx"]` 且声明了类型） | 裁剪后取不到字段类型 | 给该字段类型加 `DynamicDependency`，或在实体上改用强类型属性 |
| `EntityFactory.InitAll()` 自动初始化 | `GetAllSubclasses()` 全程序集扫描被裁剪 | 改为显式调用 `EntityFactory.InitEntity<T>()`，或对实体程序集加 `TrimmerRootAssembly` |

### 7.2 为什么驱动加载是难点

驱动工厂是反射拿的：`DriverLoader.Load` 先 `Type.GetType("厂商.工厂类型")`，再退化到程序集限定名 `Type.GetType("厂商.工厂类型, 驱动程序集")`；拿到 `Type` 后 `DbBase.GetProviderFactory` 用 `GetFieldEx("Instance")` 或 `Activator.CreateInstance` 出工厂实例。

NativeAOT 下有两个约束：

1. **不能动态加载**：`Assembly.LoadFrom` 与联网下载不可用，驱动 DLL 必须随应用发布。
2. **不能反射创建未保留的类型**：如果驱动程序集里没有任何静态引用点，ILC 会把工厂类型、`Instance` 成员裁掉，`Type.GetType` 可能返回类型，但出工厂时为空。

**AOT/裁剪分析器只在 `net8.0` 及以上的目标框架激活**，因此适配包如果只有 `netstandard2.0` 目标，分析器不会检查它——这也是 `XCode.TDengine`/`XCode.Presto` 本次补 `net8.0;net10.0` 的原因。

### 7.3 推荐接入：手工注册 `DbProviderFactory`

XCode 提供 `DbFactory.RegisterFactory`，注册后 `DbBase.GetFactory` 优先命中注册实例，**完全跳过驱动自动加载与反射**：

```csharp
using System.Data.Common;
using XCode.DataAccessLayer;

// 应用启动最先执行（早于任何 DAL.AddConnStr / DAL.Create）
DbFactory.RegisterFactory(DatabaseType.SQLite, Microsoft.Data.Sqlite.SqliteFactory.Instance);
DbFactory.RegisterFactory(DatabaseType.PostgreSQL, Npgsql.NpgsqlFactory.Instance);
DbFactory.RegisterFactory(DatabaseType.MySql, MySqlConnector.MySqlConnectorFactory.Instance);
DbFactory.RegisterFactory(DatabaseType.SqlServer, Microsoft.Data.SqlClient.SqlClientFactory.Instance);
```

配套 API：

| 方法 | 说明 |
|---|---|
| `DbFactory.RegisterFactory(DatabaseType, DbProviderFactory)` | 注册指定数据库类型的工厂，覆盖之前的注册 |
| `DbFactory.GetRegisteredFactory(DatabaseType)` | 读取已注册工厂，用于自检 |
| `DbFactory.UnregisterFactory(DatabaseType)` | 注销，回退到自动加载逻辑 |

注意事项：

- 注册必须在**进程内第一次使用该驱动类型之前**完成（早于 `DAL.AddConnStr`/`DAL.Create`）。`DbBase._factories` 是进程级缓存，按驱动类型（如内部 `SQLite` 类）键存，先到先得；如果测试或启动流程已经通过自动加载创建过工厂，注册不会覆盖已有缓存。
- 同一进程内同一 `DatabaseType` 只保留一份工厂，多连接名共用。
- 手工注册后，驱动程序集仍然需要被引用来拿到 `XxxFactory.Instance`——这本身就是静态引用，ILC 会保留其所需成员，无需额外 `TrimmerRootAssembly`。
- 引用 `XCode.*` 适配包（如 `XCode.SQLite`）时，适配包会先于应用静态引用它推荐的驱动，因此自动加载路径通常能命中；此时手工注册的价值在于**显式指定驱动**（例如避开不支持 AOT 的 System.Data.SQLite）并省掉反射探测开销。

### 7.4 备选接入：静态引用 + 裁剪根

不注册工厂时，驱动必须能被 `DriverLoader` 的"程序集限定名降级"路径命中，要点：

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.Data.Sqlite" Version="10.0.x" />
</ItemGroup>
<ItemGroup>
  <!-- 保根：驱动程序集不被裁剪，工厂类型与 Instance 成员保留 -->
  <TrimmerRootAssembly Include="Microsoft.Data.Sqlite" />
  <TrimmerRootAssembly Include="SQLitePCLRaw.core" />
  <TrimmerRootAssembly Include="SQLitePCLRaw.provider.e_sqlite3" />
  <TrimmerRootAssembly Include="SQLitePCLRaw.batteries_v2" />
</ItemGroup>
```

`TrimmerRootAssembly` 是最省心但体积最大的做法；更精细可用 `DynamicDependency` 只保留工厂类型与其成员。

### 7.5 驱动选型表（下游 AOT）

| DatabaseType | 推荐驱动包 | 工厂类型 | AOT 实测 | 备注 |
|---|---|---|---|---|
| SQLite | Microsoft.Data.Sqlite | `Microsoft.Data.Sqlite.SqliteFactory` | ✅（场景 13/18） | System.Data.SQLite 为混合编译，不支持 AOT；还需 `SQLitePCLRaw.*` 保根 |
| MySql | NewLife.MySql / MySql.Data / MySqlConnector | `NewLife.MySql.MySqlClientFactory` / `MySql.Data.MySqlClient.MySqlClientFactory` / `MySqlConnector.MySqlConnectorFactory` | ✅（NewLife.MySql + 官方连接器） | MySql.Data 依赖 `System.Configuration.ConfigurationManager`，需保根 |
| SqlServer | Microsoft.Data.SqlClient / System.Data.SqlClient | `Microsoft.Data.SqlClient.SqlClientFactory` / `System.Data.SqlClient.SqlClientFactory` | ✅（System.Data.SqlClient） | LocalDB/容器实测；Microsoft.Data.SqlClient 未做原生冒烟，建议先实测 |
| PostgreSQL | Npgsql | `Npgsql.NpgsqlFactory` | ⚠️ 未原生实测 | 建议手工注册 + 冒烟验证数组类型路径 |
| Oracle | Oracle.ManagedDataAccess.Core | `Oracle.ManagedDataAccess.Client.OracleClientFactory` | ⚠️ 未原生实测 | 驱动自带裁剪注解不完整，建议 `TrimmerRootAssembly` |
| 达梦 | DmProvider | `Dm.DmClientFactory` | ⚠️ 未原生实测 | 厂商驱动，AOT 需厂商支持 |
| 人大金仓 | Kdbndp | `Kdbndp.KdbndpFactory` | ⚠️ 未原生实测 | 同上 |
| 瀚高 | Nhgdb | `Nhgdb.NhgdbFactory` | ❌ | 内置驱动为 .NET Framework 4.5.1 构建，需厂商提供现代驱动 |
| TDengine | NewLife.TDengine | `NewLife.TDengine.Data.TDengineFactory` | ⚠️ 适配包已纳入分析器门禁，运行未实测 | 适配包 net8+ 目标已启用 `IsAotCompatible` |
| Presto/Trino | NewLife.Presto | `NewLife.Presto.PrestoFactory` | ⚠️ 同上 | 不支持事务与自动建表 |
| NovaDb | NewLife.NovaDb | `NewLife.NovaDb.Client.NovaClientFactory` | ✅（场景 8） | 嵌入库，无需外部服务 |

> 表中"未原生实测"表示适配包通过分析器检查，但尚未在 NativeAOT 原生发布件上跑真库冒烟。接入前请先用 §7.7 的最简工程验证。

### 7.6 csproj 模板

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <PublishAot>true</PublishAot>
    <InvariantGlobalization>true</InvariantGlobalization>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="NewLife.XCode" Version="12.4.*" />
    <!-- 按需引用目标数据库驱动 -->
    <PackageReference Include="Microsoft.Data.Sqlite" Version="10.0.*" />
  </ItemGroup>
</Project>
```

```csharp
using XCode.DataAccessLayer;

// 必须在任何 DAL 创建之前
DbFactory.RegisterFactory(DatabaseType.SQLite, Microsoft.Data.Sqlite.SqliteFactory.Instance);

DAL.AddConnStr("main", "Data Source=app.db", null, "SQLite");
```

发布与验证：

```powershell
dotnet publish -c Release -r win-x64
.\bin\Release\net10.0\win-x64\publish\YourApp.exe
```

### 7.7 排障速查

| 现象 | 原因 | 处理 |
|---|---|---|
| 启动即 `Unable to load driver [Xxx.dll]` | 驱动未随应用发布 | 加 `PackageReference` 并确认 publish 目录存在 DLL |
| 驱动 DLL 在，仍报无法加载 | 工厂类型被裁剪 | 手工注册工厂（§7.3）或加 `TrimmerRootAssembly` |
| `Type.GetType` 返回 null | 程序集限定名不匹配（强名称/版本） | 用 `DriverLoader.Load` 的 `dll` 参数对齐程序集名，或直接注册工厂 |
| 实体 LINQ 查询报 `NotSupportedException` | 表达式树编译在 AOT 下回退解释器 | 主链已支持；避免在谓词里用带副作用的方法调用 |
| `InitAll` 找不到实体 | 全程序集扫描被裁剪 | 显式 `InitEntity<T>()` 或对实体程序集 `TrimmerRootAssembly` |


