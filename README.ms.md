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

## Peta Ekosistem

NewLife ialah ekosistem berlapis yang terdiri daripada projek sumber terbuka berversi secara bebas. Peta di bawah dikongsi secara verbatim oleh setiap repositori NewLife; setiap projek memaut ke repositorinya dan pakej NuGet utamanya.

| Projek | Fungsi | Muat Turun |
| --- | --- | --- |
| **Asas** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Pengelogan, konfigurasi, cache, rangkaian, serialisasi, penjadualan dan penjejakan APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware data: jadual tunggal pada skala puluhan bilion, penserpihan automatik, pemisahan baca-tulis, 10+ pangkalan data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Pustaka rangkaian berprestasi tinggi: 1.77 juta pps / 14.5 Gbps pada satu mesin (TCP 1KB, 2026-10), 4 juta sambungan TCP jangka panjang. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Komunikasi protokol dan rangka kerja RPC untuk aplikasi klien/pelayan dan peranti IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Memasang aplikasi .NET sebagai daemon OS: perkhidmatan Windows dan systemd Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Templat projek `dotnet new` untuk projek konsol, web, API, perkhidmatan, data dan IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Data & Pemesejan** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Klien Redis dengan kependaman mikrosaat, berjuta operasi/s dan baris gilir mesej terbina dalam. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Klien RocketMQ terurus sepenuhnya untuk Apache RocketMQ dan Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Klien dan pelayan MQTT, termasuk kesambungan Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Pangkalan data hibrid dalam C#: terbenam atau berangkaian, relasional, siri masa, baris gilir mesej dan KV dalam satu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Pemacu MySql dan lapisan pembantu yang dibina di atas timbunan data NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Pemacu ADO.NET TDengine terurus sepenuhnya dengan pengangkutan REST, WebSocket dan RPC asli, tanpa kebergantungan asli. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Pemacu ADO.NET Presto/Trino C# tulen tanpa kebergantungan pihak ketiga dan integrasi ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & Teragih** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Rangka kerja platform pentadbir pantas: kebenaran, SSO, pelayan OAuth dan perancah CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Contoh bahagian hadapan terpisah untuk Cube: bahagian belakang WebAPI dengan Swagger serta klien React, Vue dan Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Platform perkhidmatan teragih: pengurusan nod, APM, pusat konfigurasi, pendaftaran dan pusat pelepasan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Platform penjadualan tugas teragih dan data masa nyata dengan penserpihan, cubaan semula dan backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI & Penglihatan** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Klien bersatu untuk 46 penyedia LLM serta ChatAI, aplikasi sembang web sedia guna. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Asas pengimejan terurus sepenuhnya: model piksel, kontrak codec, lukisan dan metadata tanpa kebergantungan asli. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Algoritma penglihatan: OCR, kod bar, pengesanan objek dan pengecaman wajah di atas NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Pembelajaran mesin jadual untuk .NET: tukar jadual pangkalan data dan helaian Excel menjadi model ramalan dan pengelasan yang boleh diguna pakai. | — |
| **Industri & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Pustaka piawai IoT yang mentakrifkan kontrak protokol dan abstraksi peranti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Pelaksanaan Modbus TCP/RTU/ASCII di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Protokol PLC Siemens di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Protokol PLC Omron di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Protokol PLC Mitsubishi Melsec di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Pemacu komunikasi PLC Schneider yang dibina di atas Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Klien OPC untuk capaian data industri. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Timbunan protokol automasi bangunan BACnet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Protokol luas kawasan berkuasa rendah LoRaWAN untuk kesambungan IoT jarak jauh. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Platform IoT sumber terbuka ringan dengan pengurusan gerbang dan peranti. | — |
| **Telematik Kenderaan** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Protokol kedudukan kenderaan JT/T 808: 70+ badan mesej, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protokol platform-ke-platform JT/T 809 untuk pihak berkuasa pengangkutan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Video dalam kenderaan JT/T 1078: penghuraian RTP, remux FLV/fMP4 dan penstriman langsung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Komponen Domain** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Satu pakej untuk Excel, Word, PPT, PDF dan 15+ format dokumen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Audio merentas platform: codec, I/O peranti, DSP, kontena dan penstriman. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Codec video, format kontena, pemprosesan bingkai dan penstriman. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Antara muka bersatu untuk Baidu, AMap, Tencent dan Tianditu dengan geokod dan penukaran koordinat. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Geolokasi IPv4 dengan pangkalan data terpeta memori luar talian dan API dalam talian sebagai sandaran. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Pustaka pengenalpastian cuti China dan hari bekerja larasan dengan data tahunan terbina dalam dan sokongan perayaan lunar, sepenuhnya luar talian. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Alat & Produk** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Kotak alat pembangun: rangkaian, port bersiri, kripto, regex, Modbus dan MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Sambungan ujian unit: kelas asas ujian, ujian dipacu data dan pembantu suntikan kebergantungan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Sistem pengurusan kod sumber Git yang dihoskan sendiri. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Memasang runtime .NET yang sepadan secara automatik apabila dilancarkan daripada hos lama. | — |

> Lencana menunjukkan pakej utama setiap projek; pakej tema, sambungan dan satelit disenaraikan pada halaman NuGet masing-masing. 30+ pakej yang tidak disenaraikan di sini (FTP, sambungan Office, pemacu protokol dan banyak lagi) tersedia di bawah [organisasi NewLifeX](https://github.com/NewLifeX) dan di [newlifex.com](https://newlifex.com).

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

## Pasukan

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Ditubuhkan pada 2002, pasukan NewLife telah menghabiskan lebih dua dekad dalam ekosistem .NET dan IoT, menyelia hampir 100 projek sumber terbuka (44 daripadanya teras kepada peta ini), dan menyampaikan penyelesaian perisian serta perkakasan bersepadu untuk industri tenaga, logistik, penjagaan kesihatan, kawalan industri dan internet. Kami berpegang pada moto "ilmu tiada pangkat — penguasaan meraih penghormatan".

Komponen sumber terbuka telah dimuat turun <!--nuget-total:start-->6.48M<!--nuget-total:end--> kali daripada NuGet (seluruh ekosistem, setakat 2026-10).

Laman web: https://newlifex.com · Organisasi sumber terbuka: https://github.com/NewLifeX

<details>
<summary>Akaun Rasmi WeChat: 智能大石头 (imbas untuk mengikuti)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lesen

MIT, sepenuhnya terbuka. Penggunaan komersial / pengubahsuaian / pengedaran semula dibenarkan (anda boleh menggantikan "NewLife" dengan jenama perusahaan anda untuk penggunaan persendirian). Sijil strong-name `newlife.snk` terbina dalam.

> Jika projek ini membantu anda, sila beri Star, kongsikannya dengan pasukan anda atau hantar cadangan penambahbaikan melalui Issue/PR.
