# NewLife.XCode - وسيط بيانات / ORM فائق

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ قد تكون هذه الترجمة قديمة، بما في ذلك هيكلها؛ النسخة المعتمدة هي [README بالإنجليزية](README.md).

**NewLife.XCode** هو وسيط بيانات .NET عالي الأداء يركّز على «CRUD + أداء فائق + بيانات ضخمة». يشمل التخزين المؤقت متعدد المستويات، والنمذجة/الترحيل التلقائي، وتجزئة الجداول، والاستعلامات قوية النوع، والترحيل بين قواعد البيانات. يدعم MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner وغيرها. تصل عمليات النشر في بيئات الإنتاج إلى عشرات المليارات من الصفوف لكل جدول، ويمكن أن يبلغ معدل نقل الاستعلامات مليارات QPS (مع استراتيجيات التخزين المؤقت).

التوثيق: https://newlifex.com/xcode   مجموعات QQ المجتمعية: 1600800 / 1600838

**المحتويات**: [البدء السريع](#البدء-السريع) · [لماذا XCode](#لماذا-xcode) · [الميزات الرئيسية](#الميزات-الرئيسية) · [خريطة المنظومة](#خريطة-المنظومة) · [التوثيق](#التوثيق) · [المساهمة](#المساهمة) · [الفريق](#الفريق) · [الترخيص](#الترخيص)

## قواعد البيانات المدعومة

يتصل XCode بكل قاعدة بيانات عبر حزمة برنامج تشغيل ADO.NET منفصلة. ثبّت الحزمة المناسبة لقاعدة بياناتك؛ وعند غياب برنامج التشغيل تذكر رسالة الخطأ أيضًا الحزمة المطلوب إضافتها. يدعم XCode حاليًا **33 مزوّد بروتوكول اتصال مدمجًا** (علائقية، ومضمّنة، وسلاسل زمنية، وعمودية، ومستندية، واستعلامات اتحادية، ومستودعات بيانات سحابية)، ويغطي **55 قاعدة بيانات** إجمالًا: 33 مزوّدًا مخصصًا بالإضافة إلى **22 قاعدة بيانات متوافقة مع البروتوكول** تعيد استخدام مزوّد MySQL أو PostgreSQL أو Prometheus.

| قاعدة البيانات | المزوّد | حزمة NuGet للبرنامج | النوع |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | علائقية |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | علائقية |
| PostgreSQL | `PostgreSQL` | `Npgsql` | علائقية |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | علائقية |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | مدمجة |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | علائقية |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | علائقية |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | علائقية |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | علائقية |
| Kingbase | `KingBase` | `Kdbndp` | علائقية |
| HighGo | `HighGo` | `Nhgdb` | علائقية |
| VastBase | `VastBase` | `Npgsql` | علائقية |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | علائقية |
| Hana | `Hana` | `Sap.Data.Hana` | في الذاكرة |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | متعددة النماذج |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | عمودية |
| Vertica | `Vertica` | `Vertica.Data` | عمودية |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | عمودية |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | OLAP مدمج |
| Snowflake | `Snowflake` | `Snowflake.Data` | مستودع بيانات سحابي |
| Teradata | `Teradata` | `Teradata.Client.Provider` | مستودع بيانات سحابي |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | سحابية |
| TDengine | `TDengine` | NewLife.TDengine | سلاسل زمنية |
| InfluxDB | `InfluxDB` | مدمج | سلاسل زمنية |
| OpenTSDB | `OpenTSDB` | مدمج | سلاسل زمنية |
| IoTDB | `IoTDB` | مدمج | سلاسل زمنية |
| Prometheus | `Prometheus` | مدمج | سلاسل زمنية |
| MongoDB | `MongoDB` | `MongoDB.Driver` | مستندية |
| Presto | `Presto` | `NewLife.Presto` | اتحادية |
| Trino | `Trino` | `NewLife.Presto` | اتحادية |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | مدمجة / شبكة |
| SonnetDB | `SonnetDB` | `SonnetDB` | مدمجة / بعيدة |
| Network | `Network` | مدمج | افتراضية |

لا تحتاج قواعد البيانات المتوافقة مع البروتوكول إلى مزوّد جديد؛ اسم المزوّد في سلسلة الاتصال يختار الاسم المستعار المدمج:

| قاعدة البيانات | المزوّد المعاد استخدامه | الاسم المستعار للمزوّد في الاتصال |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (وضع MySQL) | `MySql` | `oceanbase` |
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

يتوفر الكتالوج نفسه في وقت التشغيل عبر `DatabaseProducts.All`، ويعيد `DatabaseProducts.ProtocolCount` و`DatabaseProducts.Count` الرقمين الإجماليين. مزوّدا Access وSqlCe محفوظان لكنهما معطّلان.

## البدء السريع

### التثبيت

مرجع NuGet (أي مشروع):

```
dotnet add package NewLife.XCode
```

أو استخدم سقالة القالب:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> شهادة التوقيع القوي مدمجة (newlife.snk)؛ ويمكنك إعادة الترجمة لإطار عمل خاص بمؤسستك.

### تعريف النموذج (db.xml)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Tables Version="1.0" Output="MyEntity" NameSpace="Model" BaseClass="Entity" ConnName="DB">
  <Table Name="UserInfo" Description="معلومات المستخدم">
    <Columns>
      <Column Name="Id" DataType="Int32" Identity="True" PrimaryKey="True" Description="معرّف العضو" />
      <Column Name="UserName" DataType="String" Nullable="False" Description="اسم العضو" />
      <Column Name="Password" DataType="String" Nullable="False" Description="كلمة مرور العضو" />
      <Column Name="Age" DataType="Int32" Description="عمر العضو" />
    </Columns>
  </Table>
</Tables>
```

### توليد فئات الكيانات

- نزّل xcodetool.exe إلى الدليل وانقر عليه نقرًا مزدوجًا، أو شغّل: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- يُولِّد: 用户信息.cs (فئة البيانات، تُستبدل) + 用户信息.Biz.cs (فئة الأعمال، لا تُستبدل).

### CRUD

```csharp
using XCode;

var user = new UserInfo { UserName = "زانغ سان", Password = "123456", Age = 18 };
user.Insert();
Console.WriteLine("تم إدراج سجل جديد، معرّف المستخدم: " + user.Id);

var u2 = UserInfo.FindById(user.Id);
u2.Age = 19;
u2.Update();

var list = UserInfo.FindAll(UserInfo._.Age > 10 & UserInfo._.UserName == "زانغ سان");
UserInfo.FindById(user.Id)?.Delete();
```

> عند استخدام ذاكرات التخزين المؤقت: أقل من 1000 كيان → ذاكرة كاملة للجدول؛ وإلا فاستخدم الاستعلامات العادية / ذاكرة الكائن الواحد.

## لماذا XCode

- **تطوير ذاتي وأصيل**: مطوَّر بالكامل محليًا دون أي مكوّنات من طرف ثالث، ومسيطر عليه ذاتيًا ومدعوم بصيانة طويلة الأمد.
- **البساطة**: 90% من سيناريوهات الأعمال تحتاج فقط إلى عمليات كيان على جدول واحد، دون كتابة SQL يدويًا.
- **متوافق مع Dapper**: ينفّذ استعلامات SQL عشوائية ويحوّلها إلى أي نموذج كيان؛ متوافق تمامًا مع استخدام Dapper مع إضافة التخزين المؤقت وفصل القراءة/الكتابة والتتبّع.
- **أداء فائق**: تخزين مؤقت متعدد المستويات على المسار الأساسي + تحسين الدفعات + الربط داخل الذاكرة؛ ويمكن أن تتجاوز سرعة الاستعلام SQL الخام بكثير.
- **بيانات ضخمة**: استراتيجيات أصلية لتقسيم الصفحات وتجزئة الجداول؛ وتصل المشاريع الإنتاجية إلى عشرات المليارات من الصفوف لكل جدول؛ وتتكيّف خوارزميات تقسيم الصفحات مع قواعد بيانات متعددة.
- **مستقر وناضج**: أكثر من 20 عامًا من التطور والتحقق الواسع في بيئات الإنتاج؛ ويحافظ على التوافق مع إصدارات .NET Framework الأقدم (من net45).
- **ترحيل تلقائي**: النموذج/الكيان هو المخطط؛ وتُزامَن الحقول الجديدة تلقائيًا عند النشر، دون سكربتات SQL إضافية.
- **تطور موزّع**: استراتيجيات أصلية للتجزئة على مستوى الجدول / الوقت / المفتاح الأساسي لتحقيق تقسيم وتوسّع سلسين.
- **قابل للتوصيل**: تجريد DAL + موفرو خدمات منفصلون؛ وموائمات قواعد بيانات مخصّصة مدعومة.

## الميزات الرئيسية

<details>
<summary><b>النمذجة وتوليد الشيفرة</b> (5)</summary>

| الميزة | الخصائص الرئيسية |
| --- | --- |
| نموذج XML (Tables/Columns/Indexes) | النموذج هو المصدر الوحيد للحقيقة؛ وتغطي السمات الفهارسَ وقيود التفرّد والقيم الافتراضية والأوصاف والخصائص الموسّعة. |
| مولّد الشيفرة | يحوّل `xcodetool` (أداة عامة / exe) أو قالب T4 في VS نموذج XML إلى فئات كيانات. |
| فئة البيانات (`.cs`) | تُستبدل مع كل عملية توليد؛ وتحتوي الحقول والاستعلامات الأساسية. |
| فئة الأعمال (`.Biz.cs`) | لا تُستبدل بعد التوليد الأول؛ ضع منطقك المخصّص هنا. |
| الطرق المولَّدة تلقائيًا | تُنتج الفهارس والأعمدة طرقًا مساعدة وقوالب `FindByXxx` / `Search` تلقائيًا. |

</details>

<details>
<summary><b>وقت تشغيل الكيانات وDAL</b> (7)</summary>

| المكوّن | المسؤولية |
| --- | --- |
| `IEntity` / `Entity` | نموذج مجال ثري يغلّف الحقول والتحقق ودورة الحياة. |
| `IEntityOperate` | نقطة الدخول الثابتة للعمليات (Find / FindAll / Query وغيرها). |
| `EntityFactory` | مصنع الذاكرة المؤقتة للبيانات الوصفية للكيانات. |
| `EntitySession` (`Meta.Session`) | سياق الكيان على اتصال/جدول محدّد، مع ذاكرة مؤقتة وإحصاءات على مستوى الجلسة. |
| `Meta` | السياق الثابت للكيان (مخطط الجدول، الحقول، ذاكرات التخزين المؤقت، سياسة التجزئة، إلخ). |
| `DAL` / `IDatabase` / `IDbSession` | وصول موحّد إلى قاعدة البيانات وعمليات البيانات الوصفية. |
| `CheckTables()` | يفحص المخطط ويزامنه عند بدء التشغيل/أول وصول، بشكل غير متزامن أو متزامن حسب الحاجة. |

</details>

<details>
<summary><b>لغة استعلام DSL</b> (8)</summary>

| القدرة | الخصائص الرئيسية |
| --- | --- |
| `IQueryable<T>` LINQ (v12.0) | يُعيد `Entity<T>.Query` كائن `IQueryable<T>` يدعم عمليات LINQ القياسية مثل `Where/OrderBy/Skip/Take/Count/First/ToList`. |
| استعلامات `DAL.Select<T>()` السلسة (v12.1) | يُعيد `DAL.Select<T>()` كائن `IQueryable<T>` مرتبطًا بالاتصال الحالي، ويدعم الاستدعاءات السلسة الكاملة `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| خصائص التنقّل (v12.1) | تضبط واجهة `HasOne`/`HasMany` Fluent علاقات التنقّل؛ ويبني `Include` المسارات ويحمِّل على دفعات؛ ويدعم `SelectBuilder` عمليات JOIN عبر علاقات التنقّل. |
| شروط `WhereIf` المضمّنة | يمكّن `Query.WhereIf(condition, predicate)` و`FindAllWhereIf` التصفية الديناميكية. |
| `WhereExpression` | تركيب تعبيرات متسلسل بـ `&` / `\|` / `Contains` / `Between` / `Like`. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | نقاط دخول الاستعلام، مع تقسيم الصفحات مدمج في `PageFindAll`. |
| `Pager` / `PageParameter` | يحمل تقسيم الصفحات والترتيب وإحصاء `TotalCount` وامتدادات نطاق البيانات. |
| دوال النوافذ (v12.0) | يدعم `SelectBuilder.Window` + `WindowFunction` دوال ROW_NUMBER/RANK/DENSE_RANK ودوال النوافذ التجميعية. |

</details>

<details>
<summary><b>نظام تخزين مؤقت متعدد المستويات</b> (6)</summary>

مصمَّم لأحمال القراءة الكثيفة والكتابة الخفيفة:

| ذاكرة التخزين المؤقت | الخصائص الرئيسية |
| --- | --- |
| `Meta.Count` | ذاكرة سريعة لعدد الصفوف (تستخدم فهارس النظام عندما >1000؛ ويستخدم SQLite قيمة Max(identity) مع تعويض دقيق غير متزامن). |
| `EntityCache` (`Meta.Cache.Entities`) | ذاكرة كاملة للجدول (يُنصح بها للجداول الصغيرة <1000 صف؛ وممنوعة فوق 10000 صف). |
| `SingleCache` (`Meta.SingleCache[key]`) | ذاكرة على مستوى القاموس لكائن واحد حسب المفتاح الأساسي/البديل؛ مناسبة للاستعلامات المتكرّرة بنقطة بحث مثل المستخدمين. |
| سياسة الانتهاء | 60 ثانية افتراضيًا. القراءات المنتهية تُعيد بيانات قديمة فورًا + تحديثًا غير متزامن. والكتابات تُبطل/تحدّث ذاكرات التخزين المؤقت فورًا. |
| الوعي بالمعاملات | داخل المعاملة تتراكم التعديلات؛ وتُمسح ذاكرات التخزين المؤقت أو تُرجَع بشكل موحّد بعد الالتزام/التراجع. |
| ذاكرة المستوى الثاني (v12.0) | يحقن `CacheInvalidator.Provider` خدمة Redis وينسّق إبطال ذاكرة الكيانات بين العمليات عبر آلية الإصدارات. |

</details>

<details>
<summary><b>الهندسة العكسية والترحيل</b> (3)</summary>

| القدرة | الخصائص الرئيسية |
| --- | --- |
| الهندسة العكسية للمخطط | يُنشئ/يعدّل مخططات الجداول والفهارس من الكيانات بشكل عكسي، ويحافظ على تناسقها تلقائيًا. |
| سياسة الترحيل لكل كيان | إعداد `Migration` على مستوى الجدول (سمة `Table` في النموذج / `[BindTable]` / تجاوز `TableItem` عند بدء التشغيل) يتحكّم في استراتيجية الهندسة العكسية لكل كيان (Off / ReadOnly / On / Full). |
| استخراج النموذج والترحيل بين قواعد البيانات | يدعم استخراج النموذج من أي قاعدة بيانات + ترحيل البيانات بين قواعد بيانات مختلفة (بأداة DataMigration المرافقة). |

</details>

<details>
<summary><b>تجزئة الجداول (ShardPolicy)</b> (3)</summary>

| القدرة | الخصائص الرئيسية |
| --- | --- |
| تجريد `ShardPolicy` | مثال `TimeShardPolicy`: اسم الجدول Table_yyyyMMdd حسب التاريخ. |
| توجيه شفّاف | ما زال كود الأعمال يستدعي Find / Insert / Update ولا يهتم باسم الجدول الفعلي. |
| استراتيجيات مخصّصة | إمكانية تخصيص استراتيجيات تجزئة المفتاح الأساسي / الوقت / النطاق. |

</details>

<details>
<summary><b>المعاملات واتساق التخزين المؤقت</b> (3)</summary>

| السيناريو | الخصائص الرئيسية |
| --- | --- |
| الكتابات غير المعاملاتية | تنتهي صلاحية ذاكرات التخزين المؤقت المرتبطة فورًا وتُعاد بناؤها بشكل غير متزامن، مع محاولة تحديث الكائنات في الذاكرة مباشرة لتحقيق اتساق القراءة/الكتابة. |
| الالتزام (Commit) | داخل المعاملة لا تُمسح ذاكرات الجدول الكاملة؛ بل تُعدّل الكائنات المصابة محليًا فقط؛ وبعد الالتزام تُمسح أو تُحدَّث بشكل موحّد. |
| التراجع (Rollback) | عند التراجع تُرجَع التعديلات التي أُجريت داخل المعاملة. |

</details>

<details>
<summary><b>تحسينات الأداء</b> (6)</summary>

| التقنية | الخصائص الرئيسية |
| --- | --- |
| التخزين المؤقت متعدد المستويات | يُبقي الاستعلامات الساخنة بعيدًا عن قاعدة البيانات. |
| الكتابة على دفعات | تدمج عمليات الحقول المتعددة والسجلات المتعددة (تحسين داخلي). |
| خوارزميات تقسيم الصفحات | تختار الاستراتيجية المثلى حسب قاعدة البيانات/الإصدار. |
| التحميل الكسول/غير المتزامن | يمكن تشغيل عدّ الصفوف وفحص النموذج وتحديث ذاكرات التخزين المؤقت كلها بشكل غير متزامن. |
| تخزين الانعكاس المؤقت / تسريع المفوّضات | تُهيّئ مسبقًا وصولات خصائص الكيانات. |
| الربط داخل الذاكرة | يخزّن الجدول الرئيسي مؤقتًا أولًا، ثم ينفّذ «ربطًا شبهيًا» في الذاكرة. |

</details>

<details>
<summary><b>نطاق البيانات وتعدّد المستأجرين</b> (5)</summary>

| القدرة | الخصائص الرئيسية |
| --- | --- |
| نطاق البيانات | تحكّم في الوصول إلى البيانات على مستوى الصف يدعم خمسة نطاقات: «الكل / القسم والأقسام الفرعية / القسم / الذات فقط / مخصّص». |
| ربط النطاق | يطبّق `DataScopeContext` + `DataScopeInterceptor` مرشّحات الاستعلام تلقائيًا، والملكية الافتراضية عند الإدراج، والتحقق عند التحديث/الحذف. |
| اشتراك الكيانات | تنفّذ الكيانات `IUserScope` / `IDepartmentScope` / `IDataScope`؛ ويُدرَج مديرو الأقسام تلقائيًا في النطاق المرئي، وتبقى بيانات المستخدم نفسه متاحة دائمًا. |
| تعدّد المستأجرين | بعد أن ينفّذ الكيان `ITenantScope`، يضيف `TenantInterceptor` مرشّحات المستأجر تلقائيًا على الاستعلامات ويتحقق/يملأ معرّف المستأجر عند الكتابة؛ وينفّذ EntityBuilder تلقائيًا `ITenantScope` لفئات الأعمال التي تحتوي عمود `TenantId`. |
| التفاصيل | راجع `Doc/数据权限.md` و`Doc/权限管理.md` للتفاصيل. |

</details>

<details>
<summary><b>إعداد قواعد بيانات متعددة</b> (4)</summary>

| القدرة | الخصائص الرئيسية |
| --- | --- |
| SQLite افتراضيًا | SQLite هو الافتراضي للتطوير (بدون أي إعداد). |
| إعدادات الاتصال | عند النشر، اضبط `XCode_{ConnName}` في ملف الإعدادات أو في متغيّرات البيئة. |
| معرّف الموفر | يجب أن تتضمّن سلسلة الاتصال معرّف الموفر (مثال: `provider=MySql;server=...;user=...;******;database=...;`). |
| اتصالات متعددة | يمكن استخدام أسماء اتصال (ConnName) متعددة لقواعد بيانات مختلفة معًا في العملية نفسها. |

</details>

### أمثلة الاستخدام

#### شروط ديناميكية وتقسيم صفحات

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### تحديث حقول محدّدة (يتجاوز التخزين المؤقت؛ غير موصى به للاستخدام العادي)

```csharp
UserInfo.Update(UserInfo._.UserName == "لي سي" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### ترتيب مخصّص وإسقاط أعمدة

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### الفهارس والطرق المولَّدة

أضف فهارس إلى النموذج:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

بعد إعادة التوليد، تظهر تلقائيًا `FindByUserName` والطرق المساعدة للشروط المركّبة / قوالب Search.

استراتيجية ذاكرة الكيانات المؤقتة: عندما يكون `Meta.Session.Count < 1000`، استخدم البحث في المجموعة داخل الذاكرة؛ وإلا فارجع إلى قاعدة البيانات أو إلى ذاكرة الكائن الواحد.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### مثال على التجزئة

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // سياسة قابلة للتخصيص لاسم قاعدة البيانات
    TablePolicy = "{0}_{1:yyyyMMdd}", // قالب اسم الجدول
    Step = TimeSpan.FromDays(1)
};
```

تبقى بقية الشيفرة مثل Insert / Query دون تغيير وتُوجَّه تلقائيًا إلى جدول التاريخ المناسب.

#### الأمثلة الأصلية (محفوظة)

<details>
<summary><b>أمثلة CRUD الأصلية والاستعلامات المعقّدة</b></summary>

##### إنشاء وقراءة وتحديث وحذف

```csharp
var user = new UserInfo();
user.UserName = "زانغ سان";
user.Password = "123456";
user.Age = 18;
user.Insert();
Console.WriteLine("تم إدراج سجل جديد، معرّف المستخدم: " + user.Id);

var u = UserInfo.FindById(1);
u.UserName = "زانغ سان";
u.Password = "123456";
u.Age = 19;
u.Update();

u = UserInfo.FindById(1);
Console.WriteLine($"تم تحديث عمر المستخدم ذي المعرّف={u.Id} إلى: {u.Age}");
```

##### استعلام معقّد

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "زانغ سان" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### معايير الأداء

| القدرة | القياس (بيئة نمطية) | ملاحظات |
| ---- | ---------------- | ---- |
| إدراج على جهاز واحد | حتى ~890 ألف TPS | اختبارات مزيج الدفعات / الذاكرة المؤقتة + SQLite / قرص RAM |
| استعلام على جهاز واحد | حتى ~1.8 مليار QPS | سيناريوهات الجداول الصغيرة + ذاكرة الكيانات / ذاكرة الكائن الواحد |
| حجم البيانات لكل جدول | عشرات المليارات في الإنتاج | استراتيجيات تقسيم الصفحات + التجزئة |

> يعتمد الأداء الفعلي على نوع قاعدة البيانات / العتاد / استراتيجية التجزئة / نسبة إصابة الذاكرة المؤقتة.

### الأسئلة الشائعة

- لماذا يكون Count الأول سريعًا؟ يستخدم `Meta.Count` فهارس النظام؛ وقد يأخذ SQLite أولًا القيمة العظمى للهوية ثم يصحّح بشكل غير متزامن.
- متى يتّسق التخزين المؤقت بعد التحديث؟ تنعكس الكتابات في العملية الحالية فورًا؛ وعبر العمليات انتظر انتهاء صلاحية الذاكرة أو استخدم استراتيجية إبطال نشطة.
- هل يمكن تعطيل الترحيل التلقائي؟ اضبط `Migration=Off` (عالميًا أو لكل جدول)، أو استخدم ReadOnly/On/Full حسب الحاجة.
- استعلامات معقّدة متعددة الجداول؟ يُنصح باستعلامات متعددة لجداول مفردة + ربط في الذاكرة (أسرع مع إصابات الذاكرة وأوضح بنية).

## التوثيق

- [دليل توثيق XCode](Doc/XCode文档导航.md): فهرس مستندات كامل مجمَّع حسب الوحدة
- [دليل استخدام XCode](Doc/XCode使用手册.md): جولة استخدام من البداية إلى النهاية
- [تصميم البنية](Doc/架构设计.md): الطبقات والمكوّنات وقرارات التصميم الأساسية
- [الترجمة متعددة اللغات](Doc/多语言本地化.md): نموذج الرسائل وجداول اللغة والتجاوزات في وقت التشغيل
- التوثيق على الإنترنت: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): سجل الإصدارات

