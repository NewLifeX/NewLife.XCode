# NewLife.XCode - میان‌افزار داده / سوپر ORM

![GitHub top language](https://img.shields.io/github/languages/top/newlifex/newlife.xcode?logo=github)
![GitHub License](https://img.shields.io/github/license/NewLifeX/NewLife.XCode?logo=github)
![NuGet Downloads](https://img.shields.io/nuget/dt/NewLife.XCode?logo=nuget)
![NuGet](https://img.shields.io/nuget/v/NewLife.XCode?logo=nuget)
![NuGet prerelease](https://img.shields.io/nuget/vpre/NewLife.XCode?label=dev%20nuget&logo=nuget)
[![test](https://github.com/NewLifeX/NewLife.XCode/actions/workflows/test.yml/badge.svg?branch=master)](https://github.com/NewLifeX/NewLife.XCode/actions/workflows/test.yml)
[![locales](https://img.shields.io/badge/locales-31-2ea44f?logo=dotnet)](Doc/多语言本地化.md)
![platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS%20%7C%20Android%20%7C%20iOS-blue)
![arch](https://img.shields.io/badge/arch-x64%20%7C%20arm64%20%7C%20loongarch64%20%7C%20riscv64%20%7C%20s390x-orange)
[![contributors](https://img.shields.io/github/contributors/NewLifeX/NewLife.XCode?logo=github)](https://github.com/NewLifeX/NewLife.XCode/graphs/contributors)

<!-- lang:start -->
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ ممکن است این ترجمه، از جمله ساختار آن، قدیمی باشد؛ مرجع معتبر [English README](README.md) است.

**NewLife.XCode** یک میان‌افزار داده .NET با کارایی بالا است که بر «CRUD + کارایی فوق‌العاده + داده‌های عظیم» تمرکز دارد. این پروژه حافظه نهان چندسطحی، مدل‌سازی/مهاجرت خودکار، شاردینگ، پرس‌وجوهای نوع‌دار قوی و مهاجرت میان پایگاه‌های داده را در بر می‌گیرد. از MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / پایگاه داده مجازی Network / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner و بیشتر پشتیبانی می‌کند. استقرارهای تولیدی به ده‌ها میلیارد ردیف در هر جدول می‌رسند و توان عملیاتی پرس‌وجو (با راهبردهای حافظه نهان) می‌تواند به میلیاردها QPS برسد.

مستندات: https://newlifex.com/xcode   گروه‌های QQ انجمن: 1600800 / 1600838

**محتوا**: [شروع سریع](#شروع-سریع) · [چرا XCode](#چرا-xcode) · [ویژگی‌های اصلی](#ویژگیهای-اصلی) · [نقشه زیست‌بوم](#نقشه-زیستبوم) · [مستندات](#مستندات) · [مشارکت](#مشارکت) · [تیم](#تیم) · [مجوز](#مجوز)

## پایگاه‌های داده پشتیبانی‌شده

XCode از طریق یک بسته درایور ADO.NET جداگانه به هر پایگاه داده‌ای دسترسی پیدا می‌کند. بسته‌ای را نصب کنید که با پایگاه داده شما سازگار است؛ اگر درایور موجود نباشد، پیام خطا نام بسته لازم برای افزودن را نیز ذکر می‌کند. **33 ارائه‌دهنده پروتکل ارتباطی** به‌صورت داخلی تعبیه شده‌اند — رابطه‌ای، نهفته، سری زمانی، ستونی، سندی، فدرال و انبار داده ابری — و در مجموع **55 پایگاه داده** را پوشش می‌دهند: 33 ارائه‌دهنده اختصاصی به‌همراه **22 پایگاه داده سازگار با پروتکل** که از ارائه‌دهنده MySQL، PostgreSQL یا Prometheus دوباره استفاده می‌کنند.

| پایگاه داده | ارائه‌دهنده | بسته درایور NuGet | نوع |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | رابطه‌ای |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | رابطه‌ای |
| PostgreSQL | `PostgreSQL` | `Npgsql` | رابطه‌ای |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | رابطه‌ای |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | نهفته |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | رابطه‌ای |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | رابطه‌ای |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | رابطه‌ای |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | رابطه‌ای |
| Kingbase | `KingBase` | `Kdbndp` | رابطه‌ای |
| HighGo | `HighGo` | `Nhgdb` | رابطه‌ای |
| VastBase | `VastBase` | `Npgsql` | رابطه‌ای |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | رابطه‌ای |
| Hana | `Hana` | `Sap.Data.Hana` | درون‌حافظه‌ای |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | چندمدلی |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | ستونی |
| Vertica | `Vertica` | `Vertica.Data` | ستونی |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | ستونی |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | OLAP نهفته |
| Snowflake | `Snowflake` | `Snowflake.Data` | انبار داده ابری |
| Teradata | `Teradata` | `Teradata.Client.Provider` | انبار داده ابری |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | ابری |
| TDengine | `TDengine` | NewLife.TDengine | سری زمانی |
| InfluxDB | `InfluxDB` | داخلی | سری زمانی |
| OpenTSDB | `OpenTSDB` | داخلی | سری زمانی |
| IoTDB | `IoTDB` | داخلی | سری زمانی |
| Prometheus | `Prometheus` | داخلی | سری زمانی |
| MongoDB | `MongoDB` | `MongoDB.Driver` | سندی |
| Presto | `Presto` | `NewLife.Presto` | فدرال |
| Trino | `Trino` | `NewLife.Presto` | فدرال |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | نهفته / شبکه‌ای |
| SonnetDB | `SonnetDB` | `SonnetDB` | نهفته / راه دور |
| Network | `Network` | داخلی | مجازی |

پایگاه‌های داده سازگار با پروتکل به ارائه‌دهنده جدیدی نیاز ندارند؛ نام ارائه‌دهنده در رشته اتصال، نام مستعار داخلی را انتخاب می‌کند:

| پایگاه داده | ارائه‌دهنده مورد استفاده مجدد | نام مستعار ارائه‌دهنده در اتصال |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (حالت MySQL) | `MySql` | `oceanbase` |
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

همین فهرست در زمان اجرا از طریق `DatabaseProducts.All` در دسترس است؛ `DatabaseProducts.ProtocolCount` و `DatabaseProducts.Count` این دو مجموع را برمی‌گردانند. ارائه‌دهنده‌های Access و SqlCe حفظ شده‌اند اما غیرفعال هستند. جزئیات کامل در [ماتریس پشتیبانی پایگاه داده](Doc/数据库支持矩阵.md) آمده است.

## شروع سریع

### نصب

مرجع NuGet (در هر پروژه‌ای):

```
dotnet add package NewLife.XCode
```

یا از اسکلت قالب استفاده کنید:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> گواهی strong-name به‌صورت داخلی تعبیه شده است (newlife.snk)؛ می‌توانید برای یک چارچوب اختصاصی سازمانی دوباره کامپایل کنید.

### تعریف مدل (db.xml)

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

### تولید کلاس‌های موجودیت

- فایل xcodetool.exe را در پوشه دانلود و دو بار کلیک کنید، یا اجرا کنید: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- تولید می‌کند: 用户信息.cs (کلاس داده، بازنویسی می‌شود) + 用户信息.Biz.cs (کلاس کسب‌وکار، بازنویسی نمی‌شود).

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

> هنگام استفاده از حافظه نهان: کمتر از 1000 موجودیت → حافظه نهان کل جدول؛ در غیر این صورت از پرس‌وجوهای معمول / حافظه نهان تک‌شیء استفاده کنید.

## چرا XCode

- **بومی و اصیل**: کاملاً در چین توسعه یافته و هیچ مؤلفه شخص ثالثی ندارد؛ خودکفا و با پشتیبانی بلندمدت.
- **سادگی**: 90٪ سناریوهای کسب‌وکار فقط به عملیات موجودیت روی یک جدول نیاز دارند، بدون SQL دست‌نویس.
- **سازگار با Dapper**: پرس‌وجوهای دلخواه SQL را اجرا و به هر مدل موجودیتی نگاشت می‌کند؛ کاملاً با شیوه استفاده Dapper سازگار است و حافظه نهان، تفکیک خواندن/نوشتن و ردیابی را اضافه می‌کند.
- **کارایی فوق‌العاده**: حافظه نهان چندسطحی در مسیر اصلی + بهینه‌سازی دسته‌ای + اتصال‌های درون‌حافظه؛ سرعت پرس‌وجو می‌تواند بسیار بالاتر از SQL خام باشد.
- **داده‌های عظیم**: راهبردهای بومی صفحه‌بندی و شاردینگ؛ پروژه‌های تولیدی به ده‌ها میلیارد ردیف در هر جدول می‌رسند؛ الگوریتم‌های صفحه‌بندی با پایگاه‌های داده مختلف سازگارند.
- **پایدار و بالغ**: بیش از 20 سال تکامل و اعتبارسنجی گسترده در محیط تولید؛ سازگاری با نسخه‌های قدیمی‌تر .NET Framework (از net45) را حفظ می‌کند.
- **مهاجرت خودکار**: مدل/موجودیت همان طرح است؛ فیلدهای جدید هنگام استقرار خودکار همگام می‌شوند، بدون اسکریپت SQL اضافه.
- **تکامل توزیع‌شده**: راهبردهای شاردینگ بومی در سطح جدول / زمان / کلید اصلی برای تقسیم و مقیاس‌پذیری روان.
- **افزونه‌پذیر**: انتزاع DAL + ارائه‌دهنده‌های جدا؛ آداپتورهای پایگاه داده سفارشی پشتیبانی می‌شوند.

## ویژگی‌های اصلی

<details>
<summary><b>مدل‌سازی و تولید کد</b> (5)</summary>

| ویژگی | مشخصه‌های کلیدی |
| --- | --- |
| مدل XML (Tables/Columns/Indexes) | مدل تنها منبع حقیقت است؛ ویژگی‌ها ایندکس‌ها، محدودیت‌های یکتایی، مقادیر پیش‌فرض، توضیحات و ویژگی‌های گسترده را پوشش می‌دهند. |
| تولیدکننده کد | `xcodetool` (ابزار سراسری / exe) یا قالب T4 در VS، مدل XML را به کلاس‌های موجودیت تبدیل می‌کند. |
| کلاس داده (`.cs`) | در هر بار تولید بازنویسی می‌شود؛ فیلدها و پرس‌وجوهای پایه را نگه می‌دارد. |
| کلاس کسب‌وکار (`.Biz.cs`) | پس از نخستین تولید بازنویسی نمی‌شود؛ منطق سفارشی را اینجا قرار دهید. |
| متدهای تولیدشده خودکار | ایندکس‌ها و ستون‌ها به‌طور خودکار متدهای کمکی `FindByXxx` / `Search` و قالب‌ها را تولید می‌کنند. |

</details>

<details>
<summary><b>مدل اجرایی موجودیت و DAL</b> (7)</summary>

| مؤلفه | مسئولیت |
| --- | --- |
| `IEntity` / `Entity` | مدل دامنه غنی که فیلدها، اعتبارسنجی و چرخه عمر را کپسوله می‌کند. |
| `IEntityOperate` | نقطه ورود عملیات ایستا (Find / FindAll / Query و غیره). |
| `EntityFactory` | کارخانه حافظه نهان فراداده موجودیت. |
| `EntitySession` (`Meta.Session`) | زمینه یک موجودیت روی یک اتصال/جدول مشخص، همراه با حافظه نهان/آمار در سطح نشست. |
| `Meta` | زمینه ایستای موجودیت (طرح جدول، فیلدها، حافظه‌های نهان، سیاست شاردینگ و غیره). |
| `DAL` / `IDatabase` / `IDbSession` | دسترسی یکپارچه به پایگاه داده و عملیات فراداده. |
| `CheckTables()` | طرح را هنگام راه‌اندازی/نخستین دسترسی بررسی و همگام می‌کند؛ بسته به نیاز ناهمگام یا همگام. |

</details>

<details>
<summary><b>زبان پرس‌وجوی DSL</b> (8)</summary>

| توانایی | مشخصه‌های کلیدی |
| --- | --- |
| `IQueryable<T>` LINQ (v12.0) | `Entity<T>.Query` یک `IQueryable<T>` برمی‌گرداند و عملیات استاندارد LINQ مانند `Where/OrderBy/Skip/Take/Count/First/ToList` را پشتیبانی می‌کند. |
| پرس‌وجوهای روان `DAL.Select<T>()` (v12.1) | `DAL.Select<T>()` یک `IQueryable<T>` متصل به اتصال جاری برمی‌گرداند و فراخوانی‌های زنجیره‌ای کامل `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList` را پشتیبانی می‌کند. |
| ویژگی‌های ناوبری (v12.1) | API روان `HasOne`/`HasMany` روابط ناوبری را پیکربندی می‌کند؛ `Include` مسیرها را می‌سازد و دسته‌ای بارگذاری می‌کند؛ `SelectBuilder` از JOIN میان روابط ناوبری پشتیبانی می‌کند. |
| شرایط درون‌خطی `WhereIf` | `Query.WhereIf(condition, predicate)` و `FindAllWhereIf` فیلتر پویا را ممکن می‌کنند. |
| `WhereExpression` | ترکیب زنجیره‌ای عبارت با `&` / `\|` / `Contains` / `Between` / `Like`. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | نقاط ورود پرس‌وجو؛ صفحه‌بندی در `PageFindAll` تعبیه شده است. |
| `Pager` / `PageParameter` | صفحه‌بندی، مرتب‌سازی، آمار `TotalCount` و افزونه‌های دامنه داده را حمل می‌کند. |
| توابع پنجره‌ای (v12.0) | `SelectBuilder.Window` + `WindowFunction` از ROW_NUMBER/RANK/DENSE_RANK و توابع پنجره‌ای تجمیعی پشتیبانی می‌کنند. |

</details>

<details>
<summary><b>سامانه حافظه نهان چندسطحی</b> (6)</summary>

برای بارهای کاری پرس‌وجومحور و کم‌نوشتن طراحی شده است:

| حافظه نهان | مشخصه‌های کلیدی |
| --- | --- |
| `Meta.Count` | حافظه نهان سریع تعداد ردیف (برای بیش از 1000 از ایندکس‌های سیستمی استفاده می‌کند؛ SQLite از Max(identity) به‌همراه جبران دقیق ناهمگام استفاده می‌کند). |
| `EntityCache` (`Meta.Cache.Entities`) | حافظه نهان کل جدول (برای جدول‌های کوچک کمتر از 1000 ردیف توصیه می‌شود؛ برای بیش از 10000 ردیف ممنوع است). |
| `SingleCache` (`Meta.SingleCache[key]`) | حافظه نهان تک‌شیء در سطح دیکشنری بر اساس کلید اصلی/جانشین؛ مناسب جست‌وجوهای نقطه‌ای پرتکرار مانند کاربران. |
| سیاست انقضا | به‌طور پیش‌فرض 60 ثانیه. خواندن‌های منقضی بلافاصله داده کهنه برمی‌گردانند + ناهمگام تازه‌سازی می‌کنند. نوشتن‌ها حافظه نهان را فوراً باطل/به‌روزرسانی می‌کنند. |
| آگاهی از تراکنش | درون یک تراکنش، تغییرات انباشته می‌شوند؛ پس از commit/rollback حافظه‌های نهان به‌طور یکسان پاک یا بازگردانی می‌شوند. |
| حافظه نهان سطح دوم (v12.0) | `CacheInvalidator.Provider` تزریق Redis و هماهنگی ابطال حافظه نهان موجودیت را میان فرایندها از طریق سازوکار نسخه انجام می‌دهد. |

</details>

<details>
<summary><b>مهندسی معکوس و مهاجرت</b> (3)</summary>

| توانایی | مشخصه‌های کلیدی |
| --- | --- |
| مهندسی معکوس طرح | طرح‌ها و ایندکس‌های جدول را به‌صورت معکوس از موجودیت‌ها می‌سازد/تغییر می‌دهد و خودکار سازگار نگه می‌دارد. |
| سیاست مهاجرت هر موجودیت | پیکربندی `Migration` در سطح جدول (ویژگی `Table` در مدل / `[BindTable]` / بازنویسی `TableItem` هنگام راه‌اندازی) راهبرد مهندسی معکوس را برای هر موجودیت کنترل می‌کند (Off / ReadOnly / On / Full). |
| استخراج مدل و مهاجرت میان پایگاه‌های داده | استخراج مدل از هر پایگاه داده + مهاجرت داده میان پایگاه‌های داده (با ابزار همراه DataMigration) را پشتیبانی می‌کند. |

</details>

<details>
<summary><b>شاردینگ (ShardPolicy)</b> (3)</summary>

| توانایی | مشخصه‌های کلیدی |
| --- | --- |
| انتزاع `ShardPolicy` | نمونه `TimeShardPolicy`: نام جدول Table_yyyyMMdd بر اساس تاریخ. |
| مسیریابی شفاف | کد کسب‌وکار همچنان Find / Insert / Update را صدا می‌زند و به نام واقعی جدول کاری ندارد. |
| راهبردهای سفارشی | راهبردهای هش کلید اصلی / زمان / بازه قابل سفارشی‌سازی. |

</details>

<details>
<summary><b>تراکنش‌ها و سازگاری حافظه نهان</b> (3)</summary>

| سناریو | مشخصه‌های کلیدی |
| --- | --- |
| نوشتن‌های غیرتراکنشی | نوشتن‌ها بلافاصله حافظه‌های نهان مرتبط را منقضی و ناهمگام بازسازی می‌کنند و هم‌زمان می‌کوشند شیءهای درون‌حافظه را مستقیم به‌روزرسانی کنند تا سازگاری خواندن/نوشتن حفظ شود. |
| Commit | درون تراکنش، حافظه‌های نهان کل جدول پاک نمی‌شوند؛ فقط شیءهای برخوردکرده به‌صورت محلی تغییر می‌کنند؛ پس از commit یکسان پاک یا تازه‌سازی می‌شوند. |
| Rollback | هنگام rollback، تغییرات انجام‌شده درون تراکنش بازگردانی می‌شوند. |

</details>

<details>
<summary><b>بهینه‌سازی‌های کارایی</b> (6)</summary>

| تکنیک | مشخصه‌های کلیدی |
| --- | --- |
| حافظه نهان چندسطحی | پرس‌وجوهای داغ را از پایگاه داده دور نگه می‌دارد. |
| نوشتن دسته‌ای | عملیات چندفیلدی و چندرکوردی را ادغام می‌کند (بهینه‌سازی داخلی). |
| الگوریتم‌های صفحه‌بندی | برای هر پایگاه داده/نسخه راهبرد بهینه را انتخاب می‌کند. |
| تنبل/ناهمگام | شمارش ردیف، بررسی مدل و تازه‌سازی حافظه نهان همه می‌توانند ناهمگام اجرا شوند. |
| حافظه نهان بازتاب / شتاب‌دهی delegate | دسترسی‌سازهای ویژگی موجودیت را از پیش آماده می‌کند. |
| اتصال درون‌حافظه | ابتدا جدول اصلی را در حافظه نهان می‌گیرد، سپس «شبه JOIN» را در حافظه انجام می‌دهد. |

</details>

<details>
<summary><b>دامنه داده و چندمستأجری</b> (5)</summary>

| توانایی | مشخصه‌های کلیدی |
| --- | --- |
| دامنه داده | کنترل دسترسی داده در سطح ردیف با پنج دامنه: «همه / دپارتمان و زیردپارتمان‌ها / دپارتمان / فقط خود / سفارشی». |
| اتصال دامنه | `DataScopeContext` + `DataScopeFilter` فیلترهای پرس‌وجو را اعمال می‌کنند، هنگام درج مالکیت پیش‌فرض را تعیین می‌کنند و هنگام به‌روزرسانی/حذف اعتبارسنجی انجام می‌دهند؛ نام مستعار سازگاری `DataScopeInterceptor` به خط لوله فیلتر نگاشت می‌شود. |
| پیوستن موجودیت | موجودیت‌ها `IUserScope` / `IDepartmentScope` / `IDataScope` را پیاده‌سازی می‌کنند؛ مدیران دپارتمان به‌طور خودکار در دامنه دید قرار می‌گیرند و داده‌های خود فرد همیشه در دسترس است. |
| چندمستأجری | وقتی موجودیتی `ITenantScope` را پیاده‌سازی کند، `TenantFilter` در پرس‌وجوها فیلتر مستأجر را می‌افزاید، هنگام نوشتن شناسه مستأجر را اعتبارسنجی/پر می‌کند و نوشتن دسته‌ای و شرطی را نیز پوشش می‌دهد؛ خواندن از حافظه نهان از فیلترها عبور می‌کند؛ نام مستعار سازگاری `TenantInterceptor` به خط لوله فیلتر نگاشت می‌شود و EntityBuilder برای کلاس‌های کسب‌وکاری که ستون `TenantId` دارند به‌طور خودکار `ITenantScope` را پیاده‌سازی می‌کند. |
| جزئیات | فیلترهای عملیات (`IEntityFilter` + `EntityContext`، نسخه 12.4) رهگیری پیش/پس از عملیات تکی، دسته‌ای و پرس‌وجو را با اولویت `Order`، عبور از `EntityFilterScope` و فیلتر نوشتن شرطی فراهم می‌کنند؛ هسته CRUD، حافظه نهان، شاردینگ و هماهنگی دسته‌ای را نگه می‌دارد و `IEntityFilter` (موجودیت)، `IDbCommandFilter` (فرمان) و `IDatabase` (ارائه‌دهنده) قراردادهای صریح افزونه هستند. جزئیات: `Doc/实体过滤器（IEntityFilter）.md`، `Doc/插件化架构.md`، `Doc/数据权限.md` و `Doc/权限管理.md`. |

</details>

<details>
<summary><b>پیکربندی چند پایگاه داده</b> (4)</summary>

| توانایی | مشخصه‌های کلیدی |
| --- | --- |
| SQLite به‌عنوان پیش‌فرض | SQLite پیش‌فرض توسعه است (بدون پیکربندی). |
| تنظیمات اتصال | هنگام استقرار، `XCode_{ConnName}` را در فایل پیکربندی یا متغیرهای محیطی تنظیم کنید. |
| شناسه ارائه‌دهنده | رشته اتصال باید شناسه ارائه‌دهنده را داشته باشد (برای نمونه: `provider=MySql;server=...;user=...;******;database=...;`). |
| چند اتصال | چند نام اتصال (ConnName) می‌توانند هم‌زمان در یک فرایند استفاده شوند. |

</details>

### نمونه‌های استفاده

#### شرایط پویا و صفحه‌بندی

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### به‌روزرسانی فیلدهای مشخص (حافظه نهان را دور می‌زند؛ برای استفاده معمول توصیه نمی‌شود)

```csharp
UserInfo.Update(UserInfo._.UserName == "Li Si" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### مرتب‌سازی سفارشی و طرح ستون‌ها

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### ایندکس‌ها و متدهای تولیدشده

ایندکس‌ها را به مدل اضافه کنید:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

پس از تولید دوباره، `FindByUserName` و متدهای کمکی شرط ترکیبی / قالب‌های Search به‌طور خودکار ظاهر می‌شوند.

راهبرد حافظه نهان موجودیت: وقتی `Meta.Session.Count < 1000` باشد، از جست‌وجو در مجموعه درون‌حافظه استفاده کنید؛ در غیر این صورت به پایگاه داده یا حافظه نهان تک‌شیء مراجعه کنید.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### مثال شاردینگ

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // customizable database name policy
    TablePolicy = "{0}_{1:yyyyMMdd}", // table name template
    Step = TimeSpan.FromDays(1)
};
```

سایر کدها مانند Insert / Query بدون تغییر می‌مانند و به‌طور خودکار به جدول تاریخ مربوطه هدایت می‌شوند.

#### نمونه‌های اصلی (حفظ‌شده)

<details>
<summary><b>نمونه‌های اصلی CRUD و پرس‌وجوی پیچیده</b></summary>

##### ایجاد، خواندن، به‌روزرسانی، حذف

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

##### پرس‌وجوی پیچیده

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Zhang San" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### معیارهای عملکرد

| قابلیت | معیار (محیط معمول) | یادداشت‌ها |
| ---- | ---------------- | ---- |
| درج تک‌ماشینی | تا حدود ~890k TPS | آزمون‌های ترکیبی دسته‌ای / حافظه نهان + SQLite / دیسک RAM |
| پرس‌وجوی تک‌ماشینی | تا حدود ~1.8 میلیارد QPS | سناریوهای جدول کوچک + حافظه نهان موجودیت / حافظه نهان تک‌شیء |
| حجم داده هر جدول | ده‌ها میلیارد در محیط تولید | راهبردهای صفحه‌بندی + شاردینگ |

> کارایی واقعی به نوع پایگاه داده / سخت‌افزار / راهبرد شاردینگ / نرخ اصابت حافظه نهان بستگی دارد.

### پرسش‌های متداول

- چرا نخستین Count سریع است؟ `Meta.Count` از ایندکس‌های سیستمی استفاده می‌کند؛ SQLite ممکن است ابتدا بیشینه identity را بگیرد و سپس ناهمگام دقیق‌تر کند.
- پس از یک به‌روزرسانی، حافظه نهان چه زمانی سازگار می‌شود؟ نوشتن‌های همین فرایند فوراً بازتاب می‌یابند؛ میان فرایندها باید منتظر انقضای حافظه نهان بمانید یا از راهبرد ابطال فعال استفاده کنید.
- آیا می‌توان مهاجرت خودکار را غیرفعال کرد؟ `Migration=Off` را تنظیم کنید (سراسری یا برای هر جدول)، یا بر حسب نیاز از ReadOnly/On/Full استفاده کنید.
- پرس‌وجوهای پیچیده چندجدولی؟ ترکیب چند پرس‌وجوی تک‌جدولی + اتصال درون‌حافظه توصیه می‌شود (با اصابت حافظه نهان سریع‌تر و ساختار روشن‌تر است).

## نقشه زیست‌بوم

NewLife یک زیست‌بوم لایه‌ای از پروژه‌های متن‌باز با نسخه‌بندی مستقل است. نقشه زیر عیناً در همه مخزن‌های NewLife استفاده می‌شود؛ هر پروژه به مخزن خود و بسته اصلی NuGet خود پیوند دارد.

| پروژه | کارکرد | دانلودها |
| --- | --- | --- |
| **پایه** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | ثبت لاگ، پیکربندی، حافظه نهان، شبکه، سریال‌سازی، زمان‌بندی و ردیابی APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | میان‌افزار داده: جدول‌های منفرد در مقیاس ده‌ها میلیارد ردیف، شاردینگ خودکار، تفکیک خواندن/نوشتن، بیش از 10 پایگاه داده. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | کتابخانه شبکه پرکارایی: 1.77M pps / 14.5 Gbps روی یک ماشین (TCP 1KB، 2026-10)، 4M اتصال TCP دیرپا. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | چارچوب ارتباط پروتکلی و RPC برای برنامه‌های کلاینت/سرور و دستگاه‌های IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | برنامه‌های .NET را به‌عنوان دیمن سیستم‌عامل نصب می‌کند: سرویس‌های Windows و systemd لینوکس. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | قالب‌های پروژه `dotnet new` برای پروژه‌های کنسول، وب، API، سرویس، داده و IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **داده و پیام‌رسانی** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | کلاینت Redis با تأخیر میکروثانیه‌ای، میلیون‌ها عملیات در ثانیه و صف‌های پیام داخلی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | کلاینت RocketMQ کاملاً مدیریت‌شده برای Apache RocketMQ و Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | کلاینت و سرور MQTT، شامل اتصال به Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | پایگاه داده هیبریدی به C#: نهفته یا شبکه‌ای، رابطه‌ای، سری زمانی، صف پیام و KV در یک بسته. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | درایور MySql و لایه کمکی ساخته‌شده روی پشته داده NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | درایور ADO.NET کاملاً مدیریت‌شده TDengine با انتقال‌های REST، WebSocket و RPC بومی، بدون وابستگی بومی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | درایور ADO.NET کاملاً C# برای Presto/Trino بدون هیچ وابستگی شخص ثالث و با یکپارچگی ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **وب و توزیع‌شده** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | چارچوب سریع پلتفرم مدیریت: مجوزها، SSO، سرور OAuth و اسکلت‌بندی CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | نمونه فرانت‌اند جداشده برای Cube: بک‌اند WebAPI با Swagger به‌همراه کلاینت‌های React، Vue و Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | پلتفرم سرویس توزیع‌شده: مدیریت گره، APM، مرکز پیکربندی، رجیستری و مرکز انتشار. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | پلتفرم زمان‌بندی کارهای توزیع‌شده و داده بلادرنگ با شاردینگ، تلاش مجدد و پرکردن عقب‌افتاده. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **هوش مصنوعی و بینایی** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | کلاینت یکپارچه برای 46 ارائه‌دهنده LLM به‌همراه ChatAI، یک برنامه گفتگوی وب آماده اجرا. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | شالوده تصویرپردازی کاملاً مدیریت‌شده: مدل پیکسل، قراردادهای کدک، رسم و فراداده بدون هیچ وابستگی بومی. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | الگوریتم‌های بینایی: OCR، بارکد، تشخیص شیء و تشخیص چهره بر پایه NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | یادگیری ماشین جدولی برای .NET: جدول‌های پایگاه داده و برگه‌های Excel را به مدل‌های پیش‌بینی و طبقه‌بندی قابل استقرار تبدیل می‌کند. | — |
| **صنعتی و IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | کتابخانه استاندارد IoT که قراردادهای پروتکل و انتزاع‌های دستگاه را تعریف می‌کند. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | پیاده‌سازی Modbus TCP/RTU/ASCII بر پایه NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | پروتکل PLC زیمنس بر پایه NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | پروتکل PLC Omron بر پایه NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | پروتکل PLC Mitsubishi Melsec بر پایه NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | درایور ارتباط PLC Schneider ساخته‌شده روی Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | کلاینت OPC برای دسترسی به داده صنعتی. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | پشته پروتکل اتوماسیون ساختمان BACnet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | پروتکل گسترده‌باند کم‌مصرف LoRaWAN برای اتصال IoT در فواصل دور. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | پلتفرم IoT متن‌باز سبک با مدیریت گیت‌وی و دستگاه. | — |
| **تله‌ماتیک خودرو** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | پروتکل موقعیت‌یابی خودرو JT/T 808: بیش از 70 بدنه پیام، 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | پروتکل پلتفرم به پلتفرم JT/T 809 برای سازمان‌های حمل‌ونقل. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | ویدیوی درون‌خودرو JT/T 1078: تجزیه RTP، بازبسته‌بندی FLV/fMP4 و پخش زنده. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **مؤلفه‌های دامنه** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | یک بسته برای Excel، Word، PPT، PDF و بیش از 15 قالب سند. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | صدای چندپلتفرمی: کدک‌ها، ورودی/خروجی دستگاه، DSP، ظرف‌ها و پخش جریانی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | کدک‌های ویدیو، قالب‌های ظرف، پردازش فریم و پخش جریانی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | رابط یکپارچه روی Baidu، AMap، Tencent و Tianditu با ژئوکدینگ و تبدیل مختصات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | مکانیابی جغرافیایی IPv4 با پایگاه داده نگاشت‌شده در حافظه به‌صورت آفلاین و API آنلاین به‌عنوان جایگزین. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | کتابخانه تشخیص تعطیلات چین و روزهای کاری جابه‌جاشده با داده سالانه داخلی و پشتیبانی از جشن‌های قمری، کاملاً آفلاین. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **ابزارها و محصولات** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | جعبه ابزار توسعه‌دهنده: شبکه، پورت سریال، رمزنگاری، عبارت باقاعده، Modbus و MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | افزونه‌های آزمون واحد: کلاس‌های پایه آزمون، آزمون‌های داده‌گرا و کمک‌تابع‌های تزریق وابستگی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | سیستم مدیریت کد منبع Git خودمیزبان. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | هنگام اجرا از یک میزبان قدیمی، زمان اجرای .NET متناسب را به‌طور خودکار نصب می‌کند. | — |

> نشان‌ها بسته اصلی هر پروژه را نشان می‌دهند؛ بسته‌های پوسته، افزونه و ماهواره‌ای در صفحه‌های NuGet هر پروژه فهرست شده‌اند. بیش از 30 بسته که در اینجا فهرست نشده‌اند (FTP، افزونه‌های Office، درایورهای پروتکل و بیشتر) در [سازمان NewLifeX](https://github.com/NewLifeX) و در [newlifex.com](https://newlifex.com) در دسترس هستند.

## مستندات

- [ناوبری مستندات XCode](Doc/XCode文档导航.md): فهرست کامل مستندات، گروه‌بندی‌شده بر اساس ماژول
- [راهنمای کاربر XCode](Doc/XCode使用手册.md): مرور کامل شیوه استفاده
- [طراحی معماری](Doc/架构设计.md): لایه‌بندی، مؤلفه‌ها و تصمیم‌های کلیدی طراحی
- [بومی‌سازی چندزبانه](Doc/多语言本地化.md): مدل پیام، جدول‌های زبان و بازنویسی‌های زمان اجرا
- مستندات آنلاین: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): تاریخچه نسخه‌ها

## مشارکت

### ساخت و آزمون

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- موارد آزمون را زیر `XUnitTest.XCode` اضافه کنید؛ پیشنهادهای مرتبط با کارایی باید بنچمارک یا توضیح داشته باشند.
- از قراردادهای مخزن پیروی کنید (نام قوی، چند TFM، توضیحات XML، کامپایل شرطی).
- تغییرات API عمومی به راهبرد مهاجرت نیاز دارند (Obsolete → حذف).

### انتشار

یک برچسب با پیشوند `v` (برای نمونه `v2026.1018`) را push کنید تا `.github/workflows/publish.yml` فعال شود. این گردش‌کار XCode، XCodeTool و بسته‌های ارائه‌دهنده (`XCode.MySql`، `XCode.SQLite`، `XCode.SqlServer`، `XCode.Oracle`، `XCode.PostgreSQL`، `XCode.Presto`، `XCode.TDengine`، `XCode.DaMeng`، `XCode.DB2`، `XCode.KingBase`، `XCode.HighGo`، `XCode.SonnetDB`) را بسته‌بندی و به NuGet.org و GitHub Packages ارسال می‌کند.

### بازخورد

- Issue / PR پذیرفته می‌شود: بهینه‌سازی کارایی / ارائه‌دهنده پایگاه داده جدید / بهبود مستندات.
- پیش از ارسال، مطمئن شوید `dotnet build` و آزمون‌های واحد مرتبط موفق می‌شوند؛ قراردادهای مخزن برای سبک کد و پیام کامیت را رعایت کنید.
- خطاها و پیشنهادها را از طریق [Issue](https://github.com/NewLifeX/NewLife.XCode/issues) گزارش دهید؛ از Star و PR استقبال می‌کنیم.

## تیم

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

تیم NewLife در سال 2002 بنیان‌گذاری شد و بیش از دو دهه را در زیست‌بوم .NET و IoT گذرانده است؛ نزدیک به 100 پروژه متن‌باز (که 44 از آن‌ها هسته این نقشه هستند) را نگهداری می‌کند و راه‌حل‌های یکپارچه نرم‌افزاری و سخت‌افزاری برای صنایع برق، لجستیک، بهداشت و درمان، کنترل صنعتی و اینترنت ارائه می‌دهد. شعار ما این است: «دانش ارشدیت نمی‌شناسد — تسلط، احترام می‌آورد».

مؤلفه‌های متن‌باز <!--nuget-total:start-->6.48M<!--nuget-total:end--> بار از NuGet دانلود شده‌اند (در کل زیست‌بوم، تا 2026-10).

وب‌سایت: https://newlifex.com · سازمان متن‌باز: https://github.com/NewLifeX

<details>
<summary>حساب رسمی WeChat: 智能大石头 (برای دنبال‌کردن اسکن کنید)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## مجوز

MIT، کاملاً باز. استفاده تجاری / تغییر / بازتوزیع مجاز است (برای استقرارهای خصوصی می‌توانید «NewLife» را با برند سازمان خود جایگزین کنید). گواهی strong-name `newlife.snk` به‌صورت داخلی همراه است.

> اگر این پروژه به شما کمک می‌کند، لطفاً آن را Star کنید، با تیم خود به اشتراک بگذارید یا پیشنهادهای بهبود را از طریق Issue/PR بفرستید.
