# NewLife.XCode – Middleware Data / Super ORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ Terjemahan ini mungkin sudah usang, termasuk strukturnya; acuan resminya adalah [README bahasa Inggris](README.md).

**NewLife.XCode** adalah middleware data .NET berperforma tinggi yang berfokus pada "CRUD + performa ekstrem + data masif". Paket ini mencakup caching bertingkat, pemodelan/migrasi otomatis, sharding, kueri bertipe kuat, dan migrasi lintas basis data. Dukungannya meliputi MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network virtual database / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner, dan masih banyak lagi; mesin yang kompatibel dengan protokol MySQL dan PostgreSQL (TiDB / Doris / StarRocks / openGauss / Redshift, dan lain-lain) menggunakan kembali penyedia tersebut. Penerapan di lingkungan produksi mencapai puluhan miliar baris per tabel, dan throughput kueri dapat mencapai miliaran QPS (dengan strategi caching).

Dokumentasi: https://newlifex.com/xcode   Grup QQ komunitas: 1600800 / 1600838

**Isi**: [Mulai Cepat](#mulai-cepat) · [Mengapa XCode](#mengapa-xcode) · [Fitur Utama](#fitur-utama) · [Peta Ekosistem](#peta-ekosistem) · [Dokumentasi](#dokumentasi) · [Berkontribusi](#berkontribusi) · [Tim](#tim) · [Lisensi](#lisensi)

## Basis Data yang Didukung

XCode menjangkau setiap basis data melalui paket driver ADO.NET terpisah. Pasang paket yang sesuai dengan basis data Anda; bila driver tidak tersedia, pesan kesalahan juga menyebutkan paket yang perlu ditambahkan. Sebanyak **33 penyedia protokol komunikasi** sudah tersedia bawaan — relasional, tertanam, deret waktu, kolumnar, dokumen, federasi, dan gudang data cloud — yang mencakup total **55 basis data**: 33 penyedia khusus ditambah **22 basis data yang kompatibel protokol** yang menggunakan kembali penyedia MySQL, PostgreSQL, atau Prometheus.

| Basis Data | Penyedia | Paket driver NuGet | Jenis |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | Relasional |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | Relasional |
| PostgreSQL | `PostgreSQL` | `Npgsql` | Relasional |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | Relasional |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | Tertanam |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | Relasional |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | Relasional |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | Relasional |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | Relasional |
| Kingbase | `KingBase` | `Kdbndp` | Relasional |
| HighGo | `HighGo` | `Nhgdb` | Relasional |
| VastBase | `VastBase` | `Npgsql` | Relasional |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | Relasional |
| Hana | `Hana` | `Sap.Data.Hana` | Dalam memori |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | Multi-model |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | Kolumnar |
| Vertica | `Vertica` | `Vertica.Data` | Kolumnar |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | Kolumnar |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | OLAP tertanam |
| Snowflake | `Snowflake` | `Snowflake.Data` | Gudang data cloud |
| Teradata | `Teradata` | `Teradata.Client.Provider` | Gudang data cloud |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | Cloud |
| TDengine | `TDengine` | NewLife.TDengine | Deret waktu |
| InfluxDB | `InfluxDB` | Bawaan | Deret waktu |
| OpenTSDB | `OpenTSDB` | Bawaan | Deret waktu |
| IoTDB | `IoTDB` | Bawaan | Deret waktu |
| Prometheus | `Prometheus` | Bawaan | Deret waktu |
| MongoDB | `MongoDB` | `MongoDB.Driver` | Dokumen |
| Presto | `Presto` | `NewLife.Presto` | Federasi |
| Trino | `Trino` | `NewLife.Presto` | Federasi |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | Tertanam / jaringan |
| SonnetDB | `SonnetDB` | `SonnetDB` | Tertanam / remote |
| Network | `Network` | Bawaan | Virtual |

Basis data yang kompatibel protokol tidak memerlukan penyedia baru; nama penyedia pada string koneksi memilih alias bawaan:

| Basis Data | Penyedia yang Digunakan Ulang | Alias penyedia koneksi |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (mode MySQL) | `MySql` | `oceanbase` |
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

Katalog yang sama tersedia saat runtime melalui `DatabaseProducts.All`; `DatabaseProducts.ProtocolCount` dan `DatabaseProducts.Count` mengembalikan kedua total tersebut. Penyedia Access dan SqlCe tetap dipertahankan tetapi dinonaktifkan.

## Mulai Cepat

### Instalasi

Referensi NuGet (proyek mana pun):

```
dotnet add package NewLife.XCode
```

Atau gunakan kerangka proyek dari template:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> Sertifikat strong-name sudah terpasang bawaan (newlife.snk); Anda dapat mengompilasi ulang untuk kerangka perusahaan privat.

### Mendefinisikan model (db.xml)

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

### Menghasilkan kelas entitas

- Unduh xcodetool.exe ke dalam direktori lalu klik dua kali, atau jalankan: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- Menghasilkan: 用户信息.cs (kelas data, ditimpa pada setiap generasi) + 用户信息.Biz.cs (kelas bisnis, tidak ditimpa).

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

> Saat menggunakan cache: kurang dari 1000 entitas → cache seluruh tabel; jika tidak, gunakan kueri biasa / cache objek tunggal.

## Mengapa XCode

- **Asli dan dikembangkan sendiri**: dikembangkan sepenuhnya di Tiongkok tanpa komponen pihak ketiga, dikendalikan sendiri, dan didukung pemeliharaan jangka panjang.
- **Kesederhanaan**: 90% skenario bisnis hanya memerlukan operasi entitas tabel tunggal, tanpa SQL yang ditulis manual.
- **Kompatibel dengan Dapper**: menjalankan kueri SQL apa pun dan memetakannya ke model entitas mana pun; sepenuhnya kompatibel dengan cara pakai Dapper sekaligus menambahkan caching, pemisahan baca/tulis, dan tracing.
- **Performa ekstrem**: caching bertingkat pada jalur inti + optimasi batch + join di memori; kecepatan kueri bisa jauh lebih tinggi daripada SQL mentah.
- **Data masif**: strategi paging dan sharding native; proyek produksi mencapai puluhan miliar baris per tabel; algoritme paging beradaptasi dengan berbagai basis data.
- **Stabil dan matang**: lebih dari 20 tahun evolusi dan validasi produksi yang luas; tetap kompatibel dengan versi .NET Framework lama (mulai net45).
- **Migrasi otomatis**: model/entitas adalah skema; kolom baru disinkronkan otomatis saat deployment, tanpa skrip SQL tambahan.
- **Evolusi terdistribusi**: strategi sharding native per tabel / waktu / kunci primer untuk pemecahan dan penskalaan yang mulus.
- **Dapat dipasangi plugin**: abstraksi DAL + penyedia terpisah; adaptor basis data kustom didukung.

## Fitur Utama

<details>
<summary><b>Pemodelan &amp; Pembuatan Kode</b> (5)</summary>

| Fitur | Karakteristik Utama |
| --- | --- |
| Model XML (Tables/Columns/Indexes) | Model adalah satu-satunya sumber kebenaran; atribut mencakup indeks, batasan unik, nilai default, deskripsi, dan properti tambahan. |
| Generator kode | `xcodetool` (alat global / exe) atau template T4 Visual Studio mengubah model XML menjadi kelas entitas. |
| Kelas data (`.cs`) | Ditimpa pada setiap generasi; berisi bidang dan kueri dasar. |
| Kelas bisnis (`.Biz.cs`) | Tidak ditimpa setelah generasi pertama; tempatkan logika kustom di sini. |
| Metode yang dihasilkan otomatis | Indeks dan kolom otomatis menghasilkan metode bantu `FindByXxx` / `Search` beserta templatnya. |

</details>

<details>
<summary><b>Runtime Entitas &amp; DAL</b> (7)</summary>

| Komponen | Tanggung Jawab |
| --- | --- |
| `IEntity` / `Entity` | Model domain kaya yang merangkum bidang, validasi, dan siklus hidup. |
| `IEntityOperate` | Titik masuk operasi statis (Find / FindAll / Query, dan sebagainya). |
| `EntityFactory` | Pabrik cache metadata entitas. |
| `EntitySession` (`Meta.Session`) | Konteks entitas pada koneksi/tabel tertentu, dengan cache/statistik tingkat sesi. |
| `Meta` | Konteks statis entitas (skema tabel, bidang, cache, kebijakan sharding, dan sebagainya). |
| `DAL` / `IDatabase` / `IDbSession` | Akses basis data dan operasi metadata yang terpadu. |
| `CheckTables()` | Memeriksa dan menyinkronkan skema saat startup/akses pertama, secara asinkron atau sinkron sesuai kebutuhan. |

</details>

<details>
<summary><b>DSL Kueri</b> (8)</summary>

| Kemampuan | Karakteristik Utama |
| --- | --- |
| `IQueryable<T>` LINQ (v12.0) | `Entity<T>.Query` mengembalikan `IQueryable<T>`, mendukung operasi LINQ standar seperti `Where/OrderBy/Skip/Take/Count/First/ToList`. |
| Kueri fluent `DAL.Select<T>()` (v12.1) | `DAL.Select<T>()` mengembalikan `IQueryable<T>` yang terikat pada koneksi saat ini, mendukung pemanggilan fluent berantai penuh `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| Properti navigasi (v12.1) | Fluent API `HasOne`/`HasMany` mengonfigurasi relasi navigasi; `Include` menyusun jalur dan memuat secara batch; `SelectBuilder` mendukung JOIN lintas relasi navigasi. |
| Kondisi inline `WhereIf` | `Query.WhereIf(condition, predicate)` dan `FindAllWhereIf` memungkinkan penyaringan dinamis. |
| `WhereExpression` | Komposisi ekspresi berantai `&` / `\|` / `Contains` / `Between` / `Like`. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | Titik masuk kueri, dengan paging bawaan pada `PageFindAll`. |
| `Pager` / `PageParameter` | Membawa paging, pengurutan, statistik `TotalCount`, dan ekstensi cakupan data. |
| Fungsi jendela (v12.0) | `SelectBuilder.Window` + `WindowFunction` mendukung ROW_NUMBER/RANK/DENSE_RANK serta fungsi jendela agregat. |

</details>

<details>
<summary><b>Sistem Cache Bertingkat</b> (6)</summary>

Dirancang untuk beban kerja yang banyak membaca dan sedikit menulis:

| Cache | Karakteristik Utama |
| --- | --- |
| `Meta.Count` | Cache jumlah baris yang cepat (memakai indeks sistem bila >1000; SQLite memakai Max(identity) ditambah kompensasi eksak asinkron). |
| `EntityCache` (`Meta.Cache.Entities`) | Cache seluruh tabel (disarankan untuk tabel kecil <1000 baris; dilarang di atas 10000 baris). |
| `SingleCache` (`Meta.SingleCache[key]`) | Cache objek tunggal tingkat dictionary berdasarkan kunci primer/alternatif; cocok untuk pencarian titik yang sering, misalnya pengguna. |
| Kebijakan kedaluwarsa | Default 60 detik. Pembacaan yang sudah kedaluwarsa langsung mengembalikan data lama + menyegarkan secara asinkron. Penulisan langsung membatalkan/memperbarui cache. |
| Kesadaran transaksi | Di dalam transaksi, perubahan terakumulasi; cache dibersihkan atau dikembalikan secara seragam setelah commit/rollback. |
| Cache tingkat dua (v12.0) | `CacheInvalidator.Provider` menyuntikkan Redis dan mengoordinasikan pembatalan cache entitas antar-proses melalui mekanisme versi. |

</details>

<details>
<summary><b>Reverse Engineering &amp; Migrasi</b> (3)</summary>

| Kemampuan | Karakteristik Utama |
| --- | --- |
| Reverse engineering skema | Membuat/mengubah skema tabel dan indeks secara terbalik dari entitas, dan menjaganya tetap konsisten secara otomatis. |
| Kebijakan migrasi per entitas | Konfigurasi `Migration` tingkat tabel (atribut model `Table` / `[BindTable]` / penimpaan saat startup `TableItem`) mengendalikan strategi reverse engineering per entitas (Off / ReadOnly / On / Full). |
| Ekstraksi model & migrasi lintas basis data | Mendukung ekstraksi model dari basis data mana pun + migrasi data lintas basis data (dengan alat pendamping DataMigration). |

</details>

<details>
<summary><b>Sharding (ShardPolicy)</b> (3)</summary>

| Kemampuan | Karakteristik Utama |
| --- | --- |
| Abstraksi `ShardPolicy` | Contoh `TimeShardPolicy`: nama tabel Table_yyyyMMdd berdasarkan tanggal. |
| Perutean transparan | Kode bisnis tetap memanggil Find / Insert / Update dan tidak peduli dengan nama tabel sebenarnya. |
| Strategi kustom | Strategi hash kunci primer / waktu / rentang yang dapat disesuaikan. |

</details>

<details>
<summary><b>Transaksi &amp; Konsistensi Cache</b> (3)</summary>

| Skenario | Karakteristik Utama |
| --- | --- |
| Penulisan non-transaksional | Penulisan segera membuat cache terkait kedaluwarsa dan membangunnya ulang secara asinkron, sekaligus mencoba memperbarui objek di memori secara langsung demi konsistensi baca/tulis. |
| Commit | Di dalam transaksi, cache seluruh tabel tidak dibersihkan; hanya objek yang terkena yang diubah secara lokal; setelah commit cache dibersihkan atau disegarkan secara seragam. |
| Rollback | Saat rollback, perubahan yang dilakukan di dalam transaksi dikembalikan. |

</details>

<details>
<summary><b>Optimasi Performa</b> (6)</summary>

| Teknik | Karakteristik Utama |
| --- | --- |
| Caching bertingkat | Menjauhkan kueri panas dari basis data. |
| Penulisan batch | Menggabungkan operasi multi-bidang dan multi-rekaman (optimasi internal). |
| Algoritme paging | Memilih strategi optimal per basis data/versi. |
| Lazy/asinkron | Jumlah baris, pemeriksaan model, dan penyegaran cache semuanya dapat berjalan asinkron. |
| Cache refleksi / akselerasi delegate | Memanaskan aksesor properti entitas lebih dahulu. |
| Asosiasi di memori | Meng-cache tabel utama lebih dulu, lalu melakukan "pseudo join" di memori. |

</details>

<details>
<summary><b>Cakupan Data &amp; Multi-Tenancy</b> (5)</summary>

| Kemampuan | Karakteristik Utama |
| --- | --- |
| Cakupan data | Kontrol akses data tingkat baris yang mendukung lima cakupan: "Semua / Departemen dan subdepartemen / Departemen / Hanya sendiri / Kustom". |
| Penyambungan cakupan | `DataScopeContext` + `DataScopeFilter` menerapkan filter kueri, kepemilikan default saat penyisipan, dan validasi saat pembaruan/penghapusan; alias kompatibilitas `DataScopeInterceptor` memetakan ke alur filter. |
| Opt-in per entitas | Entitas mengimplementasikan `IUserScope` / `IDepartmentScope` / `IDataScope`; manajer departemen otomatis masuk ke cakupan yang terlihat, dan data milik sendiri selalu dapat diakses. |
| Multi-tenancy | Setelah entitas mengimplementasikan `ITenantScope`, `TenantFilter` menambahkan filter penyewa pada kueri, memvalidasi/mengisi pengenal penyewa saat menulis, serta mencakup penulisan batch dan berbasis kondisi; pembacaan dari cache melewati filter; alias kompatibilitas `TenantInterceptor` memetakan ke alur filter, dan EntityBuilder otomatis mengimplementasikan `ITenantScope` untuk kelas bisnis yang memiliki kolom `TenantId`. |
| Detail | Lihat `Doc/实体过滤器（IEntityFilter）.md`, `Doc/插件化架构.md`, `Doc/数据权限.md`, dan `Doc/权限管理.md` untuk detailnya. |

</details>

<details>
<summary><b>Konfigurasi Multi-Basis Data</b> (4)</summary>

| Kemampuan | Karakteristik Utama |
| --- | --- |
| SQLite sebagai default | SQLite adalah default untuk pengembangan (tanpa konfigurasi). |
| Pengaturan koneksi | Saat deployment, konfigurasikan `XCode_{ConnName}` di file konfigurasi atau variabel lingkungan. |
| Pengenal penyedia | String koneksi harus menyertakan pengenal penyedia (contoh: `provider=MySql;server=...;user=...;******;database=...;`). |
| Beberapa koneksi | Beberapa nama koneksi basis data (ConnName) dapat digunakan bersama dalam proses yang sama. |

</details>

### Contoh Penggunaan

#### Kondisi dinamis dan paging

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### Memperbarui bidang tertentu (melewati cache; tidak disarankan untuk penggunaan biasa)

```csharp
UserInfo.Update(UserInfo._.UserName == "Li Si" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### Pengurutan kustom dan proyeksi kolom

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### Indeks dan metode yang dihasilkan

Tambahkan indeks ke model:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

Setelah generasi ulang, `FindByUserName` serta metode bantu kondisi gabungan / templat Search muncul secara otomatis.

Strategi cache entitas: bila `Meta.Session.Count < 1000`, gunakan pencarian pada koleksi di memori; jika tidak, akses basis data atau cache objek tunggal.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### Contoh sharding

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // customizable database name policy
    TablePolicy = "{0}_{1:yyyyMMdd}", // table name template
    Step = TimeSpan.FromDays(1)
};
```

Semua kode lain seperti Insert / Query tetap tidak berubah dan otomatis dirutekan ke tabel tanggal yang sesuai.

#### Contoh asli (dipertahankan)

<details>
<summary><b>Contoh CRUD dan kueri kompleks asli</b></summary>

##### Membuat, membaca, memperbarui, menghapus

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

##### Kueri kompleks

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Zhang San" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### Benchmark

| Kemampuan | Metrik (lingkungan tipikal) | Catatan |
| ---- | ---------------- | ---- |
| Insert satu mesin | hingga ~890k TPS | uji kombinasi batch / cache + SQLite / RAM disk |
| Kueri satu mesin | hingga ~1,8 miliar QPS | skenario tabel kecil + cache entitas / cache objek tunggal |
| Volume data per tabel | puluhan miliar di produksi | strategi paging + sharding |

> Performa aktual bergantung pada jenis basis data / perangkat keras / strategi sharding / rasio hit cache.

### FAQ

- Mengapa Count pertama cepat? `Meta.Count` memakai indeks sistem; SQLite mungkin lebih dulu mengambil nilai maksimum identity lalu menyempurnakannya secara asinkron.
- Seberapa cepat cache konsisten setelah pembaruan? Penulisan di proses saat ini langsung tercermin; antar-proses, tunggu cache kedaluwarsa atau gunakan strategi pembatalan aktif.
- Bisakah migrasi otomatis dinonaktifkan? Atur `Migration=Off` (global atau per tabel), atau gunakan ReadOnly/On/Full sesuai kebutuhan.
- Kueri kompleks multi-tabel? Disarankan beberapa kueri tabel tunggal + asosiasi di memori (lebih cepat bila cache hit dan strukturnya lebih jelas).

## Peta Ekosistem

NewLife adalah ekosistem berlapis yang terdiri dari proyek sumber terbuka dengan versi independen. Peta di bawah ini dibagikan secara identik oleh setiap repositori NewLife; setiap proyek menautkan ke repositorinya dan paket NuGet utamanya.

| Proyek | Fungsinya | Unduhan |
| --- | --- | --- |
| **Fondasi** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Logging, konfigurasi, caching, jaringan, serialisasi, penjadwalan, dan tracing APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware data: tabel tunggal pada skala puluhan miliar baris, sharding otomatis, pemisahan baca-tulis, 10+ basis data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Pustaka jaringan berperforma tinggi: 1,77 juta pps / 14,5 Gbps pada satu mesin (TCP 1KB, 2026-10), 4 juta koneksi TCP berumur panjang. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Komunikasi protokol dan kerangka RPC untuk aplikasi klien/server dan perangkat IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Memasang aplikasi .NET sebagai daemon sistem operasi: layanan Windows dan systemd Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Template proyek `dotnet new` untuk proyek konsol, web, API, layanan, data, dan IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Data & Pesan** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Klien Redis dengan latensi mikrodetik, jutaan operasi per detik, dan antrean pesan bawaan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Klien RocketMQ sepenuhnya managed untuk Apache RocketMQ dan Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Klien dan server MQTT, termasuk konektivitas Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Basis data hibrida dalam C#: tertanam atau melalui jaringan, relasional, deret waktu, antrean pesan, dan KV dalam satu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Driver MySql dan lapisan pembantu yang dibangun di atas tumpukan data NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Driver ADO.NET TDengine sepenuhnya managed dengan transport REST, WebSocket, dan RPC native, tanpa dependensi native. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Driver ADO.NET Presto/Trino C# murni tanpa dependensi pihak ketiga dengan integrasi ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & Terdistribusi** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Kerangka platform admin yang cepat: izin, SSO, server OAuth, dan scaffolding CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Contoh front-end terpisah untuk Cube: backend WebAPI dengan Swagger plus klien React, Vue, dan Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Platform layanan terdistribusi: manajemen node, APM, pusat konfigurasi, registry, dan pusat rilis. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Platform penjadwalan tugas terdistribusi dan data real-time dengan sharding, retry, dan backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI & Visi** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Klien terpadu untuk 46 penyedia LLM plus ChatAI, aplikasi obrolan web siap pakai. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Fondasi imaging sepenuhnya managed: model piksel, kontrak codec, penggambaran, dan metadata tanpa dependensi native. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Algoritma visi: OCR, barcode, deteksi objek, dan pengenalan wajah di atas NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Machine learning tabular untuk .NET: mengubah tabel basis data dan lembar Excel menjadi model prediksi serta klasifikasi yang siap diterapkan. | — |
| **Industri & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Pustaka standar IoT yang mendefinisikan kontrak protokol dan abstraksi perangkat. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Implementasi Modbus TCP/RTU/ASCII di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Protokol PLC Siemens di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Protokol PLC Omron di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Protokol PLC Mitsubishi Melsec di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Driver komunikasi PLC Schneider yang dibangun di atas Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Klien OPC untuk akses data industri. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Tumpukan protokol otomasi gedung BACnet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Protokol area luas berdaya rendah LoRaWAN untuk konektivitas IoT jarak jauh. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Platform IoT sumber terbuka yang ringan dengan manajemen gateway dan perangkat. | — |
| **Telematika Kendaraan** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Protokol penentuan posisi kendaraan JT/T 808: 70+ badan pesan, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protokol platform-ke-platform JT/T 809 untuk otoritas transportasi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Video dalam kendaraan JT/T 1078: parsing RTP, remuxing FLV/fMP4, dan streaming langsung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Komponen Domain** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Satu paket untuk Excel, Word, PPT, PDF, dan 15+ format dokumen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Audio lintas platform: codec, I/O perangkat, DSP, kontainer, dan streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Codec video, format kontainer, pemrosesan frame, dan streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Antarmuka terpadu atas Baidu, AMap, Tencent, dan Tianditu dengan geocoding dan konversi koordinat. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Geolokasi IPv4 dengan basis data offline memory-mapped dan API online sebagai fallback. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Pustaka identifikasi hari libur Tiongkok dan hari kerja pengganti dengan data tahunan bawaan serta dukungan festival lunar, sepenuhnya offline. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Perkakas & Produk** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Kotak alat pengembang: jaringan, port serial, kripto, regex, Modbus, dan MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Ekstensi unit test: kelas dasar pengujian, pengujian berbasis data, dan pembantu injeksi dependensi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Sistem manajemen kode sumber Git yang dihosting sendiri. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Memasang runtime .NET yang sesuai secara otomatis saat diluncurkan dari host yang lebih lama. | — |

> Badge menampilkan paket utama setiap proyek; paket tema, ekstensi, dan satelit tercantum di halaman NuGet masing-masing. 30+ paket yang tidak tercantum di sini (FTP, ekstensi Office, driver protokol, dan lainnya) tersedia di [organisasi NewLifeX](https://github.com/NewLifeX) dan di [newlifex.com](https://newlifex.com).

## Dokumentasi

- [Navigasi dokumentasi XCode](Doc/XCode文档导航.md): indeks dokumen lengkap yang dikelompokkan per modul
- [Panduan pengguna XCode](Doc/XCode使用手册.md): panduan penggunaan menyeluruh dari awal hingga akhir
- [Desain arsitektur](Doc/架构设计.md): pelapisan, komponen, dan keputusan desain utama
- [Matriks dukungan basis data](Doc/数据库支持矩阵.md): mesin yang didukung, driver ADO.NET, dan batas kemampuan
- [Lokalisasi multibahasa](Doc/多语言本地化.md): model pesan, tabel bahasa, dan penimpaan saat runtime
- Dokumentasi online: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): riwayat versi

## Berkontribusi

### Build dan pengujian

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- Tambahkan kasus uji di bawah `XUnitTest.XCode`; saran terkait performa sebaiknya menyertakan benchmark atau penjelasan.
- Ikuti konvensi repositori (strong naming, multi-TFM, komentar XML, kompilasi kondisional).
- Perubahan API publik memerlukan strategi migrasi (Obsolete → penghapusan).

### Rilis

Push tag berawalan `v` (misalnya `v2026.1018`) untuk memicu `.github/workflows/publish.yml`. Alur kerja tersebut mengemas XCode, XCodeTool, dan paket penyedia (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`, `XCode.SonnetDB`) lalu mendorongnya ke NuGet.org dan GitHub Packages.

