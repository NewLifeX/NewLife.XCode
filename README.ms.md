# NewLife.XCode - Middleware Data / Super ORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md)
<!-- lang:end -->

> ⚠️ Terjemahan ini mungkin sudah lapuk, termasuk strukturnya; [English README](README.md) ialah versi muktamad.

**NewLife.XCode** ialah middleware data .NET berprestasi tinggi yang menumpukan kepada "CRUD + prestasi melampau + data besar-besaran". Ia merangkumi cache berbilang peringkat, pemodelan/migrasi automatik, penserpihan, pertanyaan jenis kuat dan migrasi merentas pangkalan data. Ia menyokong MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / pangkalan data maya rangkaian / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner dan banyak lagi; enjin serasi protokol MySQL dan PostgreSQL (TiDB / Doris / StarRocks / openGauss / Redshift dan lain-lain) menggunakan semula penyedia tersebut. Pelaksanaan pengeluaran mencapai puluhan bilion baris setiap jadual, dan daya pemprosesan pertanyaan boleh mencapai bilion QPS (dengan strategi cache).

Dokumentasi: https://newlifex.com/xcode   Kumpulan QQ komuniti: 1600800 / 1600838

**Kandungan**: [Mula Pantas](#mula-pantas) · [Mengapa XCode](#mengapa-xcode) · [Ciri-ciri Utama](#ciri-ciri-utama) · [Peta Ekosistem](#peta-ekosistem) · [Dokumentasi](#dokumentasi) · [Menyumbang](#menyumbang) · [Pasukan](#pasukan) · [Lesen](#lesen)

## Pangkalan Data yang Disokong

XCode mencapai setiap pangkalan data melalui pakej pemacu ADO.NET yang berasingan. Pasang pakej yang sepadan dengan pangkalan data anda; apabila pemacu tiada, mesej ralat turut menyebut pakej yang perlu ditambah. **33 penyedia protokol komunikasi** terbina dalam — relasional, terbenam, siri masa, kolumnar, dokumen, bersekutu dan gudang data awan — merangkumi **55 pangkalan data** secara keseluruhan: 33 penyedia khusus serta **22 pangkalan data serasi protokol** yang menggunakan semula penyedia MySQL, PostgreSQL atau Prometheus.

| Pangkalan data | Penyedia | Pakej pemacu NuGet | Jenis |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | Relasional |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | Relasional |
| PostgreSQL | `PostgreSQL` | `Npgsql` | Relasional |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | Relasional |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | Terbenam |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | Relasional |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | Relasional |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | Relasional |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | Relasional |
| Kingbase | `KingBase` | `Kdbndp` | Relasional |
| HighGo | `HighGo` | `Nhgdb` | Relasional |
| VastBase | `VastBase` | `Npgsql` | Relasional |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | Relasional |
| Hana | `Hana` | `Sap.Data.Hana` | Dalam memori |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | Berbilang model |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | Kolumnar |
| Vertica | `Vertica` | `Vertica.Data` | Kolumnar |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | Kolumnar |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | OLAP terbenam |
| Snowflake | `Snowflake` | `Snowflake.Data` | Gudang data awan |
| Teradata | `Teradata` | `Teradata.Client.Provider` | Gudang data awan |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | Awan |
| TDengine | `TDengine` | NewLife.TDengine | Siri masa |
| InfluxDB | `InfluxDB` | Terbina dalam | Siri masa |
| OpenTSDB | `OpenTSDB` | Terbina dalam | Siri masa |
| IoTDB | `IoTDB` | Terbina dalam | Siri masa |
| Prometheus | `Prometheus` | Terbina dalam | Siri masa |
| MongoDB | `MongoDB` | `MongoDB.Driver` | Dokumen |
| Presto | `Presto` | `NewLife.Presto` | Bersekutu |
| Trino | `Trino` | `NewLife.Presto` | Bersekutu |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | Terbenam / rangkaian |
| SonnetDB | `SonnetDB` | `SonnetDB` | Terbenam / jauh |
| Network | `Network` | Terbina dalam | Maya |

Pangkalan data serasi protokol tidak memerlukan penyedia baharu; nama penyedia dalam rentetan sambungan memilih alias terbina dalam:

| Pangkalan data | Penyedia yang digunakan semula | Alias penyedia sambungan |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (mod MySQL) | `MySql` | `oceanbase` |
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

Katalog yang sama tersedia pada masa jalan melalui `DatabaseProducts.All`; `DatabaseProducts.ProtocolCount` dan `DatabaseProducts.Count` mengembalikan kedua-dua jumlah. Penyedia Access dan SqlCe dikekalkan tetapi dilumpuhkan.

## Mula Pantas

### Pemasangan

Rujukan NuGet (mana-mana projek):

```
dotnet add package NewLife.XCode
```

Atau gunakan perancah templat:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> Sijil strong-name terbina dalam (newlife.snk); anda boleh menyusun semula untuk rangka kerja perusahaan persendirian.

### Takrifkan model (db.xml)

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

### Hasilkan kelas entiti

- Muat turun xcodetool.exe ke dalam direktori dan klik dua kali, atau jalankan: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- Menjana: 用户信息.cs (kelas data, ditimpa) + 用户信息.Biz.cs (kelas perniagaan, tidak ditimpa).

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

> Apabila menggunakan cache: kurang daripada 1000 entiti → cache jadual penuh; jika tidak, gunakan pertanyaan biasa / cache objek tunggal.

## Mengapa XCode

- **Dibangunkan sendiri dan asli**: dibangunkan sepenuhnya di China tanpa komponen pihak ketiga, dikawal sendiri dan disokong oleh penyelenggaraan jangka panjang.
- **Kesederhanaan**: 90% senario perniagaan hanya memerlukan operasi entiti jadual tunggal, tanpa SQL yang ditulis tangan.
- **Serasi Dapper**: melaksanakan pertanyaan SQL sewenang-wenangnya dan memetakannya kepada mana-mana model entiti; serasi sepenuhnya dengan penggunaan Dapper sambil menambah cache, pemisahan baca/tulis dan penjejakan.
- **Prestasi melampau**: cache berbilang peringkat pada laluan teras + pengoptimuman kelompok + gabungan dalam memori; kelajuan pertanyaan boleh jauh lebih tinggi daripada SQL mentah.
- **Data besar-besaran**: strategi penomboran halaman dan penserpihan asli; projek pengeluaran mencapai puluhan bilion baris setiap jadual; algoritma penomboran halaman menyesuaikan diri dengan pelbagai pangkalan data.
- **Stabil dan matang**: evolusi lebih 20 tahun dan pengesahan pengeluaran yang luas; mengekalkan keserasian dengan versi .NET Framework lama (dari net45).
- **Migrasi automatik**: model/entiti ialah skema; medan baharu disegerakkan secara automatik semasa penggunaan, tanpa skrip SQL tambahan.
- **Evolusi teragih**: strategi penserpihan asli pada peringkat jadual / masa / kunci primer untuk pemisahan dan penskalaan yang lancar.
- **Boleh dipasang sebagai pemalam**: abstraksi DAL + penyedia berasingan; penyesuai pangkalan data tersuai disokong.

## Ciri-ciri Utama

<details>
<summary><b>Pemodelan &amp; Penjanaan Kod</b> (5)</summary>

| Ciri | Keistimewaan Utama |
| --- | --- |
| Model XML (Tables/Columns/Indexes) | Model ialah satu-satunya sumber kebenaran; atribut merangkumi indeks, kekangan unik, nilai lalai, penerangan dan sifat lanjutan. |
| Penjana kod | `xcodetool` (alat global / exe) atau templat T4 VS menukar model XML kepada kelas entiti. |
| Kelas data (`.cs`) | Ditimpa pada setiap penjanaan; menyimpan medan dan pertanyaan asas. |
| Kelas perniagaan (`.Biz.cs`) | Tidak ditimpa selepas penjanaan pertama; letakkan logik tersuai di sini. |
| Kaedah terjana automatik | Indeks dan lajur menghasilkan kaedah pembantu `FindByXxx` / `Search` serta templat secara automatik. |

</details>

<details>
<summary><b>Masa Jalan Entiti &amp; DAL</b> (7)</summary>

| Komponen | Tanggungjawab |
| --- | --- |
| `IEntity` / `Entity` | Model domain kaya yang mengenkapsulasi medan, pengesahan dan kitaran hayat. |
| `IEntityOperate` | Titik masuk operasi statik (Find / FindAll / Query, dsb.). |
| `EntityFactory` | Kilang cache metadata entiti. |
| `EntitySession` (`Meta.Session`) | Konteks entiti pada sambungan/jadual tertentu, dengan cache/statistik peringkat sesi. |
| `Meta` | Konteks statik entiti (skema jadual, medan, cache, dasar penserpihan, dsb.). |
| `DAL` / `IDatabase` / `IDbSession` | Capaian pangkalan data dan operasi metadata bersatu. |
| `CheckTables()` | Menyemak dan menyegerakkan skema semasa permulaan/capaian pertama, secara tak segerak atau segerak mengikut keperluan. |

</details>

<details>
<summary><b>DSL Pertanyaan</b> (8)</summary>

| Keupayaan | Keistimewaan Utama |
| --- | --- |
| `IQueryable<T>` LINQ (v12.0) | `Entity<T>.Query` mengembalikan `IQueryable<T>`, menyokong operasi LINQ standard seperti `Where/OrderBy/Skip/Take/Count/First/ToList`. |
| Pertanyaan fasih `DAL.Select<T>()` (v12.1) | `DAL.Select<T>()` mengembalikan `IQueryable<T>` yang terikat pada sambungan semasa, menyokong panggilan fasih berantai penuh `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| Sifat navigasi (v12.1) | API Fasih `HasOne`/`HasMany` mengkonfigurasi hubungan navigasi; `Include` membina laluan dan memuatkan secara kelompok; `SelectBuilder` menyokong JOIN merentas hubungan navigasi. |
| Syarat sebaris `WhereIf` | `Query.WhereIf(condition, predicate)` dan `FindAllWhereIf` membolehkan penapisan dinamik. |
| `WhereExpression` | Komposisi ungkapan berantai `&` / `\|` / `Contains` / `Between` / `Like`. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | Titik masuk pertanyaan, dengan penomboran halaman terbina dalam `PageFindAll`. |
| `Pager` / `PageParameter` | Membawa penomboran halaman, susunan, statistik `TotalCount` dan sambungan skop data. |
| Fungsi tetingkap (v12.0) | `SelectBuilder.Window` + `WindowFunction` menyokong ROW_NUMBER/RANK/DENSE_RANK serta fungsi tetingkap agregat. |

</details>

<details>
<summary><b>Sistem Cache Berbilang Peringkat</b> (6)</summary>

Direka untuk beban kerja berat baca dan ringan tulis:

| Cache | Keistimewaan Utama |
| --- | --- |
| `Meta.Count` | Cache kiraan baris pantas (menggunakan indeks sistem apabila >1000; SQLite menggunakan Max(identity) serta pampasan tepat tak segerak). |
| `EntityCache` (`Meta.Cache.Entities`) | Cache jadual penuh (disyorkan untuk jadual kecil <1000 baris; dilarang melebihi 10000 baris). |
| `SingleCache` (`Meta.SingleCache[key]`) | Cache objek tunggal peringkat kamus mengikut kunci primer/alternatif; sesuai untuk carian titik yang kerap seperti pengguna. |
| Dasar luput | 60s secara lalai. Bacaan luput mengembalikan data lapuk serta-merta + menyegarkan secara tak segerak. Tulisan membatalkan/mengemas kini cache serta-merta. |
| Kesedaran transaksi | Dalam transaksi, pengubahsuaian terkumpul; cache dikosongkan atau digulung semula secara seragam selepas komit/gulung semula. |
| Cache peringkat kedua (v12.0) | `CacheInvalidator.Provider` menyuntik Redis dan menyelaraskan pembatalan cache entiti merentas proses melalui mekanisme versi. |

</details>

<details>
<summary><b>Kejuruteraan Songsang &amp; Migrasi</b> (3)</summary>

| Keupayaan | Keistimewaan Utama |
| --- | --- |
| Kejuruteraan songsang skema | Mencipta/mengubah skema jadual dan indeks secara songsang daripada entiti, memastikannya konsisten secara automatik. |
| Dasar migrasi setiap entiti | Konfigurasi `Migration` peringkat jadual (atribut `Table` model / `[BindTable]` / pengatasan permulaan `TableItem`) mengawal strategi kejuruteraan songsang bagi setiap entiti (Off / ReadOnly / On / Full). |
| Pengekstrakan model & migrasi merentas pangkalan data | Menyokong pengekstrakan model daripada mana-mana pangkalan data + migrasi data merentas pangkalan data (dengan alat pendamping DataMigration). |

</details>

<details>
<summary><b>Penserpihan (ShardPolicy)</b> (3)</summary>

| Keupayaan | Keistimewaan Utama |
| --- | --- |
| Abstraksi `ShardPolicy` | Contoh `TimeShardPolicy`: nama jadual Table_yyyyMMdd mengikut tarikh. |
| Penghalaan telus | Kod perniagaan masih memanggil Find / Insert / Update dan tidak mengambil peduli nama jadual sebenar. |
| Strategi tersuai | Strategi hash kunci primer / masa / julat yang boleh disesuaikan. |

</details>

<details>
<summary><b>Transaksi &amp; Konsistensi Cache</b> (3)</summary>

| Senario | Keistimewaan Utama |
| --- | --- |
| Tulisan bukan transaksi | Tulisan segera menyebabkan cache berkaitan luput dan membinanya semula secara tak segerak, sambil cuba mengemas kini objek dalam memori secara langsung untuk konsistensi baca/tulis. |
| Komit | Dalam transaksi, cache jadual penuh tidak dikosongkan; hanya objek yang terlibat diubah secara setempat; selepas komit ia dikosongkan atau disegarkan secara seragam. |
| Gulung semula | Semasa gulung semula, perubahan yang dibuat dalam transaksi dikembalikan. |

</details>

<details>
<summary><b>Pengoptimuman Prestasi</b> (6)</summary>

| Teknik | Keistimewaan Utama |
| --- | --- |
| Cache berbilang peringkat | Menjauhkan pertanyaan panas daripada pangkalan data. |
| Tulisan kelompok | Menggabungkan operasi berbilang medan dan berbilang rekod (pengoptimuman dalaman). |
| Algoritma penomboran halaman | Memilih strategi optimum bagi setiap pangkalan data/versi. |
| Malas/tak segerak | Kiraan baris, semakan model dan penyegaran cache semuanya boleh berjalan secara tak segerak. |
| Cache refleksi / pecutan delegasi | Memanaskan akses sifat entiti terlebih dahulu. |
| Gabungan dalam memori | Mencache jadual utama dahulu, kemudian melakukan "gabungan pseudo" dalam memori. |

</details>

<details>
<summary><b>Skop Data &amp; Berbilang Penyewa</b> (5)</summary>

| Keupayaan | Keistimewaan Utama |
| --- | --- |
| Skop data | Kawalan akses data peringkat baris yang menyokong lima skop: "Semua / Jabatan dan sub-jabatan / Jabatan / Diri sendiri sahaja / Tersuai". |
| Pendawaian skop | `DataScopeContext` + `DataScopeFilter` mengenakan penapis pertanyaan, pemilikan lalai semasa sisipan, dan pengesahan semasa kemas kini/padam; alias keserasian `DataScopeInterceptor` dipetakan kepada saluran penapis. |
| Penyertaan entiti | Entiti melaksanakan `IUserScope` / `IDepartmentScope` / `IDataScope`; pengurus jabatan dimasukkan secara automatik dalam skop yang boleh dilihat, dan data sendiri sentiasa boleh diakses. |
| Berbilang penyewa | Selepas entiti melaksanakan `ITenantScope`, `TenantFilter` menambah penapis penyewa pada pertanyaan, mengesahkan/mengisi pengecam penyewa semasa tulisan, dan merangkumi tulisan kelompok serta bersyarat; bacaan cache memintas penapis; alias keserasian `TenantInterceptor` dipetakan kepada saluran penapis, dan EntityBuilder melaksanakan `ITenantScope` secara automatik untuk kelas perniagaan yang mengandungi lajur `TenantId`. |
| Butiran | Lihat `Doc/实体过滤器（IEntityFilter）.md`, `Doc/插件化架构.md`, `Doc/数据权限.md` dan `Doc/权限管理.md` untuk butiran. |

</details>

<details>
<summary><b>Konfigurasi Berbilang Pangkalan Data</b> (4)</summary>

| Keupayaan | Keistimewaan Utama |
| --- | --- |
| SQLite secara lalai | SQLite ialah lalai untuk pembangunan (konfigurasi sifar). |
| Tetapan sambungan | Semasa penggunaan, konfigurasikan `XCode_{ConnName}` dalam fail konfigurasi atau pemboleh ubah persekitaran. |
| Pengecam penyedia | Rentetan sambungan mesti mengandungi pengecam penyedia (contohnya: `provider=MySql;server=...;user=...;******;database=...;`). |
| Berbilang sambungan | Berbilang nama sambungan pangkalan data (ConnName) boleh digunakan bersama dalam proses yang sama. |

</details>

### Contoh Penggunaan

#### Syarat dinamik dan penomboran halaman

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### Mengemas kini medan tertentu (memintas cache; tidak disyorkan untuk penggunaan biasa)

```csharp
UserInfo.Update(UserInfo._.UserName == "Li Si" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### Susunan tersuai dan unjuran lajur

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### Indeks dan kaedah terjana

Tambahkan indeks pada model:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

Selepas penjanaan semula, `FindByUserName` serta kaedah pembantu syarat gabungan / templat Search muncul secara automatik.

Strategi cache entiti: apabila `Meta.Session.Count < 1000`, gunakan carian koleksi dalam memori; jika tidak, pergi ke pangkalan data atau cache objek tunggal.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### Contoh penserpihan

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // customizable database name policy
    TablePolicy = "{0}_{1:yyyyMMdd}", // table name template
    Step = TimeSpan.FromDays(1)
};
```

Semua kod lain seperti Insert / Query kekal tidak berubah dan dihalakan ke jadual tarikh yang berkaitan secara automatik.

#### Contoh asal (dikekalkan)

<details>
<summary><b>Contoh CRUD asal dan pertanyaan kompleks</b></summary>

##### Cipta, baca, kemas kini, padam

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

##### Pertanyaan kompleks

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Zhang San" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### Penanda Aras

| Keupayaan | Metrik (persekitaran biasa) | Nota |
| ---- | ---------------- | ---- |
| Sisipan satu mesin | sehingga ~890k TPS | ujian gabungan kelompok / cache + SQLite / cakera RAM |
| Pertanyaan satu mesin | sehingga ~1.8 bilion QPS | senario jadual kecil + cache entiti / cache objek tunggal |
| Jumlah data setiap jadual | puluhan bilion dalam pengeluaran | strategi penomboran halaman + penserpihan |

> Prestasi sebenar bergantung pada jenis pangkalan data / perkakasan / strategi penserpihan / kadar hit cache.

### Soalan Lazim

- Mengapa Count pertama pantas? `Meta.Count` menggunakan indeks sistem; SQLite mungkin mengambil maksimum identity dahulu dan kemudian memperhalusinya secara tak segerak.
- Berapa cepat cache menjadi konsisten selepas kemas kini? Tulisan dalam proses semasa dicerminkan serta-merta; merentas proses, tunggu luput cache atau gunakan strategi pembatalan aktif.
- Bolehkah migrasi automatik dilumpuhkan? Tetapkan `Migration=Off` (secara global atau setiap jadual), atau gunakan ReadOnly/On/Full mengikut keperluan.
- Pertanyaan kompleks berbilang jadual? Beberapa pertanyaan jadual tunggal + gabungan dalam memori disyorkan (lebih pantas dengan hit cache dan struktur lebih jelas).

## Dokumentasi

- [Navigasi dokumentasi XCode](Doc/XCode文档导航.md): indeks dokumen lengkap dikumpulkan mengikut modul
- [Manual pengguna XCode](Doc/XCode使用手册.md): panduan penggunaan hujung ke hujung
- [Reka bentuk seni bina](Doc/架构设计.md): lapisan, komponen dan keputusan reka bentuk utama · [Matriks sokongan pangkalan data](Doc/数据库支持矩阵.md): enjin yang disokong, pemacu ADO.NET, sempadan keupayaan
- [Penyetempatan berbilang bahasa](Doc/多语言本地化.md): model mesej, jadual bahasa dan pengatasan masa jalan
- Dokumentasi dalam talian: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): sejarah versi

## Menyumbang

### Bina dan uji

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- Tambah kes di bawah `XUnitTest.XCode`; cadangan berkaitan prestasi hendaklah disertakan penanda aras atau penjelasan.
- Ikuti konvensyen repositori (strong naming, multi-TFM, komen XML, penyusunan bersyarat).
- Perubahan API awam memerlukan strategi migrasi (Obsolete → pembuangan).

### Pelepasan

Tolak tag berawalan `v` (contohnya `v2026.1018`) untuk mencetuskan `.github/workflows/publish.yml`. Aliran kerja membungkus XCode, XCodeTool dan pakej penyedia (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`, `XCode.SonnetDB`) dan menolaknya ke NuGet.org dan GitHub Packages.