## المساهمة

### البناء والاختبار

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- أضف حالات الاختبار تحت `XUnitTest.XCode`؛ ويجب أن تتضمّن اقتراحات الأداء قياسات أو تفسيرات.
- اتبع اتفاقيات المستودع (التوقيع القوي، تعدّد TFM، تعليقات XML، الترجمة الشرطية).
- تتطلّب تغييرات واجهة API العامة استراتيجية ترحيل (Obsolete → الإزالة).

### الإصدار

ادفع وسمًا يبدأ بـ `v` (مثل `v2026.1018`) لتشغيل `.github/workflows/publish.yml`. تقوم سير العمل بحزم XCode وXCodeTool وحزم الموفرين (`XCode.MySql`، `XCode.SQLite`، `XCode.SqlServer`، `XCode.Oracle`، `XCode.PostgreSQL`، `XCode.Presto`، `XCode.TDengine`، `XCode.DaMeng`، `XCode.DB2`، `XCode.KingBase`، `XCode.HighGo`) ودفعها إلى NuGet.org وGitHub Packages.

### التغذية الراجعة

- نرحّب بالمشكلات وطلبات الدمج: تحسين الأداء / موفرو قواعد بيانات جدد / تحسينات التوثيق.
- قبل الإرسال، تأكد من نجاح `dotnet build` واختبارات الوحدة ذات الصلة؛ واتبع اتفاقيات المستودع في أسلوب الشيفرة ورسائل الالتزام.
- أبلغ عن الأخطاء والاقتراحات عبر [Issue](https://github.com/NewLifeX/NewLife.XCode/issues)؛ والنجوم وطلبات الدمج مرحّب بها.

## خريطة المنظومة

تُنظَّم منظومة NewLife في طبقات حسب التبعيات، ولكل مشروع إصداره المستقل ونشره المستقل. الخريطة أدناه متطابقة حرفيًا في جميع مستودعات NewLife؛ ويرتبط كل مشروع بمستودع الشيفرة وبحزمة NuGet المقابلة له.

| المشروع | الوظيفة | التنزيلات |
| --- | --- | --- |
| **الأساس** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | المكتبة الأساسية الجوهرية لمنظومة NewLife: توفّر بشكل موحّد التسجيل والتهيئة والتخزين المؤقت والشبكات والتسلسل والجدولة الزمنية وتتبّع APM، مع الجمع بين الأداء العالي وانخفاض تخصيص الذاكرة. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | وسيط بيانات .NET عالي الأداء: يوفّر التخزين المؤقت متعدد المستويات والتقسيم التلقائي للجداول وقواعد البيانات والاستعلامات قوية الأنواع، فيدعم جداول مفردة بمستوى عشرات المليارات من الصفوف ويتوافق مع عشرات قواعد البيانات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | مكتبة اتصالات شبكية .NET عالية الأداء: تدعم TCP/UDP وبروتوكول SRMP، وسجّلت على جهاز واحد 1.77 مليون pps و4 ملايين اتصال طويل الأمد. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | إطار اتصال عن بُعد موحّد لـ .NET: يحمل RPC والدفع المتدفّق وإرسال أوامر الأجهزة والتحديث التلقائي عبر SRMP وHTTP وWebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | إطار خدمات متعدّد المنصات لتطبيقات .NET طويلة التشغيل: يثبّت البرنامج خدمة نظام، ويوفّر بشكل موحّد التشغيل والإيقاف والمراقبة وإعادة التشغيل والتعافي الذاتي. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | مجموعة قوالب dotnet new لمشاريع NewLife: تغطي لوحة الإدارة وWebApi وطبقة البيانات والمهام الخلفية وحراسة النظام وخدمات الشبكة. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **تخزين البيانات والرسائل** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | عميل Redis عالي الأداء لـ .NET: زمن استجابة بمستوى الميكروثانية، مع تجمّع اتصالات وقوائم رسائل مدمجين، ومتوافق مع Redis في Alibaba Cloud وTencent Cloud وHuawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | عميل RocketMQ مُدار بالكامل لـ .NET: يدعم الاتصال عبر Remoting وgRPC معًا، بلا اعتماديات خارجية، ومتوافق مع Apache RocketMQ وخدمات رسائل سحابية من مزوّدين متعددين. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | تنفيذ بروتوكول MQTT بلا اعتماديات خارجية: توفّر الحزمة نفسها العميل والوسيط Broker، وتغطي الإصدارات من 3.1 إلى 5.0، مع دعم العناقيد والتجسير ومحرّك قواعد مدمج. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | قاعدة بيانات هجينة بلغة C# خالصة: تعمل بوضعين مدمج وشبكي، ويدمج محرّك واحد العلائقية والسلاسل الزمنية وقوائم الرسائل ومخازن المفتاح-القيمة، ويكفي نسخ المجلد للنسخ الاحتياطي والترحيل. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | برنامج تشغيل MySQL ADO.NET بلغة C# خالصة وبلا اعتماديات خارجية: يرفع الإنتاجية عبر الكتابة الدفعية بأسلوب خط الأنابيب والتنفيذ غير المتزامن الشامل، ويدعم XCode وEF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | برنامج تشغيل TDengine ADO.NET بلغة C# خالصة: يختار تلقائيًا وفق العنوان بين REST وWebSocket وRPC الأصلي، ولا يحتاج الأولان إلى مكتبات ديناميكية محلية. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | برنامج تشغيل ADO.NET بلغة C# خالصة وبلا اعتماديات خارجية: حزمة واحدة تتوافق مع PrestoDB وTrino، مع أولوية لدعم XCode ودعم EF Core/EF6 للقراءة فقط. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web والأنظمة الموزّعة** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | بنية تحتية سريعة لتطوير لوحات الإدارة على .NET: يكفي تعريف الكيانات لتحصل على لوحة إدارة بصلاحيات المستخدمين وواجهات API قياسية، مع دعم مدمج لـ SSO وخادم OAuth وتعدّد المستأجرين. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | سمة واجهة أمامية لـ Cube مبنية على Vue 3 + Element Plus: يكفي تعريف المتحكّمات وبيانات الحقول الوصفية في الخلفية للحصول على صفحات CRUD جاهزة، مع دعم التجاوز الجزئي والتجميع بالواجهات المصغّرة. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | سمة واجهة أمامية لـ Cube مبنية على React 19 + Ant Design 6: تولّد القوائم والنماذج وفق بيانات الحقول الوصفية من الخلفية، ومع NewLife.Cube يكفي إضافة الحزمة للحصول على لوحة إدارة متكاملة. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | تجمع منصة واحدة تسجيل التطبيقات الموزّعة واكتشافها والتهيئة والمراقبة والنشر والبوابة؛ ويكفي التطبيق سطران من الشيفرة وتثبيت وكيل واحد على العقدة للانضمام. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | منصة توزيع المهام والحوسبة الفورية للبيانات بلغة .NET خالصة: تقسّم المهام الكبيرة إلى أجزاء متوازية وتعيد المحاولة تلقائيًا عند الفشل، ويكفي العمل كتابة Handler واحد. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **الذكاء الاصطناعي والواجهات والرؤية** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | مكتبة ذكاء اصطناعي مفتوحة المصدر لـ .NET: تربط 47 مزوّد خدمة نماذج عبر واجهة IChatClient الموحّدة، وتوفّر استدعاء الدوال وMCP والقدرات متعدّدة الوسائط والمتعدّدة الوكلاء. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | نظام محادثة ويب قياسي مفتوح المصدر وبوابة AI مبنيان على NewLife.AI: يوفّران المحادثة متعدّدة النماذج وإدارة المهارات والاستخدام، ويمكن نشرهما مستقلين أو تضمينهما في ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | مكتبة صور .NET مُدارة بالكامل: تنجز الترميز وفك الترميز للصيغ المتعددة ومعالجة البكسلات والرسم ثنائي الأبعاد دون الحاجة إلى مكوّنات رسوميات النظام، وتدعم NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | إطار واجهات متعدّد المنصات للواجهات البشرية-الآلية HMI في التحكّم الصناعي ولوحات المراقبة ومكاتب الابتكار التقني المحلي: يوفّر بأسلوب مُدار بالكامل شجرة الواجهة والتخطيط والأنماط وتوجيه الإدخال، مع أولوية للجسر الأصلي والرسم الذاتي كبديل احتياطي. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | مكتبة فهم بصري لـ .NET: تحوّل البكسلات إلى نصوص وباركود وأجسام ووجوه قابلة للبحث واتخاذ القرار، مع محرّك تعرّف قابل للاستبدال. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | مكتبة تعلّم آلي لبيانات الجداول والبيانات المتدفّقة لـ .NET: تحوّل جداول العمل إلى نماذج قابلة للنشر عبر أربع خطوات هي جلب البيانات والتدريب والحفظ والتنبؤ، وتعيد استخدام نتائج التدريب الخارجية عبر ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **الصناعة وإنترنت الأشياء** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | مكتبة معايير لإنترنت الأشياء: تعرّف واجهة موحّدة لبرامج التشغيل ونموذج الأجهزة وعقود النقل، وتفصل منصات IoT عن برامج تشغيل العتاد، وتوفّر برامج تشغيل عامة للمنفذ التسلسلي وTCP وHTTP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | مكتبة بروتوكول Modbus للمواقع الصناعية: تجمع طرفي الرئيس والتابع، وتغطي 19 رمز وظيفة والنقل عبر TCP/UDP/RTU/ASCII، وتدعم الجمع الدفعي بدمج العناوين المتتالية. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | مكتبة بروتوكول Siemens S7: تصل بأسلوب مُدار بالكامل إلى سلاسل S7-200 حتى S7-1500 وغيرها، وتدعم قراءة نطاقات DB ومناطق الإدخال/الإخراج وكتابتها، وتضمّ محاكي PLC مدمجًا ويمكن استخدامها برنامج تشغيل قياسيًا لـ IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | مكتبة بروتوكول PLC من Omron: تغطي طرازات الشبكة والمنفذ التسلسلي عبر FINS/TCP وFINS/UDP وHostLink، وتنجز قراءة مناطق التخزين وكتابتها ومراقبة الأجهزة بلا اعتماديات خارجية. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | مكتبة اتصال PLC من Mitsubishi: تغطي سلاسل FX وQ وiQ-R وغيرها عبر FxLinks التسلسلي وإطارات MC وSLMP الإيثرنت، وهي مُدارة بالكامل ولا تعتمد على مكتبات ترخيص تجارية. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | برنامج تشغيل اتصال PLC من Schneider: يحلّل العناوين الأصلية مثل %MW و%M و%I و%QW عبر Modbus TCP، ويخفي تفاصيل البروتوكول بالقراءة والكتابة على شكل وسوم والتحويل التلقائي للأنواع. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | برنامج تشغيل بروتوكولي OPC UA وOPC DA: يوحّد نوعَي خادم OPC في واجهة قراءة وكتابة لنقاط IoT، ويعيد نتائج مع رمز الجودة والطابع الزمني، موجّهًا للتحكّم في العمليات والجمع في التصنيع. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | مكدّس بروتوكول BACnet/IP لأتمتة المباني: ينفّذ بأسلوب مُدار بالكامل اكتشاف الأجهزة وقراءة الخصائص وكتابتها والاشتراك في تغييرات COV ومعالجة الإنذارات، ويجمع العميل والخادم، ويمكن استخدامه برنامج تشغيل لمنصات IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | مكدّس كامل لخادمَي شبكة LoRaWAN وتطبيقاتها: منفّذ بلغة C# خالصة، يتصل ببوابات Semtech وينجز انضمام OTAA/ABP وجدولة الإرسال الهابط لفئتي Class A/C وحفظ البيانات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | منصة إنترنت أشياء خفيفة وبوابة طرفية: تتصل بالأجهزة في الاتجاه الجنوبي عبر برامج تشغيل NewLife.IoT، وترفع البيانات وتنزّل التحكّم في الاتجاه الشمالي عبر HTTP/MQTT، ويمكن استخدامها هيكلًا لمنصة مخصّصة. | — |
| **تليماتيكا المركبات** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | سلسلة كاملة لتحديد مواقع المركبات ومراقبتها وفق JT/T 808: تغطي إصدارات البروتوكول 2011/2013/2019 وأكثر من 70 جسم رسالة، مع بوابة TCP ولوحة إدارة ويب وخدمات استهلاك البيانات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | بروتوكول JT/T 809 لربط المنصّات وفق المعيار الوزاري: يوفّر العميل والخادم لمنصّات الإشراف على النقل بين المستويات الأعلى والأدنى، ويدعم تشفير الوصلة، ويغطي رسائل الأعمال في الإصدارات 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | بروتوكول JT/T 1078 لفيديو المركبات: يحلّل RTP ويعيد تغليفه بصيغتي FLV/fMP4، ويوفّر الوصول عبر TCP/UDP والبث المباشر عبر HTTP/WebSocket وإعادة تشغيل التسجيلات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **مكوّنات المجال** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | مكتبة مستندات مكتبية مفتوحة المصدر لـ .NET: تقرأ وتكتب Excel وWord وPPT وPDF وغيرها بشكل موحّد بلا اعتماديات خارجية، وتوفّر للتحرير بالذكاء الاصطناعي لقطات للبنية ورقعًا مرتبطة بنقاط إرساء. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | مكتبة معالجة صوتية متعدّدة المنصات لـ .NET: تنفّذ الترميز وفك الترميز وDSP والمعالجة المسبقة للكلام وقراءة الحاويات وكتابتها بأسلوب مُدار أولًا، مع إمكانية تركيب سلسلة الإشارات بحرية. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | مكتبة فيديو لـ .NET موجّهة لمراقبة إنترنت الأشياء والبث المباشر: تنظّم الترميز وفك الترميز والحاويات ودفع البث عبر API على مستوى الإطار، وتغطي ONVIF وGB/T 28181 وغيرها من سيناريوهات الفيديو. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | توحّد واجهة IMap واحدة خدمات الخرائط مثل Baidu وAMap وTencent وTianditu، مع تحويل الإحداثيات وقاطع الدائرة متعدّد المفاتيح مدمجين، بحيث ينتقل التطبيق بين المزوّدين دون تعديل الشيفرة. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | مكتبة تحديد موقع عناوين IPv4 موجّهة للخوادم: تعتمد دون اتصال بحثًا ثنائيًا بالتعيين في الذاكرة لتجنّب تحميل الجدول كاملًا، وتوفّر في الوضع المتصل استعلامًا اختياريًا مع تخزين مؤقت، وملف البيانات يُحدَّث تلقائيًا. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | مكتبة عطل صينية تعمل دون اتصال للحضور والجداول والفوترة: تضمّ ترتيبات العطل وأيام العمل المعدّلة للسنوات السابقة، ويمكنها استنتاج السنوات المستقبلية، مع التقويم القمري والفصول الشمسية الأربعة والعشرين. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **الأدوات والمنتجات** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | صندوق أدوات متعدّد المنصات ويعمل دون اتصال للمطوّرين وفِرق التشغيل: يدمج توليد الشيفرة وتصحيح الشبكات والأجهزة الصناعية والتشفير وفك التشفير والتعبيرات النمطية ومعالجة النصوص وغيرها. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | مكتبة للتحكّم في ترتيب تنفيذ اختبارات xUnit: تدعم التنفيذ بترتيب الشيفرة المصدرية، ويمكنها تحديد الأولوية بسمة TestOrder، لتعمل الحالات المعتمدة على تسلسل معيّن كما هو متوقّع. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | مضيف خادم وكيل: تستضيف العملية الواحدة إعادة توجيه منافذ NAT والوكيل الأمامي والعكسي لـ HTTP، ويمكن تثبيتها خدمة نظام، وتدعم التحديث الفوري للتهيئة وNativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | منصة Git للاستضافة الذاتية جاهزة للاستخدام: تدعم المستودعات العامة والخاصة والصلاحيات على مستويي الفِرق والأفراد، وتضمّ تصفّح الشيفرة ومراجعة Blame وتدقيق العمليات. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | مثبّت بيئة تشغيل .NET يمكن تشغيله من مضيف أقدم: يختار تلقائيًا إصدار LTS/STS وفق النظام ويثبّته بصمت، ويغطي إصدارات Windows القديمة وLinux. | — |

> تعرض الشارات الحزمة الرئيسية لكل مشروع؛ ويعرض OPC حزمتي UA وDA جنبًا إلى جنب، أما بقية حزم السمات وحزم الإضافات والحزم التابعة فمذكورة في صفحاتها على NuGet. للمكوّنات الأخرى غير المدرجة في الجدول (إضافات Office وبرامج تشغيل البروتوكولات والسمات وغيرها) انظر [منظمة NewLifeX](https://github.com/NewLifeX) و[newlifex.com](https://newlifex.com).

## الفريق

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

تأسّس فريق NewLife في عام 2002، وكرّس أكثر من عشرين عامًا لمنظومة تقنيات .NET وإنترنت الأشياء والذكاء الاصطناعي، ويقود ما يقارب 100 مشروع مفتوح المصدر (تضمّ خريطة المنظومة 48 مشروعًا رئيسيًا)، ومبدؤه "لا أسبقية في التعلّم — الإتقان يكسب الاحترام".

تغطي المشاريع مفتوحة المصدر قطاعات الطاقة والخدمات اللوجستية والشحن السريع والرعاية الصحية وإلكترونيات السيارات والتحكّم الصناعي والتعليم والتجارة الإلكترونية العابرة للحدود وإدارة المؤسسات والإنترنت والبيانات الضخمة والابتكار التقني المحلي، وتقدّم لهذه القطاعات حلولًا متكاملة تجمع البرمجيات والعتاد.

نُزّلت المكوّنات مفتوحة المصدر <!--nuget-total:start-->6.97M<!--nuget-total:end--> مرة من NuGet (على مستوى المنظومة بأكملها، حتى 2026-12).

الموقع: https://newlifex.com · المنظمة مفتوحة المصدر: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>حساب WeChat الرسمي: 智能大石头 (امسح للاشتراك)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## الترخيص

MIT، مفتوح بالكامل. يُسمح بالاستخدام التجاري / التعديل / إعادة التوزيع (يمكنك استبدال "NewLife" بعلامة مؤسستك للنشر الخاص). شهادة التوقيع القوي `newlife.snk` مدمجة.

> إذا ساعدك هذا المشروع، فيرجى منحه نجمة، أو مشاركته مع فريقك، أو إرسال اقتراحات تحسين عبر Issue/PR.
