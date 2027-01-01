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

## Bản đồ hệ sinh thái

Hệ sinh thái NewLife được phân lớp theo phụ thuộc, mỗi dự án có phiên bản riêng và phát hành độc lập. Bản đồ dưới đây được dùng nguyên văn trong mọi kho NewLife; mỗi dự án liên kết tới kho mã nguồn và gói NuGet tương ứng.

| Dự án | Chức năng | Lượt tải |
| --- | --- | --- |
| **Nền tảng cơ sở** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Thư viện lõi nền tảng của hệ sinh thái NewLife: cung cấp thống nhất các tính năng ghi log, cấu hình, cache, mạng, tuần tự hóa, lập lịch định kỳ và theo vết APM, cân bằng giữa hiệu năng cao và cấp phát thấp. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware dữ liệu .NET hiệu năng cao: dùng cache nhiều tầng, tự động chia bảng và chia cơ sở dữ liệu, truy vấn kiểu mạnh để hỗ trợ bảng đơn quy mô hàng chục tỷ dòng, tương thích hàng chục loại cơ sở dữ liệu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Thư viện truyền thông mạng .NET hiệu năng cao, hỗ trợ giao thức TCP/UDP và SRMP, đo thực tế trên một máy đạt 1,77 triệu pps và 4 triệu kết nối dài hạn. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Khung truyền thông từ xa thống nhất cho .NET: dùng SRMP, HTTP và WebSocket để truyền tải RPC, đẩy dữ liệu dạng luồng, gửi lệnh xuống thiết bị và tự động cập nhật. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Khung dịch vụ đa nền tảng cho ứng dụng .NET chạy lâu dài: cài chương trình thành dịch vụ hệ thống, cung cấp thống nhất khởi động/dừng, giám sát, khởi động lại và tự phục hồi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Bộ mẫu dotnet new cho các dự án NewLife: gồm trang quản trị, WebApi, tầng dữ liệu, tác vụ nền, dịch vụ hệ thống và dịch vụ mạng. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Lưu trữ dữ liệu & nhắn tin** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Client Redis .NET hiệu năng cao: độ trễ cỡ micro giây, tích hợp sẵn connection pool và hàng đợi thông điệp, tương thích với Redis trên Alibaba Cloud, Tencent Cloud và Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Client RocketMQ .NET thuần managed: hỗ trợ truy cập qua cả hai giao thức Remoting và gRPC, không phụ thuộc bên thứ ba, tương thích với Apache RocketMQ và nhiều dịch vụ hàng đợi thông điệp trên đám mây. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Triển khai giao thức MQTT không phụ thuộc bên thứ ba: cùng một gói cung cấp client và Broker, hỗ trợ từ phiên bản 3.1 đến 5.0, tích hợp sẵn cụm máy chủ, cầu nối và bộ máy luật. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Cơ sở dữ liệu lai thuần C#: chạy ở cả chế độ nhúng và qua mạng, một bộ máy hợp nhất cơ sở dữ liệu quan hệ, chuỗi thời gian, hàng đợi thông điệp và lưu trữ khóa-giá trị; chỉ cần sao chép thư mục là có thể sao lưu và di chuyển. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Trình điều khiển MySQL ADO.NET thuần C#, không phụ thuộc bên thứ ba: tăng thông lượng bằng ghi hàng loạt theo pipeline và xử lý bất đồng bộ xuyên suốt, hỗ trợ XCode và EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Trình điều khiển TDengine ADO.NET thuần C#: tự động chọn REST, WebSocket hoặc RPC gốc theo địa chỉ; hai cách đầu không cần thư viện động trên máy. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Trình điều khiển ADO.NET thuần C#, không phụ thuộc bên thứ ba: một gói tương thích cả PrestoDB và Trino, ưu tiên tích hợp XCode và hỗ trợ EF Core/EF6 ở chế độ chỉ đọc. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & phân tán** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Hạ tầng phát triển nhanh trang quản trị cho .NET: chỉ cần định nghĩa thực thể là có trang quản trị kèm phân quyền người dùng và API chuẩn; tích hợp sẵn SSO, máy chủ OAuth và khả năng multi-tenant. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Skin giao diện Vue 3 + Element Plus cho Cube: sau khi định nghĩa controller và siêu dữ liệu trường ở backend là có trang CRUD sử dụng được, hỗ trợ ghi đè cục bộ và lắp ghép micro-frontend. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Skin giao diện React 19 + Ant Design 6 cho Cube: sinh danh sách và biểu mẫu theo siêu dữ liệu trường ở backend; kết hợp với NewLife.Cube, chỉ cần thêm gói là có ngay trang quản trị hoàn chỉnh. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Gom đăng ký và khám phá dịch vụ, cấu hình, giám sát, phát hành và gateway của ứng dụng phân tán vào một nền tảng; ứng dụng chỉ cần thêm hai dòng mã, mỗi nút chỉ cần cài một agent là có thể kết nối vào. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Nền tảng lập lịch tác vụ phân tán và tính toán dữ liệu thời gian thực thuần .NET: chia tác vụ lớn thành các phân mảnh song song, tự động thử lại khi thất bại; phía nghiệp vụ chỉ cần viết một Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI, giao diện & thị giác** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Thư viện AI mã nguồn mở cho .NET: dùng giao diện IChatClient thống nhất để kết nối 47 nhà cung cấp dịch vụ mô hình, cung cấp tính năng gọi hàm, MCP, đa phương thức và đa tác nhân. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Hệ thống hội thoại Web tiêu chuẩn mã nguồn mở và AI gateway dựa trên NewLife.AI: cung cấp hội thoại đa mô hình, kỹ năng và quản lý mức sử dụng; có thể triển khai độc lập hoặc nhúng vào ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Thư viện nền tảng hình ảnh .NET thuần managed: không cần thành phần đồ họa hệ thống vẫn mã hóa/giải mã đa định dạng, xử lý điểm ảnh và kết xuất 2D; hỗ trợ NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Khung giao diện đa nền tảng cho HMI công nghiệp, bảng giám sát và văn phòng trên nền công nghệ nội địa: cung cấp cây giao diện, bố cục, kiểu dáng và định tuyến đầu vào thuần managed; ưu tiên cầu nối native, tự vẽ làm phương án dự phòng. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Thư viện hiểu thị giác cho .NET: biến điểm ảnh thành kết quả văn bản, mã vạch, đối tượng và khuôn mặt có thể tìm kiếm, phục vụ ra quyết định; có thể thay thế bộ máy nhận dạng. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Thư viện học máy cho dữ liệu dạng bảng và dữ liệu luồng trên .NET: biến bảng nghiệp vụ thành mô hình có thể triển khai qua bốn bước lấy dữ liệu, huấn luyện, lưu và dự đoán; tái sử dụng kết quả huấn luyện bên ngoài qua ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Công nghiệp & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Thư viện chuẩn IoT: định nghĩa giao diện trình điều khiển, mô hình thiết bị (thing model) và khế ước truyền tải thống nhất, tách nền tảng IoT khỏi trình điều khiển phần cứng, đồng thời cung cấp các trình điều khiển phổ biến cho cổng nối tiếp, TCP, HTTP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Thư viện giao thức Modbus cho hiện trường công nghiệp: đầy đủ cả phía master và slave, bao gồm 19 mã chức năng và truyền tải TCP/UDP/RTU/ASCII, hỗ trợ gom các địa chỉ liên tiếp để thu thập hàng loạt. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Thư viện giao thức S7 của Siemens: truy cập thuần managed các dòng S7-200 đến S7-1500, hỗ trợ đọc/ghi vùng DB và vùng đầu vào/đầu ra, tích hợp sẵn trình mô phỏng PLC và có thể dùng làm trình điều khiển chuẩn IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Thư viện giao thức PLC Omron: dùng FINS/TCP, FINS/UDP và HostLink để bao quát các dòng dùng cổng mạng và cổng nối tiếp, đọc/ghi vùng nhớ và giám sát thiết bị mà không phụ thuộc bên thứ ba. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Thư viện truyền thông PLC Mitsubishi: dùng FxLinks qua cổng nối tiếp cùng khung Ethernet MC, SLMP để bao quát các dòng FX, Q, iQ-R; thuần managed và không phụ thuộc thư viện bản quyền thương mại. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Trình điều khiển truyền thông PLC Schneider: dựa trên Modbus TCP để phân tích các địa chỉ gốc như %MW, %M, %I, %QW; che giấu chi tiết giao thức bằng đọc/ghi theo nhãn và tự động chuyển đổi kiểu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Trình điều khiển giao thức OPC UA và OPC DA: hợp nhất hai loại máy chủ OPC thành giao diện đọc/ghi điểm IoT, trả kết quả kèm mã chất lượng và dấu thời gian, hướng tới điều khiển quá trình và thu thập dữ liệu sản xuất. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Ngăn xếp giao thức điều khiển tòa nhà BACnet/IP: triển khai thuần managed việc phát hiện thiết bị, đọc/ghi thuộc tính, đăng ký thay đổi COV và xử lý cảnh báo; có cả client và máy chủ, có thể dùng làm trình điều khiển cho nền tảng IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Ngăn xếp đầy đủ cho máy chủ mạng và máy chủ ứng dụng LoRaWAN: triển khai thuần C#, kết nối gateway Semtech và hoàn tất nhập mạng OTAA/ABP, lập lịch đường xuống Class A/C cùng lưu trữ dữ liệu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Nền tảng IoT nhẹ và gateway biên: phía thiết bị (southbound) dùng trình điều khiển NewLife.IoT để thu thập dữ liệu, phía nền tảng (northbound) báo cáo và gửi lệnh điều khiển qua HTTP/MQTT; có thể dùng làm bộ khung khởi đầu cho nền tảng tùy chỉnh. | — |
| **Telematics xe cộ** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Toàn bộ chuỗi định vị và giám sát phương tiện JT/T 808: bao gồm ba phiên bản giao thức 2011/2013/2019 và hơn 70 thân thông điệp, kèm gateway TCP, quản trị Web và dịch vụ tiêu thụ dữ liệu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Giao thức kết nối nền tảng tiêu chuẩn ngành JT/T 809: cung cấp client và máy chủ cho các nền tảng giám sát vận tải cấp trên và cấp dưới, hỗ trợ mã hóa đường truyền, bao gồm thông điệp nghiệp vụ của ba phiên bản 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Giao thức video trên xe JT/T 1078: phân tích RTP và đóng gói lại thành FLV/fMP4, cung cấp kết nối TCP/UDP, phát trực tiếp qua HTTP/WebSocket và phát lại bản ghi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Thành phần miền** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Thư viện tài liệu văn phòng mã nguồn mở cho .NET: đọc/ghi thống nhất các định dạng như Excel, Word, PPT, PDF mà không phụ thuộc bên ngoài; cung cấp ảnh chụp cấu trúc và bản vá theo điểm neo cho AI biên tập. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Thư viện xử lý âm thanh đa nền tảng cho .NET: ưu tiên thuần managed trong mã hóa/giải mã, DSP, tiền xử lý giọng nói và đọc/ghi container; chuỗi tín hiệu có thể kết hợp tự do. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Thư viện video .NET hướng tới giám sát IoT và truyền phát đa phương tiện thời gian thực: dùng API cấp khung hình để tổ chức mã hóa/giải mã, container và đẩy luồng, bao quát các tình huống video như ONVIF, GB/T 28181. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Dùng một bộ giao diện IMap để hợp nhất các dịch vụ địa lý như Baidu, AMap, Tencent và Tianditu; tích hợp sẵn chuyển đổi tọa độ và cơ chế circuit breaker cho nhiều Key, doanh nghiệp đổi nhà cung cấp mà không cần sửa mã. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Thư viện tra cứu vị trí IPv4 cho phía máy chủ: ngoại tuyến dùng tìm kiếm nhị phân bằng ánh xạ bộ nhớ để tránh nạp toàn bộ bảng, trực tuyến là tùy chọn kèm cache, tệp dữ liệu tự động cập nhật. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Thư viện ngày lễ Trung Quốc ngoại tuyến cho chấm công, xếp ca và tính phí: tích hợp sẵn lịch nghỉ lễ và làm bù các năm, có thể suy ra các năm tương lai, kèm âm lịch và 24 tiết khí. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Công cụ & sản phẩm** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Hộp công cụ ngoại tuyến đa nền tảng cho nhà phát triển và vận hành: tích hợp các khả năng thông dụng như sinh mã nguồn, gỡ lỗi mạng và thiết bị công nghiệp, mã hóa/giải mã, regex và xử lý văn bản. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Thư viện kiểm soát thứ tự thực thi kiểm thử xUnit: hỗ trợ chạy theo thứ tự mã nguồn hoặc chỉ định độ ưu tiên bằng thuộc tính TestOrder, giúp các ca kiểm thử có phụ thuộc thứ tự chạy đúng như mong đợi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Host máy chủ proxy: một tiến trình đồng thời chạy chuyển tiếp cổng NAT, proxy HTTP thuận và ngược; có thể cài thành dịch vụ hệ thống, hỗ trợ cập nhật nóng cấu hình và NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Nền tảng Git tự lưu trữ sẵn sàng dùng ngay: hỗ trợ kho công khai, kho riêng tư và phân quyền hai cấp nhóm/cá nhân, tích hợp sẵn duyệt mã, xem Blame và kiểm toán thao tác. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Trình cài đặt .NET runtime khởi chạy được từ host phiên bản thấp: tự động chọn phiên bản LTS/STS theo hệ thống và cài đặt im lặng, bao quát Windows cũ và Linux. | — |