### Maklum balas

- Isu / PR dialu-alukan: pengoptimuman prestasi / penyedia pangkalan data baharu / penambahbaikan dokumentasi.
- Sebelum menghantar, pastikan `dotnet build` dan ujian unit berkaitan lulus; ikuti konvensyen repositori untuk gaya kod dan mesej commit.
- Laporkan pepijat dan cadangan melalui [Issue](https://github.com/NewLifeX/NewLife.XCode/issues); Star dan PR dialu-alukan.

## Peta Ekosistem

Ekosistem NewLife disusun secara berlapis mengikut kebergantungan, dan setiap projek mempunyai versi serta kitaran pelepasan tersendiri. Peta di bawah dikongsi secara verbatim oleh setiap repositori NewLife; setiap projek dipautkan kepada repositori kod dan pakej NuGet yang sepadan.

| Projek | Fungsi | Muat Turun |
| --- | --- | --- |
| **Asas** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Pustaka teras asas ekosistem NewLife: menyediakan pengelogan, konfigurasi, cache, rangkaian, serialisasi, penjadualan dan penjejakan APM secara bersatu, dengan prestasi tinggi serta peruntukan memori yang rendah. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware data .NET berprestasi tinggi: menyokong jadual tunggal berskala puluhan bilion melalui cache berbilang peringkat, pecahan jadual dan pangkalan data automatik serta pertanyaan berjenis kuat, dan serasi dengan puluhan pangkalan data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Pustaka komunikasi rangkaian .NET berprestasi tinggi, menyokong TCP/UDP dan protokol SRMP; diukur pada satu mesin mencapai 1.77 juta pps dan 4 juta sambungan berterusan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Rangka kerja komunikasi jauh .NET yang bersatu: menggunakan SRMP, HTTP dan WebSocket untuk RPC, tolakan penstriman, penghantaran arahan peranti dan kemas kini automatik. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Rangka kerja perkhidmatan rentas platform untuk aplikasi .NET yang berjalan lama: memasang program sebagai perkhidmatan sistem dan menyediakan pengurusan mula dan henti, pemantauan, mula semula serta pemulihan kendiri secara bersatu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Set templat dotnet new untuk projek NewLife: merangkumi panel pentadbir, WebApi, lapisan data, tugas latar belakang, daemon sistem dan perkhidmatan rangkaian. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Storan Data & Pemesejan** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Klien Redis .NET berprestasi tinggi: kependaman tahap mikrosaat, kolam sambungan dan baris gilir mesej terbina dalam, serta serasi dengan Redis Alibaba Cloud, Tencent Cloud dan Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Klien RocketMQ .NET terurus sepenuhnya: menyokong akses dua protokol Remoting dan gRPC, sifar kebergantungan pihak ketiga, serta serasi dengan Apache RocketMQ dan pelbagai perkhidmatan baris gilir mesej awan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Pelaksanaan protokol MQTT tanpa kebergantungan pihak ketiga: pakej yang sama menyediakan klien dan Broker, merangkumi versi 3.1 hingga 5.0, dengan kluster, jambatan dan enjin peraturan terbina dalam. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Pangkalan data hibrid C# tulen: beroperasi dalam mod terbenam atau berangkaian, dengan satu enjin menggabungkan pangkalan data relasional, siri masa, baris gilir mesej dan storan nilai kunci; menyalin folder sudah cukup untuk sandaran dan migrasi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Pemacu ADO.NET MySQL C# tulen tanpa kebergantungan pihak ketiga: meningkatkan daya pemprosesan melalui penulisan kelompok berpaip dan async hujung ke hujung, serta menyokong XCode dan EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Pemacu ADO.NET TDengine C# tulen: memilih REST, WebSocket atau RPC asli secara automatik berdasarkan alamat; dua yang pertama tidak memerlukan pustaka dinamik tempatan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Pemacu ADO.NET C# tulen tanpa kebergantungan pihak ketiga: satu pakej serasi dengan PrestoDB dan Trino, mengutamakan keserasian dengan XCode serta menyokong EF Core/EF6 baca sahaja. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & Teragih** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Infrastruktur pembangunan pantas panel pentadbir .NET: hanya dengan mentakrifkan entiti, panel pentadbir dengan kebenaran pengguna dan API standard terus tersedia; SSO, pelayan OAuth dan keupayaan berbilang penyewa terbina dalam. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Kulit hadapan Vue 3 + Element Plus untuk Cube: selepas backend mentakrifkan pengawal dan metadata medan, halaman CRUD siap guna terus diperoleh; menyokong tindih ganti separa dan pemasangan mikro-frontend. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Kulit hadapan React 19 + Ant Design 6 untuk Cube: menjana senarai dan borang mengikut metadata medan backend; bersama NewLife.Cube, cukup dengan mengimport pakej untuk memperoleh panel pentadbir yang lengkap. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Menggabungkan pendaftaran dan penemuan, konfigurasi, pemantauan, pelepasan serta gerbang aplikasi teragih dalam satu platform; aplikasi hanya perlu menambah dua baris kod dan setiap nod memasang satu ejen untuk menyertainya. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Platform penjadualan tugas teragih dan pengiraan data masa nyata .NET tulen: memecahkan tugas besar kepada serpihan selari, mencuba semula secara automatik apabila gagal, dan pihak perniagaan hanya perlu menulis satu Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI, Antara Muka & Penglihatan** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Pustaka asas AI sumber terbuka untuk .NET: menggunakan antara muka bersatu IChatClient untuk menyambung 47 pembekal perkhidmatan model, serta menyediakan panggilan fungsi, MCP, multimodal dan keupayaan berbilang agen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Sistem dialog Web standard sumber terbuka dan gerbang AI berasaskan NewLife.AI: menyediakan dialog berbilang model, pengurusan kemahiran dan penggunaan, serta boleh digunakan secara berasingan atau disematkan dalam ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Pustaka asas imej .NET terurus sepenuhnya: mampu melakukan pengekodan dan penyahkodan berbilang format, pemprosesan piksel serta pemaparan 2D tanpa komponen grafik sistem, dan menyokong NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Rangka kerja antara muka rentas platform untuk HMI kawalan industri, papan pemuka pemantauan dan pejabat dalam ekosistem inovasi teknologi domestik: menyediakan pokok antara muka, susun atur, gaya dan penghalaan input secara terurus sepenuhnya, dengan jambatan natif diutamakan dan lukisan kendiri sebagai sandaran. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Pustaka pemahaman visual untuk .NET: menukar piksel menjadi hasil teks, kod bar, objek dan wajah yang boleh dicari serta digunakan untuk membuat keputusan; enjin pengecaman boleh diganti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Pustaka pembelajaran mesin untuk data berjadual dan data aliran .NET: menggunakan empat langkah iaitu pengambilan data, latihan, penyimpanan dan ramalan untuk menjadikan jadual perniagaan sebagai model yang sedia untuk digunakan, serta menggunakan ONNX untuk menggunakan semula hasil latihan luaran. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Perindustrian & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Pustaka standard IoT: mentakrifkan antara muka pemacu, model objek dan kontrak pengangkutan yang bersatu, memisahkan platform IoT daripada pemacu perkakasan, serta menyediakan pemacu umum seperti port bersiri, TCP dan HTTP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Pustaka protokol Modbus untuk industri: menyediakan kedua-dua hujung induk dan hamba, merangkumi 19 kod fungsi dan pengangkutan TCP/UDP/RTU/ASCII, serta menyokong pengumpulan kelompok dengan menggabungkan alamat berturutan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Pustaka protokol S7 Siemens: akses terurus sepenuhnya kepada siri S7-200 hingga S7-1500 dan lain-lain, menyokong baca tulis zon DB dan kawasan input/output, dengan simulator PLC terbina dalam serta boleh digunakan sebagai pemacu standard IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Pustaka protokol PLC Omron: menggunakan FINS/TCP, FINS/UDP dan HostLink untuk merangkumi model antara muka rangkaian dan port bersiri, dengan sifar kebergantungan pihak ketiga untuk baca tulis kawasan memori dan pemantauan peranti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Pustaka komunikasi PLC Mitsubishi: menggunakan FxLinks port bersiri serta bingkai Ethernet MC dan SLMP untuk merangkumi siri FX, Q, iQ-R dan lain-lain; terurus sepenuhnya dan tidak bergantung pada pustaka lesen komersial. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Pemacu komunikasi PLC Schneider: menghuraikan alamat asli seperti %MW, %M, %I dan %QW berdasarkan Modbus TCP, dengan baca tulis gaya tag dan penukaran jenis automatik yang menyembunyikan butiran protokol. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Pemacu protokol OPC UA dan OPC DA: menyatukan kedua-dua jenis pelayan OPC ke dalam antara muka baca tulis titik IoT, mengembalikan hasil dengan kod kualiti dan cap masa, untuk kawalan proses serta pengumpulan data pembuatan. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Timbunan protokol pengautomatan bangunan BACnet/IP: melaksanakan penemuan peranti, baca tulis sifat, langganan perubahan COV dan pengendalian penggera secara terurus sepenuhnya; menyediakan klien dan pelayan, serta boleh digunakan sebagai pemacu platform IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Timbunan penuh pelayan rangkaian dan aplikasi LoRaWAN: dilaksanakan dalam C# tulen, menyambung gerbang Semtech serta melengkapkan penyertaan rangkaian OTAA/ABP, penjadualan pautan bawah Class A/C dan penyimpanan data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Platform IoT ringan dan gerbang tepi: mengumpul data peranti di arah selatan menggunakan pemacu NewLife.IoT, melaporkan dan menghantar arahan kawalan di arah utara melalui HTTP/MQTT, serta boleh dijadikan perancah untuk platform tersuai. | — |
| **Telematik Kenderaan** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Rantaian penuh lokasi dan pemantauan kenderaan JT/T 808: merangkumi tiga versi protokol 2011/2013/2019 dan lebih 70 badan mesej, disertakan gerbang TCP, pengurusan Web dan perkhidmatan penggunaan data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protokol interkoneksi platform standard JT/T 809: menyediakan klien dan pelayan untuk platform pengawalseliaan pengangkutan peringkat atasan dan bawahan, menyokong penyulitan pautan, serta merangkumi tiga versi mesej perniagaan 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protokol video dalam kenderaan JT/T 1078: menghuraikan RTP dan menukar pembungkusan kepada FLV/fMP4, menyediakan capaian TCP/UDP, siaran langsung dan main semula rakaman melalui HTTP/WebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Komponen Domain** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Pustaka dokumen pejabat sumber terbuka untuk .NET: membaca dan menulis format Excel, Word, PPT dan PDF secara bersatu dengan sifar kebergantungan luaran, serta menyediakan snapshot struktur dan tampalan berlabuh untuk penyuntingan AI. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Pustaka pemprosesan audio rentas platform untuk .NET: mengutamakan pelaksanaan terurus sepenuhnya untuk pengekodan dan penyahkodan, DSP, prapemprosesan pertuturan serta baca tulis kontena, dengan rantaian isyarat yang boleh digabungkan secara bebas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Pustaka video .NET untuk pemantauan IoT dan media penstriman masa nyata: menyusun pengekodan dan penyahkodan, kontena serta penghantaran strim melalui API peringkat bingkai, merangkumi senario video seperti ONVIF dan GB/T 28181. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Menyatukan perkhidmatan geografi Baidu, AMap, Tencent, Tianditu dan lain-lain melalui satu set antara muka IMap, dengan penukaran koordinat dan pemutus litar berbilang kunci terbina dalam; pihak perniagaan boleh menukar pembekal tanpa mengubah kod. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Pustaka geolokasi IPv4 untuk pelayan: mod luar talian menggunakan carian binari memori terpeta untuk mengelakkan pemuatan keseluruhan jadual, mod dalam talian adalah pilihan dan disertai cache, fail data dikemas kini secara automatik. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Pustaka cuti China luar talian untuk kehadiran, jadual syif dan pengebilan: carta cuti dan hari bekerja ganti bagi tahun-tahun lepas terbina dalam, boleh mengunjur tahun hadapan, serta disertakan kalendar lunar dan 24 tempoh suria. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Alat & Produk** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Kotak alat luar talian rentas platform untuk pembangun dan operasi: mengintegrasikan penjanaan kod, penyahpepijatan rangkaian dan peranti industri, penyulitan serta penyahsulitan, regex dan pemprosesan teks, dan keupayaan biasa yang lain. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Pustaka kawalan susunan pelaksanaan ujian xUnit: menyokong pelaksanaan mengikut susunan kod sumber dan penetapan keutamaan melalui atribut TestOrder, supaya kes ujian yang mempunyai kebergantungan urutan berjalan seperti dijangka. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Hos pelayan proksi: menghoskan pemajuan port NAT serta proksi hadapan dan belakang HTTP secara serentak dalam satu proses; boleh dipasang sebagai perkhidmatan sistem, menyokong kemas kini panas konfigurasi dan NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Platform Git terhos sendiri sedia guna: menyokong repositori awam dan persendirian serta kebenaran dua peringkat iaitu pasukan dan individu, dengan pelayaran kod, semakan Blame dan audit operasi terbina dalam. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Pemasang runtime .NET yang boleh dilancarkan daripada hos versi lama: memilih versi LTS/STS secara automatik mengikut sistem dan memasangnya secara senyap, merangkumi Windows dan Linux yang lebih lama. | — |

> Lencana mengambil pakej NuGet utama setiap projek; OPC memaparkan pakej UA dan DA secara selari, manakala pakej tema, pakej sambungan dan pakej satelit lain boleh dilihat pada halaman NuGet masing-masing. Komponen lain yang tidak tersenarai dalam jadual (sambungan Office, pelbagai pemacu protokol, kulit dan sebagainya) boleh didapati di [organisasi NewLifeX](https://github.com/NewLifeX) dan [newlifex.com](https://newlifex.com).

## Pasukan

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Pasukan NewLife ditubuhkan pada 2002 dan telah lebih dua puluh tahun menumpukan perhatian kepada ekosistem teknologi .NET, IoT dan AI. Pasukan ini menerajui hampir 100 projek sumber terbuka (48 projek utama disenaraikan dalam peta ekosistem) serta menjadikan “ilmu tiada peringkat, yang menguasai menjadi guru” sebagai pegangan.

Projek sumber terbuka merangkumi industri seperti tenaga elektrik, logistik dan penghantaran, penjagaan kesihatan, elektronik automotif, kawalan industri, pendidikan, e-dagang rentas sempadan, pengurusan perusahaan, internet, data besar dan inovasi teknologi domestik, serta menyediakan penyelesaian bersepadu perkakasan dan perisian untuk industri-industri tersebut.

Komponen sumber terbuka telah dimuat turun secara kumulatif <!--nuget-total:start-->6.97M<!--nuget-total:end--> kali daripada NuGet (skop seluruh ekosistem, setakat 2026-12).

Laman web: https://newlifex.com · Organisasi sumber terbuka: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>Akaun Rasmi WeChat: 智能大石头 (imbas untuk mengikuti)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lesen

MIT, sepenuhnya terbuka. Penggunaan komersial / pengubahsuaian / pengedaran semula dibenarkan (anda boleh menggantikan "NewLife" dengan jenama perusahaan anda untuk penggunaan persendirian). Sijil strong-name `newlife.snk` terbina dalam.

> Jika projek ini membantu anda, sila beri Star, kongsikannya dengan pasukan anda atau hantar cadangan penambahbaikan melalui Issue/PR.
