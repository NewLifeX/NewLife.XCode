# NewLife.XCode - มิดเดิลแวร์ข้อมูล / Super ORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ คำแปลนี้อาจล้าสมัย รวมถึงโครงสร้างของเอกสาร; ฉบับที่ถือเป็นทางการคือ [README ภาษาอังกฤษ](README.md)

**NewLife.XCode** คือมิดเดิลแวร์ข้อมูล .NET ประสิทธิภาพสูงที่เน้น "CRUD + ประสิทธิภาพสูงสุด + ข้อมูลมหาศาล" ประกอบด้วยแคชหลายระดับ การสร้างแบบจำลอง/ไมเกรชันอัตโนมัติ การแบ่งตาราง (sharding) การสอบถามแบบ strongly-typed และการย้ายข้อมูลข้ามฐานข้อมูล รองรับ MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network virtual database / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner และอื่น ๆ; เอนจินที่เข้ากันได้กับโปรโตคอล MySQL และ PostgreSQL (TiDB / Doris / StarRocks / openGauss / Redshift และอื่น ๆ) ใช้ผู้ให้บริการเหล่านั้นซ้ำ การติดตั้งในโปรดักชันมีข้อมูลถึงระดับหมื่นล้านแถวต่อตาราง และปริมาณการสอบถามสามารถสูงถึงระดับพันล้าน QPS (เมื่อใช้กลยุทธ์แคช)

เอกสาร: https://newlifex.com/xcode   กลุ่ม QQ ชุมชน: 1600800 / 1600838

