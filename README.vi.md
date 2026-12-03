# NewLife.XCode - Middleware dữ liệu / Super ORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ Bản dịch này có thể đã lỗi thời, kể cả về cấu trúc; [README tiếng Anh](README.md) là bản chuẩn.

**NewLife.XCode** là middleware dữ liệu .NET hiệu năng cao, tập trung vào "CRUD + hiệu năng cực hạn + dữ liệu khổng lồ". Nó bao gồm cache nhiều tầng, tự động mô hình hóa/di trú, phân mảnh, truy vấn định kiểu mạnh và di trú chéo cơ sở dữ liệu. Hỗ trợ MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network virtual database / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner và nhiều hệ khác; các engine tương thích giao thức MySQL và PostgreSQL (TiDB / Doris / StarRocks / openGauss / Redshift và các hệ khác) dùng lại các provider tương ứng. Triển khai thực tế đạt hàng chục tỷ dòng mỗi bảng, và thông lượng truy vấn có thể đạt hàng tỷ QPS (với chiến lược cache).

Tài liệu: https://newlifex.com/xcode   Nhóm QQ cộng đồng: 1600800 / 1600838

**Mục lục**: [Bắt đầu nhanh](#bắt-đầu-nhanh) · [Vì sao chọn XCode](#vì-sao-chọn-xcode) · [Tính năng chính](#tính-năng-chính) · [Bản đồ hệ sinh thái](#bản-đồ-hệ-sinh-thái) · [Tài liệu](#tài-liệu) · [Đóng góp](#đóng-góp) · [Nhóm](#nhóm) · [Giấy phép](#giấy-phép)

## Cơ sở dữ liệu hỗ trợ

XCode truy cập mọi cơ sở dữ liệu thông qua một gói trình điều khiển ADO.NET riêng. Hãy cài gói phù hợp với cơ sở dữ liệu của bạn; khi thiếu trình điều khiển, thông báo lỗi cũng nêu tên gói cần thêm. Tích hợp sẵn **33 provider giao thức truyền thông** — quan hệ, nhúng, chuỗi thời gian, dạng cột, tài liệu, liên hợp và kho dữ liệu đám mây — bao phủ tổng cộng **55 cơ sở dữ liệu**: 33 provider chuyên dụng cộng **22 cơ sở dữ liệu tương thích giao thức** dùng lại provider MySQL, PostgreSQL hoặc Prometheus.

| Cơ sở dữ liệu | Provider | Gói trình điều khiển NuGet | Loại |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | Quan hệ |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | Quan hệ |
| PostgreSQL | `PostgreSQL` | `Npgsql` | Quan hệ |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | Quan hệ |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | Nhúng |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | Quan hệ |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | Quan hệ |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | Quan hệ |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | Quan hệ |
| Kingbase | `KingBase` | `Kdbndp` | Quan hệ |
| HighGo | `HighGo` | `Nhgdb` | Quan hệ |
| VastBase | `VastBase` | `Npgsql` | Quan hệ |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | Quan hệ |
| Hana | `Hana` | `Sap.Data.Hana` | Trong bộ nhớ |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | Đa mô hình |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | Dạng cột |
| Vertica | `Vertica` | `Vertica.Data` | Dạng cột |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | Dạng cột |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | OLAP nhúng |
| Snowflake | `Snowflake` | `Snowflake.Data` | Kho dữ liệu đám mây |
| Teradata | `Teradata` | `Teradata.Client.Provider` | Kho dữ liệu đám mây |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | Đám mây |
| TDengine | `TDengine` | NewLife.TDengine | Chuỗi thời gian |
| InfluxDB | `InfluxDB` | Tích hợp sẵn | Chuỗi thời gian |
| OpenTSDB | `OpenTSDB` | Tích hợp sẵn | Chuỗi thời gian |
| IoTDB | `IoTDB` | Tích hợp sẵn | Chuỗi thời gian |
| Prometheus | `Prometheus` | Tích hợp sẵn | Chuỗi thời gian |
| MongoDB | `MongoDB` | `MongoDB.Driver` | Tài liệu |
| Presto | `Presto` | `NewLife.Presto` | Liên hợp |
| Trino | `Trino` | `NewLife.Presto` | Liên hợp |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | Nhúng / mạng |
| SonnetDB | `SonnetDB` | `SonnetDB` | Nhúng / từ xa |
| Network | `Network` | Tích hợp sẵn | Ảo |

Các cơ sở dữ liệu tương thích giao thức không cần provider mới; tên provider trong chuỗi kết nối sẽ chọn bí danh tích hợp sẵn:

| Cơ sở dữ liệu | Provider dùng lại | Bí danh provider trong chuỗi kết nối |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (chế độ MySQL) | `MySql` | `oceanbase` |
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

Cùng danh mục này có sẵn lúc chạy qua `DatabaseProducts.All`; `DatabaseProducts.ProtocolCount` và `DatabaseProducts.Count` trả về hai tổng số. Các provider Access và SqlCe được giữ lại nhưng đã tắt.

## Bắt đầu nhanh

### Cài đặt

Tham chiếu NuGet (dự án bất kỳ):

```
dotnet add package NewLife.XCode
```

Hoặc dùng khung mẫu:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> Chứng chỉ strong-name được tích hợp sẵn (newlife.snk); bạn có thể biên dịch lại cho khung doanh nghiệp riêng.

### Định nghĩa mô hình (db.xml)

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

### Sinh lớp thực thể

- Tải xcodetool.exe vào thư mục và nhấp đúp, hoặc chạy: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- Sinh ra: 用户信息.cs (lớp dữ liệu, bị ghi đè) + 用户信息.Biz.cs (lớp nghiệp vụ, không bị ghi đè).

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

> Khi dùng cache: ít hơn 1000 thực thể → cache toàn bảng; nếu không, dùng truy vấn thường / cache đối tượng đơn.

## Vì sao chọn XCode

- **Tự phát triển và nguyên bản**: phát triển hoàn toàn tại Trung Quốc, không dùng thành phần bên thứ ba, tự chủ và được bảo trì lâu dài.
- **Đơn giản**: 90% tình huống nghiệp vụ chỉ cần thao tác thực thể trên một bảng, không phải viết SQL tay.
- **Tương thích Dapper**: thực thi truy vấn SQL tùy ý và ánh xạ vào mọi mô hình thực thể; hoàn toàn tương thích cách dùng Dapper, bổ sung cache, tách đọc/ghi và tracing.
- **Hiệu năng cực hạn**: cache nhiều tầng trên đường dẫn lõi + tối ưu theo lô + join trong bộ nhớ; tốc độ truy vấn có thể cao hơn hẳn SQL thô.
- **Dữ liệu khổng lồ**: chiến lược phân trang và phân mảnh gốc; dự án thực tế đạt hàng chục tỷ dòng mỗi bảng; thuật toán phân trang thích ứng nhiều cơ sở dữ liệu.
- **Ổn định và trưởng thành**: hơn 20 năm tiến hóa và được kiểm chứng rộng rãi trong sản xuất; duy trì tương thích với các phiên bản .NET Framework cũ (từ net45).
- **Tự động di trú**: mô hình/thực thể là lược đồ; trường mới được đồng bộ tự động khi triển khai, không cần script SQL bổ sung.
- **Tiến hóa phân tán**: chiến lược phân mảnh gốc theo bảng / thời gian / khóa chính cho việc tách và mở rộng mượt mà.
- **Có thể cắm**: trừu tượng DAL + provider tách rời; hỗ trợ bộ điều hợp cơ sở dữ liệu tùy chỉnh.

## Tính năng chính

<details>
<summary><b>Mô hình hóa &amp; sinh mã</b> (5)</summary>

| Tính năng | Đặc điểm chính |
| --- | --- |
| Mô hình XML (Tables/Columns/Indexes) | Mô hình là nguồn sự thật duy nhất; thuộc tính bao phủ chỉ mục, ràng buộc duy nhất, giá trị mặc định, mô tả và thuộc tính mở rộng. |
| Trình sinh mã | `xcodetool` (công cụ toàn cục / exe) hoặc mẫu T4 của VS biến mô hình XML thành lớp thực thể. |
| Lớp dữ liệu (`.cs`) | Bị ghi đè ở mỗi lần sinh; chứa trường và truy vấn cơ bản. |
| Lớp nghiệp vụ (`.Biz.cs`) | Không bị ghi đè sau lần sinh đầu tiên; đặt logic tùy chỉnh tại đây. |
| Phương thức tự sinh | Chỉ mục và cột tự động sinh phương thức trợ giúp `FindByXxx` / `Search` và mẫu. |

</details>
<details>
<summary><b>Runtime thực thể &amp; DAL</b> (7)</summary>

| Thành phần | Trách nhiệm |
| --- | --- |
| `IEntity` / `Entity` | Mô hình miền phong phú, đóng gói trường, kiểm tra hợp lệ và vòng đời. |
| `IEntityOperate` | Điểm vào thao tác tĩnh (Find / FindAll / Query, v.v.). |
| `EntityFactory` | Nhà máy cache siêu dữ liệu thực thể. |
| `EntitySession` (`Meta.Session`) | Ngữ cảnh của một thực thể trên kết nối/bảng cụ thể, kèm cache/thống kê cấp phiên. |
| `Meta` | Ngữ cảnh tĩnh của thực thể (lược đồ bảng, trường, cache, chính sách phân mảnh, v.v.). |
| `DAL` / `IDatabase` / `IDbSession` | Truy cập cơ sở dữ liệu thống nhất và thao tác siêu dữ liệu. |
| `CheckTables()` | Kiểm tra và đồng bộ lược đồ khi khởi động/truy cập lần đầu, bất đồng bộ hoặc đồng bộ tùy nhu cầu. |

</details>

<details>
<summary><b>DSL truy vấn</b> (8)</summary>

| Khả năng | Đặc điểm chính |
| --- | --- |
| `IQueryable<T>` LINQ (v12.0) | `Entity<T>.Query` trả về `IQueryable<T>`, hỗ trợ các thao tác LINQ chuẩn như `Where/OrderBy/Skip/Take/Count/First/ToList`. |
| Truy vấn fluent `DAL.Select<T>()` (v12.1) | `DAL.Select<T>()` trả về `IQueryable<T>` gắn với kết nối hiện tại, hỗ trợ chuỗi fluent đầy đủ `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| Thuộc tính điều hướng (v12.1) | Fluent API `HasOne`/`HasMany` cấu hình quan hệ điều hướng; `Include` dựng đường dẫn và tải theo lô; `SelectBuilder` hỗ trợ JOIN xuyên quan hệ điều hướng. |
| Điều kiện nội tuyến `WhereIf` | `Query.WhereIf(condition, predicate)` và `FindAllWhereIf` cho phép lọc động. |
| `WhereExpression` | Ghép biểu thức nối chuỗi `&` / `\|` / `Contains` / `Between` / `Like`. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | Điểm vào truy vấn, phân trang tích hợp trong `PageFindAll`. |
| `Pager` / `PageParameter` | Mang phân trang, sắp xếp, thống kê `TotalCount` và mở rộng phạm vi dữ liệu. |
| Hàm cửa sổ (v12.0) | `SelectBuilder.Window` + `WindowFunction` hỗ trợ ROW_NUMBER/RANK/DENSE_RANK và hàm cửa sổ tổng hợp. |

</details>

<details>
<summary><b>Hệ thống cache nhiều tầng</b> (6)</summary>

Thiết kế cho tải đọc nhiều, ghi ít:

| Cache | Đặc điểm chính |
| --- | --- |
| `Meta.Count` | Cache đếm dòng nhanh (dùng chỉ mục hệ thống khi >1000; SQLite dùng Max(identity) cộng bù chính xác bất đồng bộ). |
| `EntityCache` (`Meta.Cache.Entities`) | Cache toàn bảng (khuyến nghị cho bảng nhỏ <1000 dòng; cấm dùng trên 10000 dòng). |
| `SingleCache` (`Meta.SingleCache[key]`) | Cache đối tượng đơn mức Dictionary theo khóa chính/khóa phụ; phù hợp tra cứu điểm thường xuyên như người dùng. |
| Chính sách hết hạn | Mặc định 60 giây. Lần đọc hết hạn trả ngay dữ liệu cũ + làm mới bất đồng bộ. Ghi sẽ vô hiệu hóa/cập nhật cache ngay. |
| Nhận biết giao dịch | Trong giao dịch, các thay đổi được tích lũy; sau commit/rollback, cache được xóa hoặc hoàn tác thống nhất. |
| Cache cấp hai (v12.0) | `CacheInvalidator.Provider` tiêm Redis và điều phối vô hiệu hóa cache thực thể xuyên tiến trình qua cơ chế phiên bản. |

</details>
<details>
<summary><b>Kỹ nghệ đảo ngược &amp; di trú</b> (3)</summary>

| Khả năng | Đặc điểm chính |
| --- | --- |
| Kỹ nghệ đảo ngược lược đồ | Tạo/sửa lược đồ bảng và chỉ mục ngược từ thực thể, tự động giữ chúng nhất quán. |
| Chính sách di trú theo thực thể | Cấu hình `Migration` cấp bảng (thuộc tính `Table` trong mô hình / `[BindTable]` / ghi đè khởi động `TableItem`) điều khiển chiến lược kỹ nghệ đảo ngược cho từng thực thể (Off / ReadOnly / On / Full). |
| Trích xuất mô hình & di trú chéo cơ sở dữ liệu | Hỗ trợ trích xuất mô hình từ mọi cơ sở dữ liệu + di trú dữ liệu chéo cơ sở dữ liệu (với công cụ đồng hành DataMigration). |

</details>

<details>
<summary><b>Phân mảnh (ShardPolicy)</b> (3)</summary>

| Khả năng | Đặc điểm chính |
| --- | --- |
| Trừu tượng `ShardPolicy` | Ví dụ `TimeShardPolicy`: tên bảng Table_yyyyMMdd theo ngày. |
| Định tuyến trong suốt | Mã nghiệp vụ vẫn gọi Find / Insert / Update và không quan tâm tên bảng thực tế. |
| Chiến lược tùy chỉnh | Có thể tùy chỉnh chiến lược băm khóa chính / thời gian / phạm vi. |

</details>

<details>
<summary><b>Giao dịch &amp; nhất quán cache</b> (3)</summary>

| Tình huống | Đặc điểm chính |
| --- | --- |
| Ghi không giao dịch | Ghi ngay lập tức làm hết hạn cache liên quan và dựng lại bất đồng bộ, đồng thời cố cập nhật trực tiếp đối tượng trong bộ nhớ để đảm bảo nhất quán đọc/ghi. |
| Commit | Trong giao dịch, cache toàn bảng không bị xóa; chỉ các đối tượng trúng được sửa cục bộ; sau commit chúng được xóa hoặc làm mới thống nhất. |
| Rollback | Khi rollback, các thay đổi trong giao dịch được hoàn tác. |

</details>
<details>
<summary><b>Tối ưu hiệu năng</b> (6)</summary>

| Kỹ thuật | Đặc điểm chính |
| --- | --- |
| Cache nhiều tầng | Giữ các truy vấn nóng tránh xa cơ sở dữ liệu. |
| Ghi theo lô | Gộp thao tác nhiều trường và nhiều bản ghi (tối ưu nội bộ). |
| Thuật toán phân trang | Chọn chiến lược tối ưu theo từng cơ sở dữ liệu/phiên bản. |
| Lazy/bất đồng bộ | Đếm dòng, kiểm tra mô hình và làm mới cache đều có thể chạy bất đồng bộ. |
| Cache reflection / tăng tốc delegate | Làm nóng trước bộ truy cập thuộc tính thực thể. |
| Liên kết trong bộ nhớ | Cache bảng chính trước, rồi thực hiện "pseudo join" trong bộ nhớ. |

</details>

<details>
<summary><b>Phạm vi dữ liệu &amp; đa thuê bao</b> (7)</summary>

| Khả năng | Đặc điểm chính |
| --- | --- |
| Phạm vi dữ liệu | Kiểm soát truy cập dữ liệu mức dòng với năm phạm vi: "Tất cả / Phòng ban và phòng ban con / Phòng ban / Chỉ bản thân / Tùy chỉnh". |
| Gắn kết phạm vi | `DataScopeContext` + `DataScopeFilter` áp bộ lọc truy vấn, gán quyền sở hữu mặc định khi chèn và kiểm tra khi cập nhật/xóa; bí danh tương thích `DataScopeInterceptor` ánh xạ vào pipeline bộ lọc. |
| Thực thể tự chọn tham gia | Thực thể triển khai `IUserScope` / `IDepartmentScope` / `IDataScope`; quản lý phòng ban tự động nằm trong phạm vi hiển thị, và dữ liệu của chính mình luôn truy cập được. |
| Đa thuê bao | Sau khi thực thể triển khai `ITenantScope`, `TenantFilter` nối bộ lọc thuê bao vào truy vấn, kiểm tra/điền định danh thuê bao khi ghi, và bao phủ ghi theo lô lẫn ghi theo điều kiện; đọc cache bỏ qua bộ lọc; bí danh tương thích `TenantInterceptor` ánh xạ vào pipeline bộ lọc, và EntityBuilder tự động triển khai `ITenantScope` cho lớp nghiệp vụ có cột `TenantId`. |
| Bộ lọc thao tác | `IEntityFilter` + `EntityContext` (v12.4) cung cấp chặn trước/sau cho thao tác đơn, theo lô và truy vấn, với độ ưu tiên `Order`, bỏ qua bằng `EntityFilterScope` và lọc ghi có điều kiện. |
| Ranh giới plugin | Lõi giữ CRUD, cache, phân mảnh và điều phối theo lô; `IEntityFilter` (thực thể), `IDbCommandFilter` (lệnh) và `IDatabase` (provider) là các khế ước mở rộng rõ ràng. |
| Chi tiết | Xem `Doc/实体过滤器（IEntityFilter）.md`, `Doc/插件化架构.md`, `Doc/数据权限.md` và `Doc/权限管理.md` để biết chi tiết. |

</details>

<details>
<summary><b>Cấu hình đa cơ sở dữ liệu</b> (4)</summary>

| Khả năng | Đặc điểm chính |
| --- | --- |
| SQLite mặc định | SQLite là mặc định cho phát triển (không cần cấu hình). |
| Thiết lập kết nối | Khi triển khai, cấu hình `XCode_{ConnName}` trong tệp cấu hình hoặc biến môi trường. |
| Định danh provider | Chuỗi kết nối phải chứa định danh provider (ví dụ: `provider=MySql;server=...;user=...;******;database=...;`). |
| Nhiều kết nối | Có thể dùng cùng lúc nhiều tên kết nối (ConnName) trong cùng một tiến trình. |

</details>

### Ví dụ sử dụng

#### Điều kiện động và phân trang

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### Cập nhật các trường chỉ định (bỏ qua cache; không khuyến nghị dùng thường xuyên)

```csharp
UserInfo.Update(UserInfo._.UserName == "Li Si" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### Sắp xếp tùy chỉnh và chiếu cột

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### Chỉ mục và phương thức sinh tự động

Thêm chỉ mục vào mô hình:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

Sau khi sinh lại, `FindByUserName`, các phương thức trợ giúp điều kiện kết hợp / mẫu Search sẽ xuất hiện tự động.

Chiến lược cache thực thể: khi `Meta.Session.Count < 1000`, dùng tra cứu trên tập hợp trong bộ nhớ; nếu không, truy cập cơ sở dữ liệu hoặc cache đối tượng đơn.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### Ví dụ phân mảnh

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // customizable database name policy
    TablePolicy = "{0}_{1:yyyyMMdd}", // table name template
    Step = TimeSpan.FromDays(1)
};
```

Mọi mã khác như Insert / Query giữ nguyên và được định tuyến tự động tới bảng theo ngày tương ứng.

#### Ví dụ gốc (giữ lại)

<details>
<summary><b>Ví dụ CRUD và truy vấn phức tạp gốc</b></summary>

##### Tạo, đọc, cập nhật, xóa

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

##### Truy vấn phức tạp

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Zhang San" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### Điểm chuẩn

| Khả năng | Chỉ số (môi trường điển hình) | Ghi chú |
| ---- | ---------------- | ---- |
| Insert trên một máy | tới ~890k TPS | kiểm thử kết hợp batch / cache + SQLite / đĩa RAM |
| Truy vấn trên một máy | tới ~1,8 tỷ QPS | kịch bản bảng nhỏ + cache thực thể / cache đối tượng đơn |
| Khối lượng dữ liệu mỗi bảng | hàng chục tỷ trong môi trường thực tế | chiến lược phân trang + phân mảnh |

> Hiệu năng thực tế phụ thuộc vào loại cơ sở dữ liệu / phần cứng / chiến lược phân mảnh / tỷ lệ trúng cache.

### Câu hỏi thường gặp

- Vì sao lần Count đầu tiên nhanh? `Meta.Count` dùng chỉ mục hệ thống; SQLite có thể lấy giá trị lớn nhất của identity trước rồi tinh chỉnh bất đồng bộ.
- Sau khi cập nhật, cache nhất quán trong bao lâu? Ghi trong tiến trình hiện tại được phản ánh ngay; xuyên tiến trình cần chờ cache hết hạn hoặc dùng chiến lược vô hiệu hóa chủ động.
- Có thể tắt tự động di trú không? Đặt `Migration=Off` (toàn cục hoặc theo bảng), hoặc dùng ReadOnly/On/Full tùy nhu cầu.
- Truy vấn phức tạp nhiều bảng? Khuyến nghị nhiều truy vấn một bảng + liên kết trong bộ nhớ (nhanh hơn khi trúng cache và cấu trúc rõ ràng hơn).

## Bản đồ hệ sinh thái

NewLife là một hệ sinh thái phân tầng gồm các dự án mã nguồn mở được đánh phiên bản độc lập. Bản đồ dưới đây được dùng nguyên văn ở mọi kho NewLife; mỗi dự án liên kết tới kho của nó và gói NuGet chính.

| Dự án | Chức năng | Lượt tải |
| --- | --- | --- |
| **Nền tảng** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Ghi log, cấu hình, cache, mạng, tuần tự hóa, lập lịch và tracing APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware dữ liệu: bảng đơn ở quy mô hàng chục tỷ dòng, tự động phân mảnh, tách đọc-ghi, hơn 10 cơ sở dữ liệu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Thư viện mạng hiệu năng cao: 1,77 triệu pps / 14,5 Gbps trên một máy (TCP 1KB, 2026-10), 4 triệu kết nối TCP dài hạn. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Giao tiếp giao thức và khung RPC cho ứng dụng client/server và thiết bị IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Cài đặt ứng dụng .NET như daemon của hệ điều hành: dịch vụ Windows và systemd trên Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Mẫu dự án `dotnet new` cho console, web, API, dịch vụ, dữ liệu và IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Dữ liệu & nhắn tin** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Client Redis với độ trễ micro giây, hàng triệu thao tác/giây và hàng đợi thông điệp tích hợp. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Client RocketMQ thuần managed cho Apache RocketMQ và Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Client và máy chủ MQTT, bao gồm kết nối Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Cơ sở dữ liệu lai viết bằng C#: nhúng hoặc qua mạng, quan hệ, chuỗi thời gian, hàng đợi thông điệp và KV trong một. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Trình điều khiển MySql và lớp trợ giúp xây trên ngăn xếp dữ liệu NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Trình điều khiển TDengine ADO.NET thuần managed với truyền tải REST, WebSocket và RPC gốc, không phụ thuộc native. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Trình điều khiển Presto/Trino ADO.NET thuần C# không phụ thuộc bên thứ ba, tích hợp ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & phân tán** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Khung nền tảng quản trị nhanh: phân quyền, SSO, máy chủ OAuth và khung CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Mẫu front-end tách rời cho Cube: backend WebAPI kèm Swagger cùng client React, Vue và Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Nền tảng dịch vụ phân tán: quản lý nút, APM, trung tâm cấu hình, đăng ký và trung tâm phát hành. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Nền tảng lập lịch tác vụ phân tán và dữ liệu thời gian thực với phân mảnh, thử lại và backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI & thị giác** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Client thống nhất cho 46 nhà cung cấp LLM cùng ChatAI, ứng dụng chat web sẵn sàng chạy. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Nền tảng xử lý ảnh thuần managed: mô hình pixel, khế ước codec, vẽ và siêu dữ liệu không phụ thuộc native. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Thuật toán thị giác: OCR, mã vạch, phát hiện đối tượng và nhận diện khuôn mặt trên nền NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Học máy dạng bảng cho .NET: biến bảng cơ sở dữ liệu và trang tính Excel thành mô hình dự đoán và phân loại có thể triển khai. | — |
| **Công nghiệp & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Thư viện chuẩn IoT định nghĩa khế ước giao thức và trừu tượng thiết bị. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Triển khai Modbus TCP/RTU/ASCII trên nền NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Giao thức PLC Siemens trên nền NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Giao thức PLC Omron trên nền NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Giao thức PLC Mitsubishi Melsec trên nền NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Trình điều khiển giao tiếp PLC Schneider xây trên Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Client OPC cho truy cập dữ liệu công nghiệp. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Ngăn xếp giao thức tự động hóa tòa nhà BACnet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Giao thức diện rộng công suất thấp LoRaWAN cho kết nối IoT tầm xa. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Nền tảng IoT mã nguồn mở nhẹ với quản lý gateway và thiết bị. | — |
| **Telematics xe cộ** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Giao thức định vị xe JT/T 808: hơn 70 thân thông điệp, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Giao thức nền tảng-nền tảng JT/T 809 cho cơ quan quản lý giao thông. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Video trên xe JT/T 1078: phân tích RTP, remux FLV/fMP4 và phát trực tiếp. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Thành phần miền** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Một gói cho Excel, Word, PPT, PDF và hơn 15 định dạng tài liệu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Âm thanh đa nền tảng: codec, I/O thiết bị, DSP, container và streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Codec video, định dạng container, xử lý khung hình và streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Giao diện thống nhất trên Baidu, AMap, Tencent và Tianditu với mã hóa địa lý và chuyển đổi tọa độ. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Định vị địa lý IPv4 với cơ sở dữ liệu ánh xạ bộ nhớ ngoại tuyến và API trực tuyến dự phòng. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Thư viện nhận diện ngày lễ và ngày làm bù của Trung Quốc với dữ liệu theo năm tích hợp và hỗ trợ lễ âm lịch, hoàn toàn ngoại tuyến. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Công cụ & sản phẩm** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Hộp công cụ nhà phát triển: mạng, cổng nối tiếp, mã hóa, regex, Modbus và MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Tiện ích mở rộng kiểm thử đơn vị: lớp cơ sở test, test hướng dữ liệu và trợ giúp tiêm phụ thuộc. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Hệ thống quản lý mã nguồn Git tự lưu trữ. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Tự động cài đặt .NET runtime phù hợp khi được khởi chạy từ host cũ hơn. | — |

> Huy hiệu hiển thị gói chính của mỗi dự án; các gói theme, tiện ích mở rộng và vệ tinh được liệt kê trên trang NuGet tương ứng. Hơn 30 gói không có trong danh sách này (FTP, tiện ích Office, trình điều khiển giao thức, v.v.) có tại [tổ chức NewLifeX](https://github.com/NewLifeX) và trên [newlifex.com](https://newlifex.com).

## Tài liệu

- [Điều hướng tài liệu XCode](Doc/XCode文档导航.md): chỉ mục tài liệu đầy đủ, nhóm theo mô-đun
- [Sổ tay sử dụng XCode](Doc/XCode使用手册.md): hướng dẫn sử dụng đầu-cuối
- [Thiết kế kiến trúc](Doc/架构设计.md): phân tầng, thành phần và các quyết định thiết kế chính
- [Ma trận hỗ trợ cơ sở dữ liệu](Doc/数据库支持矩阵.md): các engine được hỗ trợ, trình điều khiển ADO.NET, ranh giới năng lực
- [Bản địa hóa đa ngôn ngữ](Doc/多语言本地化.md): mô hình thông điệp, bảng ngôn ngữ và ghi đè lúc chạy
- Tài liệu trực tuyến: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): lịch sử phiên bản

## Đóng góp

### Biên dịch và kiểm thử

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- Thêm các ca kiểm thử dưới `XUnitTest.XCode`; đề xuất liên quan hiệu năng nên kèm điểm chuẩn hoặc giải thích.
- Tuân theo quy ước của kho (strong naming, đa TFM, chú thích XML, biên dịch có điều kiện).
- Thay đổi API công khai cần chiến lược di trú (Obsolete → loại bỏ).

### Phát hành

Đẩy một tag có tiền tố `v` (ví dụ `v2026.1018`) để kích hoạt `.github/workflows/publish.yml`. Quy trình sẽ đóng gói XCode, XCodeTool và các gói provider (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`, `XCode.SonnetDB`) và đẩy lên NuGet.org và GitHub Packages.