### Umpan balik

- Issue / PR sangat diterima: optimasi performa / penyedia basis data baru / perbaikan dokumentasi.
- Sebelum mengirimkan, pastikan `dotnet build` dan unit test terkait lulus; ikuti konvensi repositori untuk gaya kode dan pesan commit.
- Laporkan bug dan saran melalui [Issue](https://github.com/NewLifeX/NewLife.XCode/issues); Star dan PR sangat diterima.

## Tim

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Didirikan pada tahun 2002, tim NewLife telah berkecimpung lebih dari dua dekade di ekosistem .NET dan IoT, memelihara hampir 100 proyek sumber terbuka (44 di antaranya menjadi inti peta ini), dan menghadirkan solusi perangkat lunak serta perangkat keras terintegrasi untuk industri energi, logistik, kesehatan, kendali industri, dan internet. Kami berpegang pada semboyan "belajar tidak mengenal senioritas — penguasaan yang mendatangkan rasa hormat".

Komponen sumber terbuka telah diunduh <!--nuget-total:start-->6.48M<!--nuget-total:end--> kali dari NuGet (seluruh ekosistem, per 2026-10).

Situs web: https://newlifex.com · Organisasi sumber terbuka: https://github.com/NewLifeX

<details>
<summary>Akun Resmi WeChat: 智能大石头 (pindai untuk mengikuti)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lisensi

MIT, sepenuhnya terbuka. Penggunaan komersial / modifikasi / redistribusi diizinkan (Anda boleh mengganti "NewLife" dengan merek perusahaan Anda untuk penerapan privat). Sertifikat strong-name `newlife.snk` sudah terpasang bawaan.

> Jika proyek ini bermanfaat bagi Anda, silakan beri Star, bagikan kepada tim Anda, atau sampaikan saran perbaikan melalui Issue/PR.