**สารบัญ**: [เริ่มต้นอย่างรวดเร็ว](#เริ่มต้นอย่างรวดเร็ว) · [ทำไมต้อง XCode](#ทำไมต้อง-xcode) · [คุณสมบัติหลัก](#คุณสมบัติหลัก) · [แผนผังระบบนิเวศ](#แผนผังระบบนิเวศ) · [เอกสาร](#เอกสาร) · [การมีส่วนร่วม](#การมีส่วนร่วม) · [ทีมงาน](#ทีมงาน) · [สัญญาอนุญาต](#สัญญาอนุญาต)

## ฐานข้อมูลที่รองรับ

XCode เข้าถึงทุกฐานข้อมูลผ่านแพ็กเกจไดรเวอร์ ADO.NET แยกต่างหาก ติดตั้งแพ็กเกจให้ตรงกับฐานข้อมูลของคุณ; เมื่อไม่มีไดรเวอร์ ข้อความข้อผิดพลาดจะระบุชื่อแพ็กเกจที่ต้องเพิ่มด้วย ปัจจุบันมี**ผู้ให้บริการโปรโตคอลการสื่อสาร 33 ราย**ในตัว — รีเลชันแนล ฝังตัว อนุกรมเวลา คอลัมน์ เอกสาร สหพันธ์ และคลังข้อมูลบนคลาวด์ — ครอบคลุม**ฐานข้อมูล 55 ตัว**ทั้งหมด: ผู้ให้บริการเฉพาะ 33 ราย บวก**ฐานข้อมูลที่เข้ากันได้กับโปรโตคอล 22 ตัว**ที่ใช้ผู้ให้บริการ MySQL, PostgreSQL หรือ Prometheus ซ้ำ

| ฐานข้อมูล | ผู้ให้บริการ | แพ็กเกจไดรเวอร์ NuGet | ประเภท |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | รีเลชันแนล |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | รีเลชันแนล |
| PostgreSQL | `PostgreSQL` | `Npgsql` | รีเลชันแนล |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | รีเลชันแนล |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | ฝังตัว |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | รีเลชันแนล |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | รีเลชันแนล |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | รีเลชันแนล |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | รีเลชันแนล |
| Kingbase | `KingBase` | `Kdbndp` | รีเลชันแนล |
| HighGo | `HighGo` | `Nhgdb` | รีเลชันแนล |
| VastBase | `VastBase` | `Npgsql` | รีเลชันแนล |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | รีเลชันแนล |
| Hana | `Hana` | `Sap.Data.Hana` | ในหน่วยความจำ |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | หลายโมเดล |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | คอลัมน์ |
| Vertica | `Vertica` | `Vertica.Data` | คอลัมน์ |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | คอลัมน์ |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | OLAP ฝังตัว |
| Snowflake | `Snowflake` | `Snowflake.Data` | คลังข้อมูลคลาวด์ |
| Teradata | `Teradata` | `Teradata.Client.Provider` | คลังข้อมูลคลาวด์ |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | คลาวด์ |
| TDengine | `TDengine` | NewLife.TDengine | อนุกรมเวลา |
| InfluxDB | `InfluxDB` | ในตัว | อนุกรมเวลา |
| OpenTSDB | `OpenTSDB` | ในตัว | อนุกรมเวลา |
| IoTDB | `IoTDB` | ในตัว | อนุกรมเวลา |
| Prometheus | `Prometheus` | ในตัว | อนุกรมเวลา |
| MongoDB | `MongoDB` | `MongoDB.Driver` | เอกสาร |
| Presto | `Presto` | `NewLife.Presto` | สหพันธ์ |
| Trino | `Trino` | `NewLife.Presto` | สหพันธ์ |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | ฝังตัว / เครือข่าย |
| SonnetDB | `SonnetDB` | `SonnetDB` | ฝังตัว / รีโมท |
| Network | `Network` | ในตัว | เสมือน |

ฐานข้อมูลที่เข้ากันได้กับโปรโตคอลไม่ต้องใช้ผู้ให้บริการใหม่; ชื่อผู้ให้บริการในสตริงการเชื่อมต่อจะเลือกนามแฝงที่มีในตัว:

| ฐานข้อมูล | ผู้ให้บริการที่ใช้ซ้ำ | นามแฝงผู้ให้บริการในสตริงเชื่อมต่อ |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (โหมด MySQL) | `MySql` | `oceanbase` |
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

แคตตาล็อกเดียวกันนี้ใช้งานได้ขณะรันผ่าน `DatabaseProducts.All`; `DatabaseProducts.ProtocolCount` และ `DatabaseProducts.Count` คืนค่าผลรวมทั้งสอง ผู้ให้บริการ Access และ SqlCe ยังคงอยู่แต่ถูกปิดใช้งาน

## เริ่มต้นอย่างรวดเร็ว

### การติดตั้ง

อ้างอิง NuGet (โปรเจ็กต์ใดก็ได้):

```
dotnet add package NewLife.XCode
```

หรือใช้โครงจากเทมเพลต:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> ใบรับรอง strong-name ฝังมาในแพ็กเกจ (newlife.snk); คุณสามารถคอมไพล์ใหม่สำหรับกรอบองค์กรส่วนตัวได้

### กำหนดแบบจำลอง (db.xml)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Tables Version="1.0" Output="MyEntity" NameSpace="Model" BaseClass="Entity" ConnName="DB">
  <Table Name="UserInfo" Description="ข้อมูลผู้ใช้">
    <Columns>
      <Column Name="Id" DataType="Int32" Identity="True" PrimaryKey="True" Description="รหัสสมาชิก" />
      <Column Name="UserName" DataType="String" Nullable="False" Description="ชื่อสมาชิก" />
      <Column Name="Password" DataType="String" Nullable="False" Description="รหัสผ่านสมาชิก" />
      <Column Name="Age" DataType="Int32" Description="อายุสมาชิก" />
    </Columns>
  </Table>
</Tables>
```

### สร้างคลาสเอนทิตี

- ดาวน์โหลด xcodetool.exe ไว้ในไดเรกทอรีแล้วดับเบิลคลิก หรือรัน: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`
- สร้างไฟล์: 用户信息.cs (คลาสข้อมูล, ถูกเขียนทับ) + 用户信息.Biz.cs (คลาสธุรกิจ, ไม่ถูกเขียนทับ)

### CRUD

```csharp
using XCode;

var user = new UserInfo { UserName = "สมชาย ใจดี", Password = "123456", Age = 18 };
user.Insert();
Console.WriteLine("เพิ่มระเบียนใหม่แล้ว, รหัสผู้ใช้: " + user.Id);

var u2 = UserInfo.FindById(user.Id);
u2.Age = 19;
u2.Update();

var list = UserInfo.FindAll(UserInfo._.Age > 10 & UserInfo._.UserName == "สมชาย ใจดี");
UserInfo.FindById(user.Id)?.Delete();
```

> เมื่อใช้แคช: เอนทิตีน้อยกว่า 1000 รายการ → แคชทั้งตาราง; มิฉะนั้นใช้การสอบถามปกติ / แคชออบเจ็กต์เดี่ยว

## ทำไมต้อง XCode

- **พัฒนาเองและเป็นต้นฉบับ**: พัฒนาทั้งหมดในประเทศจีนโดยไม่มีคอมโพเนนต์ของบุคคลที่สาม ควบคุมเองได้และได้รับการบำรุงรักษาระยะยาว
- **เรียบง่าย**: 90% ของสถานการณ์ธุรกิจต้องการเพียงการดำเนินการกับเอนทิตีตารางเดียว โดยไม่ต้องเขียน SQL ด้วยมือ
- **เข้ากันได้กับ Dapper**: รันคำสั่ง SQL ใด ๆ และแมปกับโมเดลเอนทิตีใดก็ได้; เข้ากันได้เต็มที่กับการใช้งาน Dapper พร้อมเพิ่มแคช การแยกอ่าน/เขียน และ tracing
- **ประสิทธิภาพสูงสุด**: แคชหลายระดับบนเส้นทางหลัก + การปรับแต่งแบบกลุ่ม + การเชื่อมโยงในหน่วยความจำ; ความเร็วในการสอบถามสามารถสูงกว่า SQL ดิบมาก
- **ข้อมูลมหาศาล**: กลยุทธ์การแบ่งหน้าและ sharding แบบเนทีฟ; โปรเจกต์โปรดักชันมีข้อมูลถึงระดับหมื่นล้านแถวต่อตาราง; อัลกอริทึมการแบ่งหน้าปรับให้เข้ากับฐานข้อมูลหลายประเภท
- **เสถียรและเป็นผู้ใหญ่**: วิวัฒนาการกว่า 20 ปีและผ่านการตรวจสอบในโปรดักชันอย่างกว้างขวาง; รักษาความเข้ากันได้กับ .NET Framework เวอร์ชันเก่า (ตั้งแต่ net45)
- **ไมเกรชันอัตโนมัติ**: แบบจำลอง/เอนทิตีคือสคีมา; ฟิลด์ใหม่ถูกซิงโครไนซ์อัตโนมัติเมื่อดีพลอย โดยไม่ต้องมีสคริปต์ SQL เพิ่มเติม
- **วิวัฒนาการแบบกระจาย**: กลยุทธ์ sharding ระดับตาราง / เวลา / คีย์หลักแบบเนทีฟ สำหรับการแยกและขยายอย่างราบรื่น
- **ปลั๊กอินได้**: นามธรรม DAL + ผู้ให้บริการแยกส่วน; รองรับอะแดปเตอร์ฐานข้อมูลที่กำหนดเอง

## คุณสมบัติหลัก

<details>
<summary><b>การสร้างแบบจำลอง &amp; การสร้างโค้ด</b> (5)</summary>

| คุณสมบัติ | ลักษณะเด่น |
| --- | --- |
| แบบจำลอง XML (Tables/Columns/Indexes) | แบบจำลองเป็นแหล่งความจริงเดียว; แอตทริบิวต์ครอบคลุมดัชนี ข้อจำกัด unique ค่าเริ่มต้น คำอธิบาย และพร็อพเพอร์ตีเสริม |
| ตัวสร้างโค้ด | `xcodetool` (โกลบอลทูล / exe) หรือเทมเพลต T4 ของ VS เปลี่ยนแบบจำลอง XML เป็นคลาสเอนทิตี |
| คลาสข้อมูล (`.cs`) | ถูกเขียนทับทุกครั้งที่สร้าง; เก็บฟิลด์และการสอบถามพื้นฐาน |
| คลาสธุรกิจ (`.Biz.cs`) | ไม่ถูกเขียนทับหลังการสร้างครั้งแรก; วางตรรกะที่กำหนดเองที่นี่ |
| เมธอดที่สร้างอัตโนมัติ | ดัชนีและคอลัมน์สร้างเมธอดช่วย `FindByXxx` / `Search` และเทมเพลตโดยอัตโนมัติ |

</details>

<details>
<summary><b>รันไทม์เอนทิตี &amp; DAL</b> (7)</summary>

| คอมโพเนนต์ | หน้าที่ |
| --- | --- |
| `IEntity` / `Entity` | โมเดลโดเมนที่สมบูรณ์ซึ่งห่อหุ้มฟิลด์ การตรวจสอบ และวงจรชีวิต |
| `IEntityOperate` | จุดเข้าดำเนินการแบบสแตติก (Find / FindAll / Query ฯลฯ) |
| `EntityFactory` | แฟกทอรีแคชเมทาดาทาของเอนทิตี |
| `EntitySession` (`Meta.Session`) | บริบทของเอนทิตีบนการเชื่อมต่อ/ตารางที่ระบุ พร้อมแคช/สถิติระดับเซสชัน |
| `Meta` | บริบทสแตติกของเอนทิตี (สคีมาตาราง ฟิลด์ แคช นโยบาย sharding ฯลฯ) |
| `DAL` / `IDatabase` / `IDbSession` | การเข้าถึงฐานข้อมูลและปฏิบัติการเมทาดาทาแบบรวมศูนย์ |
| `CheckTables()` | ตรวจสอบและซิงโครไนซ์สคีมาขณะเริ่มต้น/เข้าถึงครั้งแรก แบบอะซิงโครนัสหรือซิงโครนัสตามต้องการ |

</details>

<details>
<summary><b>DSL การสอบถาม</b> (8)</summary>

| ความสามารถ | ลักษณะเด่น |
| --- | --- |
| `IQueryable<T>` LINQ (v12.0) | `Entity<T>.Query` คืน `IQueryable<T>` รองรับการดำเนินการ LINQ มาตรฐาน เช่น `Where/OrderBy/Skip/Take/Count/First/ToList` |
| การสอบถาม fluent `DAL.Select<T>()` (v12.1) | `DAL.Select<T>()` คืน `IQueryable<T>` ที่ผูกกับการเชื่อมต่อปัจจุบัน รองรับการเรียก fluent แบบเชื่อมต่อเต็มรูปแบบ `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList` |
| พร็อพเพอร์ตีนำทาง (v12.1) | Fluent API `HasOne`/`HasMany` กำหนดความสัมพันธ์แบบนำทาง; `Include` สร้างพาธและโหลดแบบกลุ่ม; `SelectBuilder` รองรับ JOIN ข้ามความสัมพันธ์แบบนำทาง |
| เงื่อนไขแบบอินไลน์ `WhereIf` | `Query.WhereIf(condition, predicate)` และ `FindAllWhereIf` ช่วยให้กรองแบบไดนามิก |
| `WhereExpression` | การประกอบนิพจน์แบบเชื่อมต่อ `&` / `\|` / `Contains` / `Between` / `Like` |
| `Find` / `FindAll` / `Query` / `PageFindAll` | จุดเข้าของการสอบถาม โดยมีการแบ่งหน้าในตัวที่ `PageFindAll` |
| `Pager` / `PageParameter` | พาการแบ่งหน้า การเรียงลำดับ สถิติ `TotalCount` และส่วนขยายขอบเขตข้อมูล |
| ฟังก์ชันหน้าต่าง (v12.0) | `SelectBuilder.Window` + `WindowFunction` รองรับ ROW_NUMBER/RANK/DENSE_RANK และฟังก์ชันหน้าต่างแบบรวม |

</details>

<details>
<summary><b>ระบบแคชหลายระดับ</b> (6)</summary>

ออกแบบสำหรับงานที่อ่านมากเขียนน้อย:

| แคช | ลักษณะเด่น |
| --- | --- |
| `Meta.Count` | แคชจำนวนแถวแบบเร็ว (ใช้ดัชนีระบบเมื่อ >1000; SQLite ใช้ Max(identity) พร้อมการชดเชยค่าที่แน่นอนแบบอะซิงโครนัส) |
| `EntityCache` (`Meta.Cache.Entities`) | แคชทั้งตาราง (แนะนำสำหรับตารางเล็ก <1000 แถว; ห้ามใช้เกิน 10000 แถว) |
| `SingleCache` (`Meta.SingleCache[key]`) | แคชออบเจ็กต์เดี่ยวระดับ Dictionary ตามคีย์หลัก/คีย์สำรอง; เหมาะกับการค้นหาแบบจุดที่ทำบ่อย เช่น ผู้ใช้ |
| นโยบายหมดอายุ | ค่าเริ่มต้น 60 วินาที การอ่านที่หมดอายุจะคืนข้อมูลเก่าทันที + รีเฟรชแบบอะซิงโครนัส การเขียนจะทำให้แคชหมดอายุ/อัปเดตทันที |
| รับรู้ทรานแซกชัน | ภายในทรานแซกชัน การแก้ไขจะถูกสะสม; แคชจะถูกล้างหรือย้อนกลับอย่างสม่ำเสมอหลัง commit/rollback |
| แคชระดับที่สอง (v12.0) | `CacheInvalidator.Provider` ฉีด Redis และประสานการล้างแคชเอนทิตีข้ามโปรเซสผ่านกลไกเวอร์ชัน |

</details>

<details>
<summary><b>Reverse Engineering &amp; ไมเกรชัน</b> (3)</summary>

| ความสามารถ | ลักษณะเด่น |
| --- | --- |
| Reverse engineering สคีมา | สร้าง/แก้ไขสคีมาตารางและดัชนีแบบย้อนกลับจากเอนทิตี และรักษาความสอดคล้องโดยอัตโนมัติ |
| นโยบายไมเกรชันต่อเอนทิตี | การกำหนดค่า `Migration` ระดับตาราง (แอตทริบิวต์ `Table` ในแบบจำลอง / `[BindTable]` / การแทนที่ตอนเริ่มต้นด้วย `TableItem`) ควบคุมกลยุทธ์ reverse engineering ต่อเอนทิตี (Off / ReadOnly / On / Full) |
| การดึงแบบจำลอง &amp; การย้ายข้อมูลข้ามฐานข้อมูล | รองรับการดึงแบบจำลองจากฐานข้อมูลใด ๆ + การย้ายข้อมูลข้ามฐานข้อมูล (ด้วยเครื่องมือเสริม DataMigration) |

</details>

<details>
<summary><b>Sharding (ShardPolicy)</b> (3)</summary>

| ความสามารถ | ลักษณะเด่น |
| --- | --- |
| นามธรรม `ShardPolicy` | ตัวอย่าง `TimeShardPolicy`: ชื่อตาราง Table_yyyyMMdd ตามวันที่ |
| การกำหนดเส้นทางแบบโปร่งใส | โค้ดธุรกิจยังเรียก Find / Insert / Update และไม่สนใจชื่อตารางจริง |
| กลยุทธ์กำหนดเอง | กลยุทธ์แฮชคีย์หลัก / เวลา / ช่วงที่กำหนดเองได้ |

</details>

<details>
<summary><b>ทรานแซกชัน &amp; ความสอดคล้องของแคช</b> (3)</summary>

| สถานการณ์ | ลักษณะเด่น |
| --- | --- |
| การเขียนนอกทรานแซกชัน | การเขียนจะทำให้แคชที่เกี่ยวข้องหมดอายุทันทีและสร้างใหม่แบบอะซิงโครนัส พร้อมพยายามอัปเดตออบเจ็กต์ในหน่วยความจำโดยตรงเพื่อความสอดคล้องในการอ่าน/เขียน |
| Commit | ภายในทรานแซกชัน แคชทั้งตารางจะไม่ถูกล้าง; เฉพาะออบเจ็กต์ที่กระทบถูกเปลี่ยนในเครื่อง; หลัง commit จะถูกล้างหรือรีเฟรชอย่างสม่ำเสมอ |
| Rollback | เมื่อ rollback การเปลี่ยนแปลงที่ทำในทรานแซกชันจะถูกย้อนกลับ |

</details>

<details>
<summary><b>การปรับแต่งประสิทธิภาพ</b> (6)</summary>

| เทคนิค | ลักษณะเด่น |
| --- | --- |
| แคชหลายระดับ | ทำให้การสอบถามที่ร้อนไม่ต้องแตะฐานข้อมูล |
| การเขียนแบบกลุ่ม | รวมการดำเนินการหลายฟิลด์และหลายระเบียน (การปรับแต่งภายใน) |
| อัลกอริทึมการแบ่งหน้า | เลือกกลยุทธ์ที่เหมาะสมที่สุดต่อฐานข้อมูล/เวอร์ชัน |
| Lazy/อะซิงโครนัส | จำนวนแถว การตรวจสอบแบบจำลอง และการรีเฟรชแคชสามารถทำงานแบบอะซิงโครนัสได้ทั้งหมด |
| แคชรีเฟลกชัน / การเร่งด้วยเดลิเกต | อุ่นเครื่องตัวเข้าถึงพร็อพเพอร์ตีของเอนทิตีล่วงหน้า |
| การเชื่อมโยงในหน่วยความจำ | แคชตารางหลักก่อน แล้วทำ "pseudo join" ในหน่วยความจำ |

</details>

<details>
<summary><b>ขอบเขตข้อมูล &amp; หลายผู้เช่า</b> (5)</summary>

| ความสามารถ | ลักษณะเด่น |
| --- | --- |
| ขอบเขตข้อมูล | การควบคุมการเข้าถึงข้อมูลระดับแถว รองรับห้าขอบเขต: "ทั้งหมด / แผนกและแผนกย่อย / แผนก / เฉพาะตนเอง / กำหนดเอง" |
| การเชื่อมขอบเขต | `DataScopeContext` + `DataScopeFilter` ใช้ตัวกรองการสอบถาม ตั้งเจ้าของเริ่มต้นเมื่อ insert และตรวจสอบเมื่อ update/delete; นามแฝงเพื่อความเข้ากันได้ `DataScopeInterceptor` แมปไปยังไปป์ไลน์ตัวกรอง |
| การเลือกใช้ต่อเอนทิตี | เอนทิตีนำ `IUserScope` / `IDepartmentScope` / `IDataScope` ไปใช้; ผู้จัดการแผนกถูกรวมในขอบเขตที่มองเห็นอัตโนมัติ และข้อมูลของตนเองเข้าถึงได้เสมอ |
| หลายผู้เช่า | หลังจากเอนทิตีนำ `ITenantScope` ไปใช้ `TenantFilter` จะต่อตัวกรองผู้เช่าในการสอบถาม ตรวจสอบ/เติมรหัสผู้เช่าเมื่อเขียน และครอบคลุมการเขียนแบบกลุ่มและตามเงื่อนไข; การอ่านจากแคชข้ามตัวกรอง; นามแฝงเพื่อความเข้ากันได้ `TenantInterceptor` แมปไปยังไปป์ไลน์ตัวกรอง และ EntityBuilder นำ `ITenantScope` ไปใช้อัตโนมัติสำหรับคลาสธุรกิจที่มีคอลัมน์ `TenantId` |
| ตัวกรองการดำเนินการ &amp; ขอบเขตปลั๊กอิน | `IEntityFilter` + `EntityContext` (v12.4) ให้การดักก่อน/หลังสำหรับการดำเนินการเดี่ยว แบบกลุ่ม และการสอบถาม พร้อมลำดับ `Order` การข้ามด้วย `EntityFilterScope` และการกรองการเขียนตามเงื่อนไข; แกนหลักเก็บ CRUD แคช sharding และการประสานงานแบบกลุ่ม; `IEntityFilter` (เอนทิตี) `IDbCommandFilter` (คำสั่ง) และ `IDatabase` (ผู้ให้บริการ) เป็นสัญญาส่วนขยายที่ชัดเจน; ดูรายละเอียดใน `Doc/实体过滤器（IEntityFilter）.md`, `Doc/插件化架构.md`, `Doc/数据权限.md` และ `Doc/权限管理.md` |

</details>

<details>
<summary><b>การกำหนดค่าหลายฐานข้อมูล</b> (4)</summary>

| ความสามารถ | ลักษณะเด่น |
| --- | --- |
| SQLite เป็นค่าเริ่มต้น | SQLite เป็นค่าเริ่มต้นสำหรับการพัฒนา (ไม่ต้องกำหนดค่า) |
| การตั้งค่าการเชื่อมต่อ | เมื่อดีพลอย ให้กำหนด `XCode_{ConnName}` ในไฟล์กำหนดค่าหรือตัวแปรสภาพแวดล้อม |
| ตัวระบุผู้ให้บริการ | สตริงการเชื่อมต่อต้องมีตัวระบุผู้ให้บริการ (ตัวอย่าง: `provider=MySql;server=...;user=...;******;database=...;`) |
| หลายการเชื่อมต่อ | ชื่อการเชื่อมต่อฐานข้อมูลหลายชื่อ (ConnName) ใช้ร่วมกันได้ในโปรเซสเดียวกัน |

</details>

### ตัวอย่างการใช้งาน

#### เงื่อนไขแบบไดนามิกและการแบ่งหน้า

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### อัปเดตฟิลด์ที่ระบุ (ข้ามแคช; ไม่แนะนำให้ใช้เป็นกิจวัตร)

```csharp
UserInfo.Update(UserInfo._.UserName == "สมชาย ใจดี" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### การเรียงลำดับและการฉายคอลัมน์แบบกำหนดเอง

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### ดัชนีและเมธอดที่สร้างขึ้น

เพิ่มดัชนีในแบบจำลอง:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

หลังสร้างใหม่ `FindByUserName` รวมถึงเมธอดช่วยเงื่อนไขผสม / เทมเพลต Search จะปรากฏขึ้นอัตโนมัติ

กลยุทธ์แคชเอนทิตี: เมื่อ `Meta.Session.Count < 1000` ให้ค้นหาในคอลเลกชันในหน่วยความจำ; มิฉะนั้นให้ไปที่ฐานข้อมูลหรือแคชออบเจ็กต์เดี่ยว

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### ตัวอย่าง sharding

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // นโยบายชื่อฐานข้อมูลที่กำหนดเองได้
    TablePolicy = "{0}_{1:yyyyMMdd}", // เทมเพลตชื่อตาราง
    Step = TimeSpan.FromDays(1)
};
```

โค้ดอื่นทั้งหมด เช่น Insert / Query ไม่ต้องเปลี่ยนแปลง และถูกส่งไปยังตารางตามวันที่ที่เกี่ยวข้องโดยอัตโนมัติ

#### ตัวอย่างเดิม (คงไว้)

<details>
<summary><b>ตัวอย่าง CRUD และการสอบถามที่ซับซ้อนแบบเดิม</b></summary>

##### สร้าง อ่าน อัปเดต ลบ

```csharp
var user = new UserInfo();
user.UserName = "สมชาย ใจดี";
user.Password = "123456";
user.Age = 18;
user.Insert();
Console.WriteLine("เพิ่มระเบียนใหม่แล้ว, รหัสผู้ใช้: " + user.Id);

var u = UserInfo.FindById(1);
u.UserName = "สมชาย ใจดี";
u.Password = "123456";
u.Age = 19;
u.Update();

u = UserInfo.FindById(1);
Console.WriteLine($"ผู้ใช้ ID={u.Id} อัปเดตอายุเป็น: {u.Age}");
```

##### การสอบถามที่ซับซ้อน

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "สมชาย ใจดี" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### ผลการวัดประสิทธิภาพ

| ความสามารถ | ตัวชี้วัด (สภาพแวดล้อมทั่วไป) | หมายเหตุ |
| ---- | ---------------- | ---- |
| Insert บนเครื่องเดียว | สูงสุด ~890k TPS | การทดสอบผสม batch / cache + SQLite / RAM disk |
| Query บนเครื่องเดียว | สูงสุด ~1.8 พันล้าน QPS | สถานการณ์ตารางเล็ก + แคชเอนทิตี / แคชออบเจ็กต์เดี่ยว |
| ปริมาณข้อมูลต่อตาราง | หมื่นล้านแถวในโปรดักชัน | กลยุทธ์การแบ่งหน้า + sharding |

> ประสิทธิภาพจริงขึ้นอยู่กับชนิดฐานข้อมูล / ฮาร์ดแวร์ / กลยุทธ์ sharding / อัตราการชนแคช

### คำถามที่พบบ่อย

- ทำไม Count ครั้งแรกจึงเร็ว? `Meta.Count` ใช้ดัชนีระบบ; SQLite อาจใช้ค่าสูงสุดของ identity ก่อนแล้วค่อยปรับให้แม่นยำแบบอะซิงโครนัส
- แคชจะสอดคล้องภายในนานแค่ไหนหลังการอัปเดต? การเขียนในโปรเซสปัจจุบันสะท้อนทันที; ข้ามโปรเซสต้องรอแคชหมดอายุหรือใช้กลยุทธ์ล้างแคชเชิงรุก
- ปิดการไมเกรชันอัตโนมัติได้หรือไม่? ตั้ง `Migration=Off` (ทั่วโลกหรือต่อตาราง) หรือใช้ ReadOnly/On/Full ตามต้องการ
- การสอบถามหลายตารางที่ซับซ้อน? แนะนำให้ใช้การสอบถามตารางเดี่ยวหลายครั้ง + การเชื่อมโยงในหน่วยความจำ (เร็วกว่าเมื่อแคชถูกชนและโครงสร้างชัดเจนกว่า)

## เอกสาร

- [การนำทางเอกสาร XCode](Doc/XCode文档导航.md): ดัชนีเอกสารฉบับสมบูรณ์จัดกลุ่มตามโมดูล
- [คู่มือผู้ใช้ XCode](Doc/XCode使用手册.md): คำแนะนำการใช้งานแบบครบวงจร
- [การออกแบบสถาปัตยกรรม](Doc/架构设计.md) · [เมทริกซ์การรองรับฐานข้อมูล](Doc/数据库支持矩阵.md): การแบ่งชั้น คอมโพเนนต์ และการตัดสินใจออกแบบหลัก; เอนจิน ไดรเวอร์ ADO.NET และขอบเขตความสามารถ
- [การแปลหลายภาษา](Doc/多语言本地化.md): โมเดลข้อความ ตารางภาษา และการแทนที่ขณะรัน
- เอกสารออนไลน์: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): ประวัติเวอร์ชัน