### Phản hồi

- Hoan nghênh Issue / PR: tối ưu hiệu năng / provider cơ sở dữ liệu mới / cải thiện tài liệu.
- Trước khi gửi, hãy chắc rằng `dotnet build` và các bài kiểm thử đơn vị liên quan đều qua; tuân theo quy ước của kho về phong cách mã và thông điệp commit.
- Báo lỗi và góp ý qua [Issue](https://github.com/NewLifeX/NewLife.XCode/issues); hoan nghênh Star và PR.

## Nhóm

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Thành lập năm 2002, nhóm NewLife đã dành hơn hai thập kỷ cho hệ sinh thái .NET và IoT, duy trì gần 100 dự án mã nguồn mở (44 dự án là nòng cốt của bản đồ này) và cung cấp giải pháp phần cứng, phần mềm tích hợp cho các ngành điện lực, logistics, y tế, điều khiển công nghiệp và internet. Chúng tôi theo đuổi phương châm “học vấn không phân thứ bậc — tinh thông ắt được tôn trọng”.

Các thành phần mã nguồn mở đã được tải <!--nuget-total:start-->6.48M<!--nuget-total:end--> lần từ NuGet (toàn hệ sinh thái, tính đến 2026-10).

Website: https://newlifex.com · Tổ chức mã nguồn mở: https://github.com/NewLifeX

<details>
<summary>Tài khoản WeChat chính thức: 智能大石头 (quét mã để theo dõi)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Giấy phép

MIT, hoàn toàn mở. Cho phép sử dụng thương mại / sửa đổi / phân phối lại (bạn có thể thay "NewLife" bằng thương hiệu doanh nghiệp cho triển khai nội bộ). Chứng chỉ strong-name `newlife.snk` được tích hợp sẵn.

> Nếu dự án này hữu ích với bạn, hãy Star, chia sẻ với đồng nghiệp hoặc gửi góp ý cải tiến qua Issue/PR.
