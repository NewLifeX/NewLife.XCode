<!-- generated from README.md by sync-readme-package.ps1; do not edit -->

# NewLife.XCode - Data Middleware / Super ORM

![GitHub top language](https://img.shields.io/github/languages/top/newlifex/newlife.xcode?logo=github)
![GitHub License](https://img.shields.io/github/license/NewLifeX/NewLife.XCode?logo=github)
![NuGet Downloads](https://img.shields.io/nuget/dt/NewLife.XCode?logo=nuget)
![NuGet](https://img.shields.io/nuget/v/NewLife.XCode?logo=nuget)
![NuGet prerelease](https://img.shields.io/nuget/vpre/NewLife.XCode?label=dev%20nuget&logo=nuget)
[![test](https://github.com/NewLifeX/NewLife.XCode/actions/workflows/test.yml/badge.svg?branch=master)](https://github.com/NewLifeX/NewLife.XCode/actions/workflows/test.yml)
[![locales](https://img.shields.io/badge/locales-31-2ea44f?logo=dotnet)](https://github.com/NewLifeX/NewLife.XCode/blob/master/Doc/多语言本地化.md)
![platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS%20%7C%20Android%20%7C%20iOS-blue)
![arch](https://img.shields.io/badge/arch-x64%20%7C%20arm64%20%7C%20loongarch64%20%7C%20riscv64%20%7C%20s390x-orange)
[![contributors](https://img.shields.io/github/contributors/NewLifeX/NewLife.XCode?logo=github)](https://github.com/NewLifeX/NewLife.XCode/graphs/contributors)

<!-- lang:start -->
🌐 [简体中文](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.zh-CN.md) | [繁體中文](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.zh-TW.md) | [Español](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.es.md) | [Deutsch](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.de.md) | [日本語](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.ja.md) | [Français](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.fr.md) | [Português](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.pt.md) | [Русский](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.ru.md) | [Italiano](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.it.md) | [Nederlands](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.nl.md) | [Polski](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.pl.md) | [Türkçe](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.tr.md) | [Bahasa Indonesia](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.id.md) | [فارسی](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.fa.md) | [한국어](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.ko.md) | [Tiếng Việt](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.vi.md) | [العربية](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.ar.md) | [ไทย](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.th.md) | [Bahasa Melayu](https://github.com/NewLifeX/NewLife.XCode/blob/master/README.ms.md)
<!-- lang:end -->

**NewLife.XCode** is a high-performance .NET data middleware focused on "CRUD + extreme performance + massive data". It includes multi-level caching, automatic modeling/migration, sharding, strongly-typed queries and cross-database migration. It supports MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network virtual database / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner and more; MySQL and PostgreSQL protocol-compatible engines (TiDB / Doris / StarRocks / openGauss / Redshift and others) reuse those providers. Production deployments reach tens of billions of rows per table, and query throughput can reach billions of QPS (with caching strategies).

Docs: https://newlifex.com/xcode   Community QQ groups: 1600800 / 1600838

**Contents**: [Quick Start](#quick-start) · [Why XCode](#why-xcode) · [Main Features](#main-features) · [Ecosystem Map](#ecosystem-map) · [Documentation](#documentation) · [Contributing](#contributing) · [Team](#team) · [License](#license)

## Supported Databases

XCode reaches every database through a separate ADO.NET driver package. Install the package that matches your database; when a driver is missing, the error message also names the package to add. **33 communication-protocol providers** are built in — relational, embedded, time-series, columnar, document, federated and cloud data warehouses — covering **55 databases** in total: 33 dedicated providers plus **22 protocol-compatible databases** that reuse the MySQL, PostgreSQL or Prometheus provider.

| Database | Provider | NuGet driver package | Type |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | Relational |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | Relational |
| PostgreSQL | `PostgreSQL` | `Npgsql` | Relational |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | Relational |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | Embedded |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | Relational |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | Relational |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | Relational |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | Relational |
| Kingbase | `KingBase` | `Kdbndp` | Relational |
| HighGo | `HighGo` | `Nhgdb` | Relational |
| VastBase | `VastBase` | `Npgsql` | Relational |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | Relational |
| Hana | `Hana` | `Sap.Data.Hana` | In-memory |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | Multi-model |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | Columnar |
| Vertica | `Vertica` | `Vertica.Data` | Columnar |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | Columnar |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | Embedded OLAP |
| Snowflake | `Snowflake` | `Snowflake.Data` | Cloud DW |
| Teradata | `Teradata` | `Teradata.Client.Provider` | Cloud DW |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | Cloud |
| TDengine | `TDengine` | NewLife.TDengine | Time-series |
| InfluxDB | `InfluxDB` | Built-in | Time-series |
| OpenTSDB | `OpenTSDB` | Built-in | Time-series |
| IoTDB | `IoTDB` | Built-in | Time-series |
| Prometheus | `Prometheus` | Built-in | Time-series |
| MongoDB | `MongoDB` | `MongoDB.Driver` | Document |
| Presto | `Presto` | `NewLife.Presto` | Federated |
| Trino | `Trino` | `NewLife.Presto` | Federated |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | Embedded / network |
| SonnetDB | `SonnetDB` | `SonnetDB` | Embedded / remote |
| Network | `Network` | Built-in | Virtual |

Protocol-compatible databases need no new provider; the provider name in the connection string selects the built-in alias:

| Database | Reused provider | Connection provider alias |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (MySQL mode) | `MySql` | `oceanbase` |
| SingleStore | `MySql` | `singlestore` |
| PolarDB | `MySql` | `polardb` |
| TDSQL | `MySql` | `tdsql` |
| GoldenDB | `MySql` | `goldendb` |
| GreatDB | `MySql` | `greatdb` |
| Databend | `MySql` | `databend` |
| openGauss | `PostgreSQL` | `opengauss` |
| GaussDB | `PostgreSQL` | `gaussdb` |
| Greenplum | `PostgreSQL` | `greenplum` |
| Amazon Redshift | `PostgreSQL` | `redshift` |
| CockroachDB | `PostgreSQL` | `cockroach` |
| YugabyteDB | `PostgreSQL` | `yugabyte` |
| TimescaleDB | `PostgreSQL` | `timescale` |
| QuestDB | `PostgreSQL` | `questdb` |
| GreptimeDB | `PostgreSQL` | `greptimedb` |
| CrateDB | `PostgreSQL` | `cratedb` |
| VictoriaMetrics | `Prometheus` | `victoriametrics` |

The same catalog is available at runtime through `DatabaseProducts.All`; `DatabaseProducts.ProtocolCount` and `DatabaseProducts.Count` return the two totals. The Access and SqlCe providers are retained but disabled.

## Quick Start

### Install

NuGet reference (any project):

```
dotnet add package NewLife.XCode
```

Or use the template scaffold:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> The strong-name certificate is built in (newlife.snk); you can recompile for a private enterprise framework.

### Define the model (db.xml)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Tables Version="1.0" Output="MyEntity" NameSpace="Model" BaseClass="Entity" ConnName="DB">
  <Table Name="UserInfo" Description="User information">
    <Columns>
      <Column Name="Id" DataType="Int32" Identity="True" PrimaryKey="True" Description="Member id" />
      <Column Name="UserName" DataType="String" Nullable="False" Description="Member name" />
      <Column Name="Password" DataType="String" Nullable="False" Description="Member password" />
      <Column Name="Age" DataType="Int32" Description="Member age" />
    </Columns>
  </Table>
</Tables>
```

### Generate entity classes

- Download xcodetool.exe into the directory and double-click it, or run: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- Generates: 用户信息.cs (data class, overwritten) + 用户信息.Biz.cs (business class, not overwritten).

### CRUD

```csharp
using XCode;

var user = new UserInfo { UserName = "Zhang San", Password = "123456", Age = 18 };
user.Insert();
Console.WriteLine("Inserted a new record, user id: " + user.Id);

var u2 = UserInfo.FindById(user.Id);
u2.Age = 19;
u2.Update();

var list = UserInfo.FindAll(UserInfo._.Age > 10 & UserInfo._.UserName == "Zhang San");
UserInfo.FindById(user.Id)?.Delete();
```

> When using caches: fewer than 1000 entities → full-table cache; otherwise use regular queries / single-object cache.

## Why XCode

- **Homegrown and original**: fully developed in China with no third-party components, self-controlled and backed by long-term maintenance.
- **Simplicity**: 90% of business scenarios need only single-table entity operations, with no hand-written SQL.
- **Dapper compatible**: executes arbitrary SQL queries and maps them to any entity model; fully compatible with Dapper usage while adding caching, read/write splitting and tracing.
- **Extreme performance**: multi-level caching on the core path + batch optimization + in-memory joins; query speed can be far higher than raw SQL.
- **Massive data**: native paging and sharding strategies; production projects reach tens of billions of rows per table; paging algorithms adapt to multiple databases.
- **Stable and mature**: 20+ years of evolution and broad production validation; keeps compatibility with older .NET Framework versions (from net45).
- **Automatic migration**: model/entity is the schema; new fields are synchronized automatically on deployment, with no extra SQL scripts.
- **Distributed evolution**: native table-level / time / primary-key sharding strategies for smooth splitting and scaling.
- **Pluggable**: DAL abstraction + separated providers; custom database adapters are supported.

## Main Features

<details>
<summary><b>Modeling &amp; Code Generation</b> (5)</summary>

| Feature | Key Characteristics |
| --- | --- |
| XML model (Tables/Columns/Indexes) | The model is the single source of truth; attributes cover indexes, unique constraints, default values, descriptions and extended properties. |
| Code generator | `xcodetool` (global tool / exe) or the VS T4 template turns the XML model into entity classes. |
| Data class (`.cs`) | Overwritten on every generation; holds fields and basic queries. |
| Business class (`.Biz.cs`) | Not overwritten after the first generation; place custom logic here. |
| Auto-generated methods | Indexes and columns produce `FindByXxx` / `Search` helper methods and templates automatically. |

</details>

<details>
<summary><b>Entity Runtime &amp; DAL</b> (7)</summary>

| Component | Responsibility |
| --- | --- |
| `IEntity` / `Entity` | Rich domain model encapsulating fields, validation and lifecycle. |
| `IEntityOperate` | Static operation entry point (Find / FindAll / Query, etc.). |
| `EntityFactory` | Entity metadata cache factory. |
| `EntitySession` (`Meta.Session`) | Context of an entity on a specific connection/table, with session-level cache/statistics. |
| `Meta` | Entity static context (table schema, fields, caches, sharding policy, etc.). |
| `DAL` / `IDatabase` / `IDbSession` | Unified database access and metadata operations. |
| `CheckTables()` | Checks and synchronizes the schema on startup/first access, asynchronously or synchronously as needed. |

</details>

<details>
<summary><b>Query DSL</b> (8)</summary>

| Capability | Key Characteristics |
| --- | --- |
| `IQueryable<T>` LINQ (v12.0) | `Entity<T>.Query` returns `IQueryable<T>`, supporting standard LINQ operations such as `Where/OrderBy/Skip/Take/Count/First/ToList`. |
| `DAL.Select<T>()` fluent queries (v12.1) | `DAL.Select<T>()` returns `IQueryable<T>` bound to the current connection, supporting fully chained fluent calls `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| Navigation properties (v12.1) | `HasOne`/`HasMany` Fluent API configures navigation relationships; `Include` builds paths and batch-loads; `SelectBuilder` supports JOINs across navigation relationships. |
| `WhereIf` inline conditions | `Query.WhereIf(condition, predicate)` and `FindAllWhereIf` enable dynamic filtering. |
| `WhereExpression` | Chainable `&` / `\|` / `Contains` / `Between` / `Like` expression composition. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | Query entry points, with paging built into `PageFindAll`. |
| `Pager` / `PageParameter` | Carries paging, sorting, `TotalCount` statistics and data-scope extensions. |
| Window functions (v12.0) | `SelectBuilder.Window` + `WindowFunction` supports ROW_NUMBER/RANK/DENSE_RANK and aggregate window functions. |

</details>

<details>
<summary><b>Multi-level Cache System</b> (6)</summary>

Designed for read-heavy, write-light workloads:

| Cache | Key Characteristics |
| --- | --- |
| `Meta.Count` | Fast row-count cache (uses system indexes when >1000; SQLite uses Max(identity) plus asynchronous exact compensation). |
| `EntityCache` (`Meta.Cache.Entities`) | Full-table cache (recommended for small tables <1000 rows; forbidden above 10000 rows). |
| `SingleCache` (`Meta.SingleCache[key]`) | Dictionary-level single-object cache by primary/alternate key; suitable for frequent point lookups such as users. |
| Expiration policy | 60s by default. Expired reads return stale data immediately + refresh asynchronously. Writes invalidate/update caches immediately. |
| Transaction awareness | Inside a transaction, modifications accumulate; caches are cleared or rolled back uniformly after commit/rollback. |
| Second-level cache (v12.0) | `CacheInvalidator.Provider` injects Redis and coordinates entity cache invalidation across processes through a version mechanism. |

</details>

<details>
<summary><b>Reverse Engineering &amp; Migration</b> (3)</summary>

| Capability | Key Characteristics |
| --- | --- |
| Schema reverse engineering | Creates/modifies table schemas and indexes from entities in reverse, keeping them consistent automatically. |
| Per-entity migration policy | Table-level `Migration` configuration (model `Table` attribute / `[BindTable]` / `TableItem` startup override) controls the reverse-engineering strategy per entity (Off / ReadOnly / On / Full). |
| Model extraction & cross-database migration | Supports model extraction from any database + cross-database data migration (with the DataMigration companion tool). |

</details>

<details>
<summary><b>Sharding (ShardPolicy)</b> (3)</summary>

| Capability | Key Characteristics |
| --- | --- |
| `ShardPolicy` abstraction | `TimeShardPolicy` example: table name Table_yyyyMMdd by date. |
| Transparent routing | Business code still calls Find / Insert / Update and does not care about the actual table name. |
| Custom strategies | Customizable primary-key hash / time / range strategies. |

</details>

<details>
<summary><b>Transactions &amp; Cache Consistency</b> (3)</summary>

| Scenario | Key Characteristics |
| --- | --- |
| Non-transactional writes | Writes immediately expire related caches and rebuild them asynchronously, while attempting to update in-memory objects directly for read/write consistency. |
| Commit | Inside a transaction, full-table caches are not cleared; only hit objects are changed locally; after commit they are cleared or refreshed uniformly. |
| Rollback | On rollback, changes made inside the transaction are reverted. |

</details>

<details>
<summary><b>Performance Optimizations</b> (6)</summary>

| Technique | Key Characteristics |
| --- | --- |
| Multi-level caching | Keeps hot queries off the database. |
| Batch writes | Merges multi-field and multi-record operations (internal optimization). |
| Paging algorithms | Chooses the optimal strategy per database/version. |
| Lazy/asynchronous | Row counts, model checks and cache refreshes can all run asynchronously. |
| Reflection cache / delegate acceleration | Pre-warms entity property accessors. |
| In-memory association | Caches the main table first, then performs "pseudo joins" in memory. |

</details>

<details>
<summary><b>Data Scope &amp; Multi-Tenancy</b> (7)</summary>

| Capability | Key Characteristics |
| --- | --- |
| Data scope | Row-level data access control supporting five scopes: "All / Department and sub-departments / Department / Self only / Custom". |
| Scope wiring | `DataScopeContext` + `DataScopeFilter` apply query filters, default ownership on insert, and validation on update/delete; the `DataScopeInterceptor` compatibility alias maps to the filter pipeline. |
| Entity opt-in | Entities implement `IUserScope` / `IDepartmentScope` / `IDataScope`; department managers are automatically included in the visible scope, and one's own data is always accessible. |
| Multi-tenancy | After an entity implements `ITenantScope`, `TenantFilter` appends tenant filters on queries, validates/fills the tenant identifier on writes, and covers batch and condition writes; cache reads bypass filters; the `TenantInterceptor` compatibility alias maps to the filter pipeline, and EntityBuilder automatically implements `ITenantScope` for business classes that contain a `TenantId` column. |
| Operation filters | `IEntityFilter` + `EntityContext` (v12.4) provide before/after interception for single, batch and query operations, with `Order` priority, `EntityFilterScope` bypass and conditional write filtering. |
| Plugin boundary | Core keeps CRUD, caching, sharding and batch orchestration; `IEntityFilter` (entity), `IDbCommandFilter` (command) and `IDatabase` (provider) are explicit extension contracts. |
| Details | See `Doc/实体过滤器（IEntityFilter）.md`, `Doc/插件化架构.md`, `Doc/数据权限.md` and `Doc/权限管理.md` for details. |

</details>

<details>
<summary><b>Multi-database Configuration</b> (4)</summary>

| Capability | Key Characteristics |
| --- | --- |
| SQLite by default | SQLite is the default for development (zero configuration). |
| Connection settings | At deployment, configure `XCode_{ConnName}` in the configuration file or environment variables. |
| Provider identifier | The connection string must include the provider identifier (for example: `provider=MySql;server=...;user=...;******;database=...;`). |
| Multiple connections | Multiple database connection names (ConnName) can be used together in the same process. |

</details>

### Usage examples

#### Dynamic conditions and paging

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### Updating specified fields (bypasses cache; not recommended for regular use)

```csharp
UserInfo.Update(UserInfo._.UserName == "Li Si" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### Custom sorting and column projection

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### Indexes and generated methods

Add indexes to the model:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

After regeneration, `FindByUserName`, combined-condition helper methods / Search templates appear automatically.

Entity cache strategy: when `Meta.Session.Count < 1000`, use in-memory collection lookups; otherwise go to the database or single-object cache.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### Sharding example

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // customizable database name policy
    TablePolicy = "{0}_{1:yyyyMMdd}", // table name template
    Step = TimeSpan.FromDays(1)
};
```

All other code such as Insert / Query stays unchanged and is routed to the corresponding date table automatically.

#### Original examples (retained)

<details>
<summary><b>Original CRUD and complex query examples</b></summary>

##### Create, read, update, delete

```csharp
var user = new UserInfo();
user.UserName = "Zhang San";
user.Password = "123456";
user.Age = 18;
user.Insert();
Console.WriteLine("Inserted a new record, user id: " + user.Id);

var u = UserInfo.FindById(1);
u.UserName = "Zhang San";
u.Password = "123456";
u.Age = 19;
u.Update();

u = UserInfo.FindById(1);
Console.WriteLine($"User ID={u.Id} age updated to: {u.Age}");
```

##### Complex query

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Zhang San" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### Benchmarks

| Capability | Metric (typical environment) | Notes |
| ---- | ---------------- | ---- |
| Single-machine Insert | up to ~890k TPS | batch / cache + SQLite / RAM disk combination tests |
| Single-machine Query | up to ~1.8 billion QPS | small tables + entity cache / single-object cache scenarios |
| Data volume per table | tens of billions in production | paging + sharding strategies |

> Actual performance depends on database type / hardware / sharding strategy / cache hit rate.

### FAQ

- Why is the first Count fast? `Meta.Count` uses system indexes; SQLite may first take the identity maximum and then refine asynchronously.
- How soon is the cache consistent after an update? Writes in the current process are reflected immediately; across processes, wait for cache expiration or use an active invalidation strategy.
- Can automatic migration be disabled? Set `Migration=Off` (globally or per table), or use ReadOnly/On/Full as needed.
- Complex multi-table queries? Multiple single-table queries + in-memory association are recommended (faster with cache hits and clearer structure).

## Documentation

- [XCode documentation navigation](https://github.com/NewLifeX/NewLife.XCode/blob/master/Doc/XCode文档导航.md): complete document index grouped by module
- [XCode user manual](https://github.com/NewLifeX/NewLife.XCode/blob/master/Doc/XCode使用手册.md): end-to-end usage walkthrough
- [Architecture design](https://github.com/NewLifeX/NewLife.XCode/blob/master/Doc/架构设计.md): layering, components and key design decisions
- [Database support matrix](https://github.com/NewLifeX/NewLife.XCode/blob/master/Doc/数据库支持矩阵.md): supported engines, ADO.NET drivers, capability boundaries
- [NativeAOT compatibility](https://github.com/NewLifeX/NewLife.XCode/blob/master/Doc/AOT兼容性分析.md): verified scenarios, known boundaries and the downstream integration guide (manual `DbProviderFactory` registration)
- [Multi-language localization](https://github.com/NewLifeX/NewLife.XCode/blob/master/Doc/多语言本地化.md): message model, language tables and runtime overrides
- Online documentation: https://newlifex.com/xcode
- [ChangeLog.md](https://github.com/NewLifeX/NewLife.XCode/blob/master/ChangeLog.md): version history

## Contributing

### Build and test

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- Add cases under `XUnitTest.XCode`; performance-related suggestions should include benchmarks or explanations.
- Follow the repository conventions (strong naming, multi-TFM, XML comments, conditional compilation).
- Public API changes require a migration strategy (Obsolete → removal).

### Release

Push a `v`-prefixed tag (for example `v2026.1018`) to trigger `.github/workflows/publish.yml`. The workflow packs XCode, XCodeTool and the provider packages (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`, `XCode.SonnetDB`) and pushes them to NuGet.org and GitHub Packages.

### Feedback

- Issues / PRs are welcome: performance optimization / new database providers / documentation improvements.
- Before submitting, make sure `dotnet build` and the relevant unit tests pass; follow the repository conventions for code style and commit messages.
- Report bugs and suggestions via [Issue](https://github.com/NewLifeX/NewLife.XCode/issues); Stars and PRs are welcome.

## Ecosystem Map

The NewLife ecosystem is layered by dependency, and each project is versioned and released independently. The map below is identical, word for word, in every NewLife repository; each project links to its code repository and its corresponding NuGet package.

| Project | What it does | Downloads |
| --- | --- | --- |
| **Foundation** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Core foundation of the NewLife ecosystem: logging, configuration, caching, networking, serialization, scheduling, and APM tracing in one library, built for high performance and low allocations. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | High-performance .NET data middleware: multi-level caching, automatic sharding and partitioning, and strongly typed queries handle single tables with tens of billions of rows, across dozens of databases. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | High-performance .NET networking library with TCP/UDP and SRMP support, measured at 1.77M pps and 4M long-lived connections on a single machine. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Unified .NET remote communication framework: SRMP, HTTP, and WebSocket carry RPC, streaming push, device command dispatch, and automatic updates. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Cross-platform service framework for long-running .NET applications: install your program as a system service and get start/stop, monitoring, restart, and self-healing in one place. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | `dotnet new` template set for NewLife projects, covering admin dashboards, WebApi, data layers, background jobs, system daemons, and network services. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Data Storage & Messaging** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | High-performance .NET Redis client with microsecond latency, built-in connection pooling and message queues, and support for Alibaba Cloud, Tencent Cloud, and Huawei Cloud Redis. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Pure managed .NET RocketMQ client supporting both Remoting and gRPC, with zero third-party dependencies and compatibility with Apache RocketMQ and several cloud message queues. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | MQTT implementation with zero third-party dependencies: one package provides both client and broker, covers 3.1 through 5.0, and includes clustering, bridging, and a rules engine. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Pure C# hybrid database that runs embedded or networked: one engine combines relational, time-series, message-queue, and key-value storage, and backup or migration is as simple as copying a folder. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Pure C# MySQL ADO.NET driver with zero third-party dependencies: pipelined batch writes and end-to-end async boost throughput, and it supports XCode and EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Pure C# TDengine ADO.NET driver that selects REST, WebSocket, or native RPC by address; the first two need no native library on the machine. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Pure C# ADO.NET driver with zero third-party dependencies: one package works with PrestoDB and Trino, is optimized for XCode first, and supports read-only EF Core and EF6. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & Distributed** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Rapid admin-backend infrastructure for .NET: define an entity and get a management console with user permissions and standard APIs, plus built-in SSO, an OAuth server, and multi-tenancy. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Cube's Vue 3 + Element Plus front-end skin: once the backend defines controllers and field metadata, you get working CRUD pages, with partial overrides and micro-frontend assembly. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Cube's React 19 + Ant Design 6 front-end skin: list and form pages are generated from backend field metadata, and adding the package alongside NewLife.Cube delivers a complete admin console. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Brings service discovery, configuration, monitoring, deployment, and gateways for distributed applications into one platform; applications join with two lines of code and nodes with one agent. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Pure .NET distributed task scheduling and real-time data computation platform: large jobs split into parallel shards, failures retry automatically, and the business side only writes a Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI, UI & Vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Open-source AI foundation for .NET: a unified IChatClient interface connects to 47 model providers and offers function calling, MCP, multimodal, and multi-agent capabilities. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Open-source standard web chat system and AI gateway built on NewLife.AI: multi-model chat, skills, and usage management, deployable standalone or embeddable in ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Pure managed .NET imaging foundation: multi-format encoding and decoding, pixel processing, and 2D rendering without system graphics components, with NativeAOT support. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Cross-platform UI framework for industrial HMI, monitoring dashboards, and Xinchuang (domestic IT) office systems: pure managed UI trees, layout, styling, and input routing, preferring native bridges with self-drawing as fallback. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Vision understanding library for .NET: turns pixels into searchable, decision-ready text, barcode, object, and face results, with swappable recognition engines. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Tabular and streaming-data machine learning for .NET: load, train, save, and predict turn business tables into deployable models, while ONNX lets you reuse externally trained models. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Industrial & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | IoT standard library: unified driver interfaces, thing models, and transport contracts decouple IoT platforms from hardware drivers, and common serial, TCP, and HTTP drivers are included. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Industrial Modbus protocol library with both master and slave, covering 19 function codes and TCP/UDP/RTU/ASCII transports, and merging contiguous addresses into batch reads. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Siemens S7 protocol library: pure managed access to S7-200 through S7-1500, DB and I/O area read/write, a built-in PLC simulator, and it works as a standard IoT driver. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Omron PLC protocol library: FINS/TCP, FINS/UDP, and HostLink cover Ethernet and serial models, with zero-dependency memory-area read/write and device monitoring. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Mitsubishi PLC communication library: serial FxLinks plus MC and SLMP Ethernet frames cover FX, Q, and iQ-R series; pure managed with no commercial licensed library required. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Schneider PLC communication driver: uses Modbus TCP to resolve native addresses such as %MW, %M, %I, and %QW, hiding protocol details behind tag-style reads and writes and automatic type conversion. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | OPC UA and OPC DA protocol driver: unifies both kinds of OPC servers behind the IoT point read/write interface, returning values with quality codes and timestamps for process control and manufacturing data acquisition. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet/IP building-automation protocol stack: pure managed device discovery, property read/write, COV change subscriptions, and alarm handling, with both client and server roles and usable as an IoT platform driver. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Full LoRaWAN network and application server stack in pure C#: connects Semtech gateways and handles OTAA/ABP joining, Class A/C downlink scheduling, and data persistence. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Lightweight IoT platform and edge gateway: collects device data southbound through NewLife.IoT drivers, reports and receives control northbound over HTTP/MQTT, and works as a scaffold for custom platforms. | — |
| **Vehicle Telematics** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | End-to-end JT/T 808 vehicle positioning and monitoring: covers the 2011, 2013, and 2019 protocol versions with 70+ message bodies, plus a TCP gateway, web management, and consumer services. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | JT/T 809 platform-to-platform interconnect protocol: client and server for upper- and lower-level transport regulators, link encryption, and business messages from the 2011, 2013, and 2019 versions. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078 in-vehicle video protocol: parses RTP and remuxes to FLV/fMP4, with TCP and UDP ingestion, HTTP/WebSocket live streaming, and recorded video playback. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Domain Components** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Open-source office document library for .NET with zero external dependencies: reads and writes Excel, Word, PPT, PDF, and more, and offers structural snapshots and anchor patches for AI editing. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Cross-platform audio processing library for .NET: pure managed implementations where possible for codecs, DSP, speech preprocessing, and container I/O, with freely composable signal chains. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | A .NET video library for IoT surveillance and real-time streaming: frame-level APIs organize codecs, containers, and stream publishing, covering ONVIF, GB/T 28181, and other video scenarios. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | One IMap interface unifies Baidu, AMap, Tencent, Tianditu, and other geographic services, with coordinate conversion and multi-key circuit breaking built in, so switching providers needs no code changes. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Server-side IPv4 geolocation library: offline lookups use memory-mapped binary search to avoid loading the whole table, online lookup is optional and cached, and data files update automatically. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Offline Chinese holiday library for attendance, scheduling, and billing: built-in holiday and adjusted-workday data for past years, projections for future years, plus the lunar calendar and 24 solar terms. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Tools & Products** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Cross-platform offline toolbox for developers and operators: code generation, network and industrial device debugging, encryption, regular expressions, text processing, and other everyday tools. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | xUnit test ordering library: run tests in source order or assign priority with the TestOrder attribute, so cases with dependencies execute as intended. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Proxy server host: NAT port forwarding plus HTTP forward and reverse proxying in one process, installable as a system service, with hot configuration reload and NativeAOT support. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Self-hosted Git platform out of the box: public and private repositories, team and personal permission levels, code browsing, Blame review, and operation auditing. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | .NET runtime installer that can start from an older host: automatically selects LTS/STS by OS and installs silently, covering older Windows and Linux. | — |

> Badges show each project's primary NuGet package; for OPC, the UA and DA packages are shown side by side. Other theme, extension, and satellite packages are on their NuGet pages. Additional components not listed here (Office extensions, protocol drivers, skins, and more) are available under the [NewLifeX organization](https://github.com/NewLifeX) and on [newlifex.com](https://newlifex.com).

## Team

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Founded in 2002, the NewLife team has spent more than two decades focused on the .NET, IoT, and AI technology ecosystem, leads nearly 100 open-source projects (48 of them core projects in this map), and lives by the motto "learning has no seniority — mastery earns respect".

Its open-source projects span power, logistics and express delivery, healthcare, automotive electronics, industrial control, education, cross-border e-commerce, enterprise management, internet, big data, and Xinchuang (domestic IT innovation), providing integrated software and hardware solutions for these industries.

Open-source components have been downloaded <!--nuget-total:start-->6.97M<!--nuget-total:end--> times from NuGet (ecosystem-wide, as of 2026-12).

Website: https://newlifex.com · Open source organization: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>WeChat Official Account: 智能大石头 (scan to follow)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## License

MIT, fully open. Commercial use / modification / redistribution are allowed (you may replace "NewLife" with your enterprise brand for private deployments). The strong-name certificate `newlife.snk` is built in.

> If this project helps you, please Star it, share it with your team, or send improvement suggestions via Issue/PR.