## การมีส่วนร่วม

### การสร้างและทดสอบ

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- เพิ่มกรณีทดสอบใน `XUnitTest.XCode`; ข้อเสนอที่เกี่ยวกับประสิทธิภาพควรแนบผลวัดหรือคำอธิบาย
- ปฏิบัติตามแนวปฏิบัติของคลัง (strong naming, multi-TFM, XML comments, conditional compilation)
- การเปลี่ยนแปลง API สาธารณะต้องมีกลยุทธ์การย้าย (Obsolete → ลบ)

### การเผยแพร่

Push แท็กที่ขึ้นต้นด้วย `v` (เช่น `v2026.1018`) เพื่อเรียกใช้ `.github/workflows/publish.yml` เวิร์กโฟลว์จะแพ็ก XCode, XCodeTool และแพ็กเกจผู้ให้บริการ (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`, `XCode.SonnetDB`) แล้ว push ไปยัง NuGet.org และ GitHub Packages

### ข้อเสนอแนะ

- ยินดีต้อนรับ Issues / PRs: การปรับแต่งประสิทธิภาพ / ผู้ให้บริการฐานข้อมูลใหม่ / การปรับปรุงเอกสาร
- ก่อนส่ง ตรวจสอบให้ `dotnet build` และการทดสอบหน่วยที่เกี่ยวข้องผ่าน; ปฏิบัติตามแนวปฏิบัติของคลังสำหรับสไตล์โค้ดและข้อความ commit
- รายงานข้อบกพร่องและข้อเสนอแนะผ่าน [Issue](https://github.com/NewLifeX/NewLife.XCode/issues); ยินดีต้อนรับ Stars และ PRs

## แผนผังระบบนิเวศ

ระบบนิเวศ NewLife แบ่งชั้นตามการพึ่งพา แต่ละโปรเจ็กต์มีเวอร์ชันและรอบการออกรุ่นเป็นของตนเอง แผนผังด้านล่างเหมือนกันทุกคำในทุกคลังของ NewLife; แต่ละโปรเจ็กต์ลิงก์ไปยังคลังโค้ดและแพ็กเกจ NuGet ที่ตรงกัน

| โปรเจ็กต์ | หน้าที่ | ดาวน์โหลด |
| --- | --- | --- |
| **รากฐาน** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | ไลบรารีหลักของระบบนิเวศ NewLife: รวมการบันทึก (logging), การกำหนดค่า, แคช, เครือข่าย, การทำให้เป็นอนุกรม (serialization), การจัดตารางเวลา และ APM tracing ไว้ในที่เดียว เน้นประสิทธิภาพสูงและการจัดสรรหน่วยความจำต่ำ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | มิดเดิลแวร์ข้อมูล .NET ประสิทธิภาพสูง: ใช้แคชหลายระดับ การแบ่งตารางและฐานข้อมูลอัตโนมัติ และการสืบค้นแบบ strongly typed เพื่อรองรับตารางเดียวระดับหมื่นล้านแถว ทำงานร่วมกับฐานข้อมูลหลายสิบชนิด | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | ไลบรารีสื่อสารเครือข่าย .NET ประสิทธิภาพสูง รองรับ TCP/UDP และ SRMP วัดได้จริงบนเครื่องเดียว 1.77 ล้าน pps และการเชื่อมต่ออายุยาว 4 ล้านรายการ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | กรอบการสื่อสารระยะไกล .NET แบบรวมศูนย์: ใช้ SRMP, HTTP และ WebSocket รองรับ RPC, การพุชแบบสตรีม, การส่งคำสั่งไปยังอุปกรณ์ และการอัปเดตอัตโนมัติ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | กรอบบริการข้ามแพลตฟอร์มสำหรับแอปพลิเคชัน .NET ที่ทำงานแบบต่อเนื่อง: ติดตั้งโปรแกรมเป็นบริการของระบบ มีทั้งการเริ่ม/หยุด, การเฝ้าติดตาม, การรีสตาร์ต และการฟื้นตัวอัตโนมัติ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | ชุดเทมเพลต dotnet new สำหรับโปรเจ็กต์ NewLife: ครอบคลุมระบบหลังบ้านผู้ดูแล, WebApi, เลเยอร์ข้อมูล, งานพื้นหลัง, ดีมอนระบบ และบริการเครือข่าย | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **ที่เก็บข้อมูลและข้อความ** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | ไคลเอนต์ Redis .NET ประสิทธิภาพสูง: ความหน่วงระดับไมโครวินาที พร้อมพูลการเชื่อมต่อและคิวข้อความในตัว รองรับ Redis ของ Alibaba Cloud, Tencent Cloud และ Huawei Cloud | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | ไคลเอนต์ RocketMQ .NET แบบ managed ล้วน: รองรับการเชื่อมต่อทั้งโปรโตคอล Remoting และ gRPC ไม่มีดีเพนเดนซีจากบุคคลที่สาม รองรับ Apache RocketMQ และคิวข้อความบนคลาวด์หลายเจ้า | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | การใช้งานโปรโตคอล MQTT ที่ไม่มีดีเพนเดนซีจากบุคคลที่สาม: แพ็กเกจเดียวมีทั้งไคลเอนต์และ Broker ครอบคลุม 3.1 ถึง 5.0 พร้อมคลัสเตอร์ การบริดจ์ และเอนจินกฎในตัว | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | ฐานข้อมูลไฮบริด C# ล้วน: ทำงานได้ทั้งแบบฝังตัวและแบบเครือข่าย เอนจินเดียวผสานรีเลชัน, อนุกรมเวลา, คิวข้อความ และคีย์-แวลู เพียงคัดลอกโฟลเดอร์ก็สำรองข้อมูลและย้ายระบบได้ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | ไดรเวอร์ MySQL ADO.NET แบบ C# ล้วนและไม่มีดีเพนเดนซีจากบุคคลที่สาม: เพิ่มปริมาณงานด้วยการเขียนแบบกลุ่มผ่านไปป์ไลน์และการทำงานแบบอะซิงโครนัสทั้งสาย รองรับ XCode และ EF | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | ไดรเวอร์ TDengine ADO.NET แบบ C# ล้วน: เลือก REST, WebSocket หรือ RPC แบบเนทีฟอัตโนมัติตามที่อยู่ โดยสองแบบแรกไม่ต้องใช้ไลบรารีไดนามิกในเครื่อง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | ไดรเวอร์ ADO.NET แบบ C# ล้วนและไม่มีดีเพนเดนซีจากบุคคลที่สาม: แพ็กเกจเดียวใช้ได้กับทั้ง PrestoDB และ Trino ปรับให้เข้ากับ XCode ก่อน และรองรับ EF Core/EF6 แบบอ่านอย่างเดียว | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **เว็บและระบบกระจาย** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | โครงสร้างพื้นฐานสำหรับพัฒนาระบบหลังบ้าน .NET อย่างรวดเร็ว: เพียงกำหนดเอนทิตีก็ได้ระบบหลังบ้านผู้ดูแลที่มีสิทธิ์ผู้ใช้และ API มาตรฐาน พร้อม SSO, เซิร์ฟเวอร์ OAuth และความสามารถหลายผู้เช่าในตัว | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | สกินฟรอนต์เอนด์ Vue 3 + Element Plus ของ Cube: เมื่อแบ็กเอนด์กำหนดคอนโทรลเลอร์และเมทาดาทาของฟิลด์ ก็ได้หน้าจอ CRUD ที่ใช้งานได้ รองรับการเขียนทับบางส่วนและการประกอบแบบไมโครฟรอนต์เอนด์ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | สกินฟรอนต์เอนด์ React 19 + Ant Design 6 ของ Cube: สร้างรายการและฟอร์มตามเมทาดาทาฟิลด์จากแบ็กเอนด์ เพียงเพิ่มแพ็กเกจคู่กับ NewLife.Cube ก็ได้ระบบหลังบ้านผู้ดูแลที่สมบูรณ์ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | รวมการค้นหาบริการ, การกำหนดค่า, การเฝ้าติดตาม, การเผยแพร่ และเกตเวย์ของแอปพลิเคชันแบบกระจายไว้ในแพลตฟอร์มเดียว เพียงเพิ่มโค้ดสองบรรทัดในแอปและติดตั้งเอเจนต์หนึ่งตัวบนโหนดก็เชื่อมต่อได้ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | แพลตฟอร์มจัดงานแบบกระจายและการคำนวณข้อมูลแบบเรียลไทม์บน .NET ล้วน: แบ่งงานใหญ่เป็นชาร์ดที่ประมวลผลขนานกัน ลองใหม่เมื่อล้มเหลวอัตโนมัติ ฝั่งธุรกิจเพียงเขียน Handler เดียว | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI ส่วนติดต่อผู้ใช้และ Vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | ไลบรารีพื้นฐาน AI โอเพนซอร์สสำหรับ .NET: ใช้อินเทอร์เฟซ IChatClient แบบรวมศูนย์เชื่อมต่อผู้ให้บริการโมเดล 47 ราย พร้อมความสามารถเรียกใช้ฟังก์ชัน, MCP, มัลติโมดัล และหลายเอเจนต์ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | ระบบสนทนาเว็บมาตรฐานโอเพนซอร์สและเกตเวย์ AI ที่สร้างบน NewLife.AI: มีการสนทนาหลายโมเดล, การจัดการทักษะและการใช้งาน และติดตั้งแยกได้หรือฝังใน ASP.NET Core | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | ไลบรารีพื้นฐานภาพ .NET แบบ managed ล้วน: เข้ารหัส/ถอดรหัสหลายรูปแบบ, ประมวลผลพิกเซล และเรนเดอร์ 2D ได้โดยไม่ต้องใช้คอมโพเนนต์กราฟิกของระบบ รองรับ NativeAOT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | กรอบอินเทอร์เฟซข้ามแพลตฟอร์มสำหรับ HMI งานควบคุมอุตสาหกรรม, แผงเฝ้าติดตาม และสำนักงานที่ใช้เทคโนโลยีภายในประเทศ: ให้โครงสร้างอินเทอร์เฟซ, เลย์เอาต์, สไตล์ และการกำหนดเส้นทางอินพุตแบบ managed ล้วน ใช้การเชื่อมต่อเนทีฟก่อนและวาดเองเป็นทางสำรอง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | ไลบรารีเข้าใจภาพสำหรับ .NET: เปลี่ยนพิกเซลเป็นผลลัพธ์ข้อความ, บาร์โค้ด, วัตถุ และใบหน้าที่ค้นหาและใช้ตัดสินใจได้ โดยเปลี่ยนเอนจินการจดจำได้ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | ไลบรารีแมชชีนเลิร์นนิงสำหรับข้อมูลตารางและข้อมูลสตรีมบน .NET: เปลี่ยนตารางธุรกิจเป็นโมเดลที่นำไปใช้ได้ในสี่ขั้นตอน คือดึงข้อมูล, ฝึก, บันทึก และพยากรณ์ และใช้ผลการฝึกจากภายนอกซ้ำได้ผ่าน ONNX | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **อุตสาหกรรมและ IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | ไลบรารีมาตรฐาน IoT: กำหนดอินเทอร์เฟซไดรเวอร์, โมเดลอุปกรณ์ และสัญญาการขนส่งแบบรวมศูนย์ แยกแพลตฟอร์ม IoT ออกจากไดรเวอร์ฮาร์ดแวร์ และมีไดรเวอร์ทั่วไปอย่างพอร์ตอนุกรม, TCP และ HTTP | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | ไลบรารีโปรโตคอล Modbus สำหรับงานภาคสนามอุตสาหกรรม: มีทั้งฝั่งมาสเตอร์และสเลฟ ครอบคลุม 19 ฟังก์ชันโค้ดและการขนส่ง TCP/UDP/RTU/ASCII รองรับการรวมที่อยู่ที่ต่อเนื่องกันเพื่อเก็บข้อมูลแบบกลุ่ม | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | ไลบรารีโปรโตคอล Siemens S7: เข้าถึงซีรีส์ S7-200 ถึง S7-1500 แบบ managed ล้วน รองรับการอ่าน/เขียน DB และพื้นที่อินพุต/เอาต์พุต มี PLC simulator ในตัว และใช้เป็นไดรเวอร์มาตรฐาน IoT ได้ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | ไลบรารีโปรโตคอล PLC ของ Omron: รองรับทั้งรุ่นอีเทอร์เน็ตและพอร์ตอนุกรมด้วย FINS/TCP, FINS/UDP และ HostLink อ่าน/เขียนพื้นที่หน่วยความจำและเฝ้าติดตามอุปกรณ์ได้โดยไม่ต้องมีดีเพนเดนซีจากบุคคลที่สาม | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | ไลบรารีสื่อสาร PLC Mitsubishi: ครอบคลุมซีรีส์ FX, Q และ iQ-R ด้วย FxLinks ผ่านพอร์ตอนุกรมและเฟรมอีเทอร์เน็ต MC, SLMP เป็น managed ล้วนและไม่พึ่งพาไลบรารีที่ต้องซื้อลิขสิทธิ์เชิงพาณิชย์ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | ไดรเวอร์สื่อสาร PLC Schneider: แปลงที่อยู่เนทีฟอย่าง %MW, %M, %I, %QW บน Modbus TCP ซ่อนรายละเอียดโปรโตคอลด้วยการอ่าน/เขียนแบบแท็กและการแปลงชนิดข้อมูลอัตโนมัติ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | ไดรเวอร์โปรโตคอล OPC UA และ OPC DA: รวมเซิร์ฟเวอร์ OPC ทั้งสองแบบเป็นอินเทอร์เฟซอ่าน/เขียนจุดข้อมูล IoT เดียวกัน ส่งผลลัพธ์พร้อม quality code และ timestamp เพื่อการควบคุมกระบวนการและการเก็บข้อมูลในงานผลิต | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | สแตกโปรโตคอล BACnet/IP สำหรับระบบอัตโนมัติในอาคาร: พัฒนาแบบ managed ล้วน รองรับการค้นหาอุปกรณ์, อ่าน/เขียนพร็อพเพอร์ตี้, การสมัครรับการเปลี่ยนแปลง COV และการจัดการสัญญาณเตือน มีทั้งไคลเอนต์และเซิร์ฟเวอร์ และใช้เป็นไดรเวอร์แพลตฟอร์ม IoT ได้ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | สแตกครบทั้ง Network Server และ Application Server ของ LoRaWAN: พัฒนาด้วย C# ล้วน รองรับเกตเวย์ Semtech และครอบคลุมการเข้าร่วมเครือข่าย OTAA/ABP, การจัดส่งขาลง Class A/C และการบันทึกข้อมูลถาวร | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | แพลตฟอร์ม IoT และเกตเวย์เอจแบบเบา: เก็บข้อมูลอุปกรณ์ด้วยไดรเวอร์ NewLife.IoT แล้วรายงานผ่าน HTTP/MQTT พร้อมส่งคำสั่งควบคุมกลับไป ใช้เป็นโครงตั้งต้นสำหรับแพลตฟอร์มที่กำหนดเองได้ | — |
| **โทรมาติกส์ยานพาหนะ** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | ครบทั้งสายสำหรับระบุตำแหน่งและเฝ้าติดตามยานพาหนะตาม JT/T 808: ครอบคลุมโปรโตคอลสามรุ่น 2011/2013/2019 และข้อความ 70+ แบบ พร้อมเกตเวย์ TCP, ระบบจัดการบนเว็บ และบริการฝั่งรับข้อมูล | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | โปรโตคอลเชื่อมต่อแพลตฟอร์มตามมาตรฐาน JT/T 809: มีทั้งไคลเอนต์และเซิร์ฟเวอร์สำหรับแพลตฟอร์มกำกับดูแลการขนส่งระดับสูงและระดับล่าง รองรับการเข้ารหัสลิงก์ ครอบคลุมข้อความธุรกิจครบสามรุ่น 2011/2013/2019 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | โปรโตคอลวิดีโอในรถ JT/T 1078: แยกวิเคราะห์ RTP และเปลี่ยนคอนเทนเนอร์เป็น FLV/fMP4 ให้การเชื่อมต่อ TCP/UDP, การถ่ายทอดสดผ่าน HTTP/WebSocket และการเล่นไฟล์บันทึกย้อนหลัง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **คอมโพเนนต์เฉพาะทาง** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | ไลบรารีเอกสารสำนักงานโอเพนซอร์สสำหรับ .NET: อ่านและเขียน Excel, Word, PPT, PDF และรูปแบบอื่น ๆ ได้อย่างเป็นเอกภาพโดยไม่ต้องมีดีเพนเดนซีภายนอก และมีสแนปช็อตโครงสร้างกับการแพตช์ตามจุดอ้างอิงสำหรับการแก้ไขด้วย AI | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | ไลบรารีประมวลผลเสียงข้ามแพลตฟอร์มสำหรับ .NET: เน้น managed ล้วนในการเข้ารหัส/ถอดรหัส, DSP, การประมวลผลเสียงขั้นต้น และการอ่าน/เขียนคอนเทนเนอร์ โดยประกอบห่วงโซ่สัญญาณได้อย่างอิสระ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | ไลบรารีวิดีโอ .NET สำหรับการเฝ้าติดตาม IoT และสื่อสตรีมมิ่งแบบเรียลไทม์: จัดการการเข้ารหัส/ถอดรหัส, คอนเทนเนอร์ และการส่งสตรีมด้วย API ระดับเฟรม ครอบคลุมสถานการณ์วิดีโอเช่น ONVIF และ GB/T 28181 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | รวมบริการภูมิศาสตร์ Baidu, AMap, Tencent และ Tianditu ไว้ใต้อินเทอร์เฟซ IMap เดียว มีการแปลงพิกัดไป-กลับและการตัดวงจรสำหรับหลายคีย์ในตัว เปลี่ยนผู้ให้บริการโดยไม่ต้องแก้โค้ดธุรกิจ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | ไลบรารีระบุถิ่นที่อยู่ IPv4 สำหรับฝั่งเซิร์ฟเวอร์: โหมดออฟไลน์ค้นหาแบบไบนารีบนไฟล์ memory-mapped เพื่อเลี่ยงการโหลดทั้งตาราง โหมดออนไลน์เป็นทางเลือกและมีแคช และไฟล์ข้อมูลอัปเดตอัตโนมัติ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | ไลบรารีวันหยุดจีนแบบออฟไลน์สำหรับการลงเวลา, การจัดกะ และการคิดค่าบริการ: มีข้อมูลวันหยุดและวันชดเชยในตัว คำนวณปีในอนาคตได้ พร้อมปฏิทินจันทรคติและ 24 ฤดูกาลตามปฏิทินจีน | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **เครื่องมือและผลิตภัณฑ์** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | กล่องเครื่องมือออฟไลน์ข้ามแพลตฟอร์มสำหรับนักพัฒนาและฝ่ายปฏิบัติการ: รวมความสามารถทั่วไป เช่น การสร้างโค้ด, การดีบักเครือข่ายและอุปกรณ์อุตสาหกรรม, การเข้ารหัส/ถอดรหัส, regex และการประมวลผลข้อความ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | ไลบรารีควบคุมลำดับการรันการทดสอบ xUnit: รองรับการรันตามลำดับในซอร์สโค้ด หรือระบุลำดับความสำคัญด้วยแอตทริบิวต์ TestOrder เพื่อให้เทสที่มีการพึ่งพากันทำงานตามที่คาดไว้ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | โฮสต์เซิร์ฟเวอร์พร็อกซี: กระบวนการเดียวโฮสต์การส่งต่อพอร์ต NAT และพร็อกซี HTTP แบบไปข้างหน้าและย้อนกลับพร้อมกัน ติดตั้งเป็นบริการของระบบได้ รองรับการอัปเดตการกำหนดค่าแบบร้อนและ NativeAOT | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | แพลตฟอร์ม Git ที่โฮสต์เองพร้อมใช้งานทันที: รองรับคลังแบบสาธารณะและส่วนตัว พร้อมสิทธิ์สองระดับคือทีมและบุคคล มีการเรียกดูโค้ด, การตรวจสอบ Blame และการตรวจสอบการกระทำย้อนหลังในตัว | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | ตัวติดตั้งรันไทม์ .NET ที่เปิดจากโฮสต์รุ่นเก่าได้: เลือกเวอร์ชัน LTS/STS ตามระบบและติดตั้งแบบเงียบอัตโนมัติ ครอบคลุม Windows และ Linux รุ่นเก่า | — |

> ป้ายแสดงแพ็กเกจ NuGet หลักของแต่ละโปรเจ็กต์; OPC แสดงแพ็กเกจ UA และ DA เคียงกัน แพ็กเกจธีม แพ็กเกจส่วนขยาย และแพ็กเกจดาวเทียมอื่น ๆ ดูได้ที่หน้า NuGet ของแต่ละโปรเจ็กต์ คอมโพเนนต์อื่นที่ไม่ได้ระบุในตารางนี้ (ส่วนขยาย Office, ไดรเวอร์โปรโตคอลและสกินต่าง ๆ) ดูได้ที่[องค์กร NewLifeX](https://github.com/NewLifeX) และ [newlifex.com](https://newlifex.com)

## ทีมงาน

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

ทีม NewLife ก่อตั้งในปี 2002 และใช้เวลากว่าสองทศวรรษในระบบนิเวศเทคโนโลยี .NET, IoT และ AI ดูแลโปรเจ็กต์โอเพนซอร์สเกือบ 100 โปรเจ็กต์ (ในจำนวนนี้ 48 โปรเจ็กต์เป็นโครงการหลักที่อยู่ในแผนผังระบบนิเวศ) เรายึดคติว่า "การเรียนรู้ไม่มีอาวุโส ผู้เชี่ยวชาญคือผู้ที่ได้รับความนับถือ"

โปรเจ็กต์โอเพนซอร์สครอบคลุมอุตสาหกรรมต่าง ๆ เช่น พลังงาน, โลจิสติกส์และการขนส่งด่วน, การแพทย์และสุขภาพ, อิเล็กทรอนิกส์ยานยนต์, การควบคุมอุตสาหกรรม, การศึกษา, อีคอมเมิร์ซข้ามพรมแดน, การบริหารองค์กร, อินเทอร์เน็ต, บิ๊กดาต้า และเทคโนโลยีสารสนเทศภายในประเทศ โดยมอบโซลูชันแบบบูรณาการทั้งซอฟต์แวร์และฮาร์ดแวร์ให้กับอุตสาหกรรมเหล่านี้

คอมโพเนนต์โอเพนซอร์สถูกดาวน์โหลดสะสม <!--nuget-total:start-->6.97M<!--nuget-total:end--> ครั้งจาก NuGet (นับทั้งระบบนิเวศ ณ 2026-12)

เว็บไซต์: https://newlifex.com · องค์กรโอเพนซอร์ส: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>บัญชีทางการ WeChat: 智能大石头 (สแกนเพื่อติดตาม)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## สัญญาอนุญาต

MIT เปิดทั้งหมด อนุญาตให้ใช้เชิงพาณิชย์ / แก้ไข / แจกจ่ายต่อ (คุณสามารถแทนที่ "NewLife" ด้วยแบรนด์องค์กรของคุณสำหรับการปรับใช้ภายใน) ใบรับรอง strong-name `newlife.snk` ฝังมาในแพ็กเกจ

> หากโปรเจกต์นี้มีประโยชน์กับคุณ ยินดีต้อนรับให้กด Star แชร์ให้ทีมของคุณ หรือเสนอข้อปรับปรุงผ่าน Issue/PR