> Huy hiệu lấy gói NuGet chính của từng dự án; OPC hiển thị song song hai gói UA và DA, còn các gói theme, gói mở rộng và gói vệ tinh khác xem trên trang NuGet tương ứng. Các thành phần khác không có trong bảng (tiện ích Office, các trình điều khiển giao thức và skin, v.v.) xem tại [tổ chức NewLifeX](https://github.com/NewLifeX) và [newlifex.com](https://newlifex.com).

## Nhóm

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Thành lập năm 2002, nhóm NewLife đã dành hơn hai thập kỷ cho hệ sinh thái .NET, IoT và AI, dẫn dắt gần 100 dự án mã nguồn mở (bản đồ hệ sinh thái gồm 48 dự án trụ cột) và theo đuổi phương châm “học vấn không phân thứ bậc — tinh thông ắt được tôn trọng”.

Các dự án mã nguồn mở bao quát các ngành điện lực, logistics và chuyển phát nhanh, y tế và sức khỏe, điện tử ô tô, điều khiển công nghiệp, giáo dục, thương mại điện tử xuyên biên giới, quản trị doanh nghiệp, internet, dữ liệu lớn và công nghệ thông tin nội địa; nhóm cung cấp giải pháp tích hợp phần cứng và phần mềm cho các ngành này.

Các thành phần mã nguồn mở đã được tải <!--nuget-total:start-->6.97M<!--nuget-total:end--> lần từ NuGet (toàn hệ sinh thái, tính đến 2026-12).

Website: https://newlifex.com · Tổ chức mã nguồn mở: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>Tài khoản WeChat chính thức: 智能大石头 (quét mã để theo dõi)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Giấy phép

MIT, hoàn toàn mở. Cho phép sử dụng thương mại / sửa đổi / phân phối lại (bạn có thể thay "NewLife" bằng thương hiệu doanh nghiệp cho triển khai nội bộ). Chứng chỉ strong-name `newlife.snk` được tích hợp sẵn.

> Nếu dự án này hữu ích với bạn, hãy Star, chia sẻ với đồng nghiệp hoặc gửi góp ý cải tiến qua Issue/PR.
