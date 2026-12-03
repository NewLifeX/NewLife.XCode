# NewLife.XCode - Veri Ara Yazılımı / Süper ORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ Bu çeviri, yapısı dahil olmak üzere güncelliğini yitirmiş olabilir; geçerli olan [İngilizce README](README.md) sürümüdür.

**NewLife.XCode**, “CRUD + uç performans + devasa veri” odaklı, yüksek performanslı bir .NET veri ara yazılımıdır. Çok katmanlı önbellekleme, otomatik modelleme/geçiş, parçalama, güçlü tipli sorgular ve veritabanları arası geçiş içerir. MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network sanal veritabanı / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner ve daha fazlasını destekler; MySQL ve PostgreSQL protokolüyle uyumlu motorlar (TiDB / Doris / StarRocks / openGauss / Redshift ve diğerleri) bu sağlayıcıları yeniden kullanır. Üretim dağıtımları tablo başına on milyarlarca satıra ulaşır ve sorgu aktarım hızı (önbellek stratejileriyle) milyarlarca QPS'ye çıkabilir.

Belgeler: https://newlifex.com/xcode   Topluluk QQ grupları: 1600800 / 1600838

**İçindekiler**: [Hızlı Başlangıç](#hızlı-başlangıç) · [Neden XCode](#neden-xcode) · [Temel Özellikler](#temel-özellikler) · [Ekosistem Haritası](#ekosistem-haritası) · [Belgeler](#belgeler) · [Katkıda Bulunma](#katkıda-bulunma) · [Ekip](#ekip) · [Lisans](#lisans)

## Desteklenen Veritabanları

XCode her veritabanına ayrı bir ADO.NET sürücü paketi üzerinden erişir. Veritabanınıza uygun paketi kurun; sürücü eksik olduğunda hata iletisi eklenecek paketin adını da söyler. **33 iletişim protokolü sağlayıcısı** yerleşiktir (ilişkisel, gömülü, zaman serisi, sütun tabanlı, belge, birleşik ve bulut veri depoları) ve toplam **55 veritabanını** kapsar: 33 özel sağlayıcı artı MySQL, PostgreSQL veya Prometheus sağlayıcısını yeniden kullanan **22 protokol uyumlu veritabanı**.

| Veritabanı | Sağlayıcı | NuGet sürücü paketi | Tür |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | İlişkisel |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | İlişkisel |
| PostgreSQL | `PostgreSQL` | `Npgsql` | İlişkisel |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | İlişkisel |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | Gömülü |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | İlişkisel |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | İlişkisel |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | İlişkisel |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | İlişkisel |
| Kingbase | `KingBase` | `Kdbndp` | İlişkisel |
| HighGo | `HighGo` | `Nhgdb` | İlişkisel |
| VastBase | `VastBase` | `Npgsql` | İlişkisel |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | İlişkisel |
| Hana | `Hana` | `Sap.Data.Hana` | Bellek içi |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | Çok modelli |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | Sütun tabanlı |
| Vertica | `Vertica` | `Vertica.Data` | Sütun tabanlı |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | Sütun tabanlı |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | Gömülü OLAP |
| Snowflake | `Snowflake` | `Snowflake.Data` | Bulut veri deposu |
| Teradata | `Teradata` | `Teradata.Client.Provider` | Bulut veri deposu |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | Bulut |
| TDengine | `TDengine` | NewLife.TDengine | Zaman serisi |
| InfluxDB | `InfluxDB` | Yerleşik | Zaman serisi |
| OpenTSDB | `OpenTSDB` | Yerleşik | Zaman serisi |
| IoTDB | `IoTDB` | Yerleşik | Zaman serisi |
| Prometheus | `Prometheus` | Yerleşik | Zaman serisi |
| MongoDB | `MongoDB` | `MongoDB.Driver` | Belge |
| Presto | `Presto` | `NewLife.Presto` | Birleşik |
| Trino | `Trino` | `NewLife.Presto` | Birleşik |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | Gömülü / ağ |
| SonnetDB | `SonnetDB` | `SonnetDB` | Gömülü / uzak |
| Network | `Network` | Yerleşik | Sanal |

Protokol uyumlu veritabanları yeni bir sağlayıcı gerektirmez; bağlantı dizesindeki sağlayıcı adı yerleşik takma adı seçer:

| Veritabanı | Yeniden kullanılan sağlayıcı | Bağlantı sağlayıcı takma adı |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (MySQL modu) | `MySql` | `oceanbase` |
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

Aynı katalog çalışma zamanında `DatabaseProducts.All` üzerinden kullanılabilir; `DatabaseProducts.ProtocolCount` ve `DatabaseProducts.Count` iki toplamı döndürür. Access ve SqlCe sağlayıcıları korunmuştur ancak devre dışıdır. Desteklenen motorların, ADO.NET sürücülerinin ve yetenek sınırlarının tam listesi [veritabanı destek matrisinde](Doc/数据库支持矩阵.md) yer alır.

## Hızlı Başlangıç

### Kurulum

NuGet başvurusu (herhangi bir proje):

```
dotnet add package NewLife.XCode
```

Veya şablon iskeletini kullanın:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> Güçlü ad sertifikası yerleşiktir (newlife.snk); kurumsal bir çerçeve için yeniden derleyebilirsiniz.

### Modeli tanımlama (db.xml)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Tables Version="1.0" Output="MyEntity" NameSpace="Model" BaseClass="Entity" ConnName="DB">
  <Table Name="UserInfo" Description="Kullanıcı bilgileri">
    <Columns>
      <Column Name="Id" DataType="Int32" Identity="True" PrimaryKey="True" Description="Üye kimliği" />
      <Column Name="UserName" DataType="String" Nullable="False" Description="Üye adı" />
      <Column Name="Password" DataType="String" Nullable="False" Description="Üye parolası" />
      <Column Name="Age" DataType="Int32" Description="Üye yaşı" />
    </Columns>
  </Table>
</Tables>
```

### Varlık sınıflarını oluşturma

- xcodetool.exe dosyasını dizine indirip çift tıklayın veya şunu çalıştırın: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- Üretilenler: 用户信息.cs (veri sınıfı, üzerine yazılır) + 用户信息.Biz.cs (iş sınıfı, üzerine yazılmaz).

### CRUD

```csharp
using XCode;

var user = new UserInfo { UserName = "Ahmet Yılmaz", Password = "123456", Age = 18 };
user.Insert();
Console.WriteLine("Yeni kayıt eklendi, kullanıcı kimliği: " + user.Id);

var u2 = UserInfo.FindById(user.Id);
u2.Age = 19;
u2.Update();

var list = UserInfo.FindAll(UserInfo._.Age > 10 & UserInfo._.UserName == "Ahmet Yılmaz");
UserInfo.FindById(user.Id)?.Delete();
```

> Önbellek kullanırken: 1000'den az varlık → tam tablo önbelleği; aksi halde normal sorgular / tek nesne önbelleği kullanın.

## Neden XCode

- **Yerli ve özgün**: tamamen Çin'de geliştirilmiştir, üçüncü taraf bileşen içermez, kendi denetimimizdedir ve uzun vadeli bakım garantisiyle desteklenir.
- **Basitlik**: iş senaryolarının %90'ı yalnızca tek tablo varlık işlemleri gerektirir; elle SQL yazmak gerekmez.
- **Dapper uyumlu**: rastgele SQL sorgularını çalıştırıp herhangi bir varlık modeline eşler; önbellekleme, okuma/yazma ayrımı ve izleme ekleyerek Dapper kullanımıyla tam uyumludur.
- **Uç performans**: çekirdek yolda çok katmanlı önbellek + toplu iyileştirme + bellek içi birleştirmeler; sorgu hızı ham SQL'in çok üzerine çıkabilir.
- **Devasa veri**: yerleşik sayfalama ve parçalama stratejileri; üretim projeleri tablo başına on milyarlarca satıra ulaşır; sayfalama algoritmaları birçok veritabanına uyum sağlar.
- **Kararlı ve olgun**: 20 yılı aşkın evrim ve geniş üretim doğrulaması; eski .NET Framework sürümleriyle (net45'ten itibaren) uyumluluğu korur.
- **Otomatik geçiş**: model/varlık şemadır; yeni alanlar dağıtım sırasında otomatik eşitlenir, ek SQL betiği gerekmez.
- **Dağıtık evrim**: sorunsuz bölme ve ölçekleme için yerleşik tablo düzeyi / zaman / birincil anahtar parçalama stratejileri.
- **Takılabilir**: DAL soyutlaması + ayrılmış sağlayıcılar; özel veritabanı bağdaştırıcıları desteklenir.

## Temel Özellikler

<details>
<summary><b>Modelleme ve Kod Üretimi</b> (5)</summary>

| Özellik | Öne Çıkan Özellikler |
| --- | --- |
| XML modeli (Tables/Columns/Indexes) | Model tek doğruluk kaynağıdır; öznitelikler dizinleri, benzersiz kısıtları, varsayılan değerleri, açıklamaları ve genişletilmiş özellikleri kapsar. |
| Kod üretici | `xcodetool` (genel araç / exe) veya VS T4 şablonu, XML modelini varlık sınıflarına dönüştürür. |
| Veri sınıfı (`.cs`) | Her üretimde üzerine yazılır; alanları ve temel sorguları barındırır. |
| İş sınıfı (`.Biz.cs`) | İlk üretimden sonra üzerine yazılmaz; özel mantık buraya yazılır. |
| Otomatik üretilen yöntemler | Dizinler ve sütunlar `FindByXxx` / `Search` yardımcı yöntemlerini ve şablonlarını otomatik üretir. |

</details>

<details>
<summary><b>Varlık Çalışma Zamanı ve DAL</b> (7)</summary>

| Bileşen | Sorumluluk |
| --- | --- |
| `IEntity` / `Entity` | Alanları, doğrulamayı ve yaşam döngüsünü kapsayan zengin etki alanı modeli. |
| `IEntityOperate` | Statik işlem giriş noktası (Find / FindAll / Query vb.). |
| `EntityFactory` | Varlık meta verisi önbelleği fabrikası. |
| `EntitySession` (`Meta.Session`) | Bir varlığın belirli bir bağlantı/tablo üzerindeki bağlamı; oturum düzeyinde önbellek/istatistik. |
| `Meta` | Varlık statik bağlamı (tablo şeması, alanlar, önbellekler, parçalama ilkesi vb.). |
| `DAL` / `IDatabase` / `IDbSession` | Birleşik veritabanı erişimi ve meta veri işlemleri. |
| `CheckTables()` | Başlangıçta/ilk erişimde şemayı denetler ve eşitler; gerektiğinde eşzamansız veya eşzamanlı çalışır. |

</details>

<details>
<summary><b>Sorgu DSL'i</b> (8)</summary>

| Yetenek | Öne Çıkan Özellikler |
| --- | --- |
| `IQueryable<T>` LINQ (v12.0) | `Entity<T>.Query` bir `IQueryable<T>` döndürür ve `Where/OrderBy/Skip/Take/Count/First/ToList` gibi standart LINQ işlemlerini destekler. |
| `DAL.Select<T>()` akıcı sorgular (v12.1) | `DAL.Select<T>()` geçerli bağlantıya bağlı bir `IQueryable<T>` döndürür; tam zincirleme akıcı çağrıları destekler: `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| Gezinti özellikleri (v12.1) | `HasOne`/`HasMany` Fluent API'si gezinti ilişkilerini yapılandırır; `Include` yolları kurar ve toplu yükler; `SelectBuilder` gezinti ilişkileri üzerinden JOIN destekler. |
| `WhereIf` satır içi koşullar | `Query.WhereIf(condition, predicate)` ve `FindAllWhereIf` dinamik filtrelemeyi etkinleştirir. |
| `WhereExpression` | Zincirlenebilir `&` / `\|` / `Contains` / `Between` / `Like` ifade bileşimi. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | Sorgu giriş noktaları; sayfalama `PageFindAll` içine yerleştirilmiştir. |
| `Pager` / `PageParameter` | Sayfalamayı, sıralamayı, `TotalCount` istatistiklerini ve veri kapsamı uzantılarını taşır. |
| Pencere işlevleri (v12.0) | `SelectBuilder.Window` + `WindowFunction`, ROW_NUMBER/RANK/DENSE_RANK ve toplam pencere işlevlerini destekler. |

</details>

<details>
<summary><b>Çok Katmanlı Önbellek Sistemi</b> (6)</summary>

Okuma ağırlıklı, yazma hafif iş yükleri için tasarlanmıştır:

| Önbellek | Öne Çıkan Özellikler |
| --- | --- |
| `Meta.Count` | Hızlı satır sayısı önbelleği (>1000'de sistem dizinlerini kullanır; SQLite, Max(identity) artı eşzamansız tam telafi kullanır). |
| `EntityCache` (`Meta.Cache.Entities`) | Tam tablo önbelleği (1000 satırın altındaki küçük tablolar için önerilir; 10000 satırın üzerinde yasaktır). |
| `SingleCache` (`Meta.SingleCache[key]`) | Birincil/alternatif anahtara göre sözlük düzeyinde tek nesne önbelleği; kullanıcılar gibi sık nokta aramaları için uygundur. |
| Sona erme ilkesi | Varsayılan 60 sn. Süresi dolmuş okumalar eski veriyi hemen döndürür + eşzamansız yeniler. Yazmalar önbellekleri anında geçersiz kılar/günceller. |
| İşlem farkındalığı | Bir işlem içinde değişiklikler birikir; commit/rollback sonrasında önbellekler topluca temizlenir veya geri alınır. |
| İkincil önbellek (v12.0) | `CacheInvalidator.Provider` Redis'i devreye alır ve sürüm mekanizmasıyla süreçler arası varlık önbelleği geçersiz kılmayı koordine eder. |

</details>

<details>
<summary><b>Tersine Mühendislik ve Geçiş</b> (3)</summary>

| Yetenek | Öne Çıkan Özellikler |
| --- | --- |
| Şema tersine mühendisliği | Varlıklardan tablo şemalarını ve dizinleri tersine oluşturur/değiştirir ve bunları otomatik olarak tutarlı tutar. |
| Varlık başına geçiş ilkesi | Tablo düzeyindeki `Migration` yapılandırması (model `Table` özniteliği / `[BindTable]` / `TableItem` başlangıç geçersiz kılması) varlık başına tersine mühendislik stratejisini denetler (Off / ReadOnly / On / Full). |
| Model çıkarımı ve veritabanları arası geçiş | Herhangi bir veritabanından model çıkarımı + veritabanları arası veri geçişi desteği (DataMigration yardımcı aracıyla). |

</details>

<details>
<summary><b>Parçalama (ShardPolicy)</b> (3)</summary>

| Yetenek | Öne Çıkan Özellikler |
| --- | --- |
| `ShardPolicy` soyutlaması | Örnek `TimeShardPolicy`: tarihe göre Table_yyyyMMdd biçiminde tablo adı. |
| Saydam yönlendirme | İş kodu yine Find / Insert / Update çağırır; gerçek tablo adıyla ilgilenmez. |
| Özel stratejiler | Birincil anahtar karma / zaman / aralık stratejileri özelleştirilebilir. |

</details>

<details>
<summary><b>İşlemler ve Önbellek Tutarlılığı</b> (3)</summary>

| Senaryo | Öne Çıkan Özellikler |
| --- | --- |
| İşlem dışı yazmalar | Yazmalar ilgili önbellekleri hemen sona erdirir ve eşzamansız olarak yeniden oluşturur; bu sırada okuma/yazma tutarlılığı için bellek içi nesneleri doğrudan güncellemeye çalışır. |
| Commit | Bir işlem içinde tam tablo önbellekleri temizlenmez; yalnızca isabet eden nesneler yerel olarak değiştirilir; commit sonrasında topluca temizlenir veya yenilenir. |
| Rollback | Geri alma sırasında işlem içinde yapılan değişiklikler geri alınır. |

</details>

<details>
<summary><b>Performans İyileştirmeleri</b> (6)</summary>

| Teknik | Öne Çıkan Özellikler |
| --- | --- |
| Çok katmanlı önbellek | Sıcak sorguları veritabanından uzak tutar. |
| Toplu yazma | Çok alanlı ve çok kayıtlı işlemleri birleştirir (dahili iyileştirme). |
| Sayfalama algoritmaları | Veritabanına/sürüme göre en uygun stratejiyi seçer. |
| Tembel/eşzamansız | Satır sayıları, model denetimleri ve önbellek yenilemeleri eşzamansız çalışabilir. |
| Yansıma önbelleği / temsilci hızlandırma | Varlık özellik erişimcilerini önceden ısıtır. |
| Bellek içi ilişkilendirme | Önce ana tabloyu önbelleğe alır, ardından bellekte “sözde birleştirmeler” yapar. |

</details>

<details>
<summary><b>Veri Kapsamı ve Çok Kiracılılık</b> (5)</summary>

| Yetenek | Öne Çıkan Özellikler |
| --- | --- |
| Veri kapsamı | Beş kapsamı destekleyen satır düzeyinde veri erişim denetimi: “Tümü / Departman ve alt departmanlar / Departman / Yalnızca kendi / Özel”. |
| Kapsam bağlama | `DataScopeContext` + `DataScopeFilter` sorgu filtrelerini uygular, eklemede varsayılan sahipliği belirler, güncelleme/silmede doğrulama yapar; `DataScopeInterceptor` uyumluluk takma adı filtre hattına eşlenir. |
| Varlık katılımı | Varlıklar `IUserScope` / `IDepartmentScope` / `IDataScope` uygular; departman yöneticileri görünür kapsama otomatik olarak dahil edilir ve kişinin kendi verisine her zaman erişilebilir. |
| Çok kiracılılık | Bir varlık `ITenantScope` uyguladığında `TenantFilter` sorgulara kiracı filtreleri ekler, yazmalarda kiracı tanımlayıcısını doğrular/doldurur ve toplu ile koşullu yazmaları kapsar; önbellek okumaları filtreleri atlar; `TenantInterceptor` uyumluluk takma adı filtre hattına eşlenir ve EntityBuilder, `TenantId` sütunu içeren iş sınıfları için `ITenantScope`'u otomatik olarak uygular. |
| Ayrıntılar | Ayrıntılar için `Doc/实体过滤器（IEntityFilter）.md`, `Doc/插件化架构.md`, `Doc/数据权限.md` ve `Doc/权限管理.md` dosyalarına bakın. |

</details>

<details>
<summary><b>Çoklu Veritabanı Yapılandırması</b> (4)</summary>

| Yetenek | Öne Çıkan Özellikler |
| --- | --- |
| Varsayılan olarak SQLite | Geliştirme için varsayılan SQLite'tır (sıfır yapılandırma). |
| Bağlantı ayarları | Dağıtımda `XCode_{ConnName}` ayarını yapılandırma dosyasında veya ortam değişkenlerinde tanımlayın. |
| Sağlayıcı tanımlayıcısı | Bağlantı dizesi sağlayıcı tanımlayıcısını içermelidir (örnek: `provider=MySql;server=...;user=...;******;database=...;`). |
| Birden çok bağlantı | Birden çok veritabanı bağlantı adı (ConnName) aynı süreçte birlikte kullanılabilir. |

</details>

### Kullanım örnekleri

#### Dinamik koşullar ve sayfalama

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### Belirli alanları güncelleme (önbelleği atlar; düzenli kullanım için önerilmez)

```csharp
UserInfo.Update(UserInfo._.UserName == "Mehmet Demir" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### Özel sıralama ve sütun projeksiyonu

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### Dizinler ve üretilen yöntemler

Modele dizin ekleyin:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

Yeniden üretimden sonra `FindByUserName` ile birleşik koşul yardımcı yöntemleri / Search şablonları otomatik olarak oluşur.

Varlık önbelleği stratejisi: `Meta.Session.Count < 1000` iken bellek içi koleksiyon araması kullanın; aksi halde veritabanına veya tek nesne önbelleğine gidin.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### Parçalama örneği

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // özelleştirilebilir veritabanı adı ilkesi
    TablePolicy = "{0}_{1:yyyyMMdd}", // tablo adı şablonu
    Step = TimeSpan.FromDays(1)
};
```

Insert / Query gibi diğer tüm kodlar değişmeden kalır ve otomatik olarak ilgili tarih tablosuna yönlendirilir.

#### Orijinal örnekler (korunmuştur)

<details>
<summary><b>Orijinal CRUD ve karmaşık sorgu örnekleri</b></summary>

##### Oluşturma, okuma, güncelleme, silme

```csharp
var user = new UserInfo();
user.UserName = "Ahmet Yılmaz";
user.Password = "123456";
user.Age = 18;
user.Insert();
Console.WriteLine("Yeni kayıt eklendi, kullanıcı kimliği: " + user.Id);

var u = UserInfo.FindById(1);
u.UserName = "Ahmet Yılmaz";
u.Password = "123456";
u.Age = 19;
u.Update();

u = UserInfo.FindById(1);
Console.WriteLine($"Kullanıcı kimliği={u.Id}, yaş şu şekilde güncellendi: {u.Age}");
```

##### Karmaşık sorgu

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Ahmet Yılmaz" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### Kıyaslamalar

| Yetenek | Ölçüm (tipik ortam) | Notlar |
| ---- | ---------------- | ---- |
| Tek makinede Insert | ~890 bin TPS'ye kadar | toplu / önbellek + SQLite / RAM disk kombinasyon testleri |
| Tek makinede sorgu | ~1,8 milyar QPS'ye kadar | küçük tablolar + varlık önbelleği / tek nesne önbelleği senaryoları |
| Tablo başına veri hacmi | üretimde on milyarlar | sayfalama + parçalama stratejileri |

> Gerçek performans veritabanı türüne / donanıma / parçalama stratejisine / önbellek isabet oranına bağlıdır.

### SSS

- İlk Count neden hızlı? `Meta.Count` sistem dizinlerini kullanır; SQLite önce identity maksimumunu alıp ardından eşzamansız olarak inceltebilir.
- Güncellemeden sonra önbellek ne kadar sürede tutarlı olur? Geçerli süreçteki yazmalar hemen yansır; süreçler arasında önbellek sona ermesini bekleyin veya etkin geçersiz kılma stratejisi kullanın.
- Otomatik geçiş devre dışı bırakılabilir mi? `Migration=Off` ayarlayın (genel veya tablo başına) ya da gerektiğinde ReadOnly/On/Full kullanın.
- Karmaşık çok tablolu sorgular? Birden çok tek tablo sorgusu + bellek içi ilişkilendirme önerilir (önbellek isabetleriyle daha hızlı ve daha net yapı).

## Ekosistem Haritası

NewLife, bağımsız olarak sürümlenen açık kaynak projelerden oluşan katmanlı bir ekosistemdir. Aşağıdaki harita her NewLife deposunda birebir paylaşılır; her proje kendi deposuna ve birincil NuGet paketine bağlantı verir.

| Proje | Ne yapar | İndirmeler |
| --- | --- | --- |
| **Temel** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Günlük kaydı, yapılandırma, önbellek, ağ, serileştirme, zamanlama ve APM izleme. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Veri ara yazılımı: on milyarlar ölçeğinde tek tablolar, otomatik parçalama, okuma-yazma ayrımı, 10'dan fazla veritabanı. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Yüksek performanslı ağ kitaplığı: tek makinede 1,77M pps / 14,5 Gbps (TCP 1KB, 2026-10), 4M uzun ömürlü TCP bağlantısı. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | İstemci/sunucu uygulamaları ve IoT cihazları için protokol iletişimi ve RPC çerçevesi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | .NET uygulamalarını işletim sistemi artalan süreçleri olarak yükler: Windows hizmetleri ve Linux systemd. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Konsol, web, API, hizmet, veri ve IoT projeleri için `dotnet new` proje şablonları. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Veri ve Mesajlaşma** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Mikrosaniye gecikmeli, saniyede milyonlarca işlem ve yerleşik ileti kuyrukları sunan Redis istemcisi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Apache RocketMQ ve Alibaba Cloud Message Queue için tamamen yönetilen RocketMQ istemcisi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Alibaba Cloud IoT bağlantısı dahil MQTT istemcisi ve sunucusu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | C# ile karma veritabanı: gömülü veya ağ üzerinden, ilişkisel, zaman serisi, ileti kuyruğu ve KV bir arada. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | NewLife veri yığını üzerine kurulu MySql sürücüsü ve yardımcı katmanı. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | REST, WebSocket ve yerel RPC aktarımları sunan, yerel bağımlılığı olmayan tamamen yönetilen TDengine ADO.NET sürücüsü. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Üçüncü taraf bağımlılığı olmayan saf C# Presto/Trino ADO.NET sürücüsü ve XCode ORM entegrasyonu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web ve Dağıtık** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Hızlı yönetim platformu çerçevesi: izinler, SSO, OAuth sunucusu ve CRUD iskeleti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Cube için ayrıştırılmış ön uç örneği: Swagger'lı WebAPI arka ucu ile React, Vue ve Blazor istemcileri. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Dağıtık hizmet platformu: düğüm yönetimi, APM, yapılandırma merkezi, kayıt defteri ve sürüm merkezi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Parçalama, yeniden deneme ve geri doldurma ile dağıtık görev ve gerçek zamanlı veri zamanlama platformu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **Yapay Zeka ve Görü** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | 46 LLM sağlayıcısı için birleşik istemci ve kullanıma hazır bir web sohbet uygulaması olan ChatAI. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Tamamen yönetilen görüntüleme temeli: piksel modeli, kodek sözleşmeleri, çizim ve meta veriler, sıfır yerel bağımlılıkla. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Görü algoritmaları: NewLife.Imaging üzerinde OCR, barkodlar, nesne algılama ve yüz tanıma. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | .NET için tablosal makine öğrenmesi: veritabanı tablolarını ve Excel sayfalarını dağıtılabilir tahmin ve sınıflandırma modellerine dönüştürün. | — |
| **Endüstriyel ve IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Protokol sözleşmelerini ve cihaz soyutlamalarını tanımlayan IoT standart kitaplığı. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | NewLife.IoT üzerinde Modbus TCP/RTU/ASCII uygulaması. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | NewLife.IoT üzerinde Siemens PLC protokolü. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | NewLife.IoT üzerinde Omron PLC protokolü. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | NewLife.IoT üzerinde Mitsubishi Melsec PLC protokolü. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Modbus TCP üzerine kurulu Schneider PLC iletişim sürücüsü. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Endüstriyel veri erişimi için OPC istemcisi. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet bina otomasyonu protokol yığını. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Uzun menzilli IoT bağlantısı için LoRaWAN düşük güçlü geniş alan protokolü. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Ağ geçidi ve cihaz yönetimi sunan hafif açık kaynak IoT platformu. | — |
| **Araç Telematiği** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | JT/T 808 araç konumlandırma protokolü: 70'ten fazla ileti gövdesi, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Ulaştırma yetkilileri için JT/T 809 platformlar arası protokol. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078 araç içi video: RTP ayrıştırma, FLV/fMP4 yeniden çoğullama ve canlı akış. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Alan Bileşenleri** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Excel, Word, PPT, PDF ve 15'ten fazla belge biçimi için tek paket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Platformlar arası ses: kodekler, aygıt G/Ç, DSP, kapsayıcılar ve akış. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Video kodekleri, kapsayıcı biçimleri, çerçeve işleme ve akış. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Geokodlama ve koordinat dönüşümü ile Baidu, AMap, Tencent ve Tianditu üzerinde birleşik arabirim. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Çevrimdışı bellek eşlemeli veritabanı ve çevrimiçi API yedeği ile IPv4 coğrafi konumlandırma. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Yerleşik yıllık veriler ve ay festivali desteğiyle tamamen çevrimdışı çalışan Çin tatilleri ve telafi iş günleri tanımlama kitaplığı. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Araçlar ve Ürünler** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Geliştirici araç kutusu: ağ, seri bağlantı noktası, şifreleme, regex, Modbus ve MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Birim testi uzantıları: test temel sınıfları, veri odaklı testler ve bağımlılık enjeksiyonu yardımcıları. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Kendi barındırılan Git kaynak kodu yönetim sistemi. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Daha eski bir ana bilgisayardan başlatıldığında eşleşen .NET çalışma zamanını otomatik olarak yükler. | — |

> Rozetler her projenin birincil paketini gösterir; tema, uzantı ve uydu paketleri ilgili NuGet sayfalarında listelenir. Burada listelenmeyen 30'dan fazla paket (FTP, Office uzantıları, protokol sürücüleri ve daha fazlası) [NewLifeX kuruluşunda](https://github.com/NewLifeX) ve [newlifex.com](https://newlifex.com) adresinde mevcuttur.

## Belgeler

- [XCode belge gezintisi](Doc/XCode文档导航.md): modüllere göre gruplanmış tam belge dizini
- [XCode kullanım kılavuzu](Doc/XCode使用手册.md): uçtan uca kullanım anlatımı
- [Mimari tasarım](Doc/架构设计.md): katmanlama, bileşenler ve temel tasarım kararları
- [Çok dilli yerelleştirme](Doc/多语言本地化.md): ileti modeli, dil tabloları ve çalışma zamanı geçersiz kılmaları
- Çevrimiçi belgeler: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): sürüm geçmişi

## Katkıda Bulunma

### Derleme ve test

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- `XUnitTest.XCode` altına test durumları ekleyin; performansla ilgili öneriler kıyaslama veya açıklama içermelidir.
- Depo kurallarına uyun (güçlü adlandırma, çoklu TFM, XML açıklamaları, koşullu derleme).
- Genel API değişiklikleri bir geçiş stratejisi gerektirir (Obsolete → kaldırma).

### Sürüm

`v` önekli bir etiket (örneğin `v2026.1018`) göndererek `.github/workflows/publish.yml` iş akışını tetikleyin. İş akışı XCode, XCodeTool ve sağlayıcı paketlerini (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`, `XCode.SonnetDB`) paketler ve NuGet.org ile GitHub Packages'a gönderir.

### Geri bildirim

- Issue / PR'lar memnuniyetle karşılanır: performans iyileştirmesi / yeni veritabanı sağlayıcıları / belge iyileştirmeleri.
- Göndermeden önce `dotnet build` ve ilgili birim testlerinin geçtiğinden emin olun; kod stili ve commit iletileri için depo kurallarına uyun.
- Hataları ve önerileri [Issue](https://github.com/NewLifeX/NewLife.XCode/issues) üzerinden bildirin; Star ve PR'lar memnuniyetle karşılanır.

## Ekip

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

2002 yılında kurulan NewLife ekibi, yirmi yılı aşkın süredir .NET ve IoT ekosistemi üzerinde çalışıyor, yaklaşık 100 açık kaynak projeyi (bunlardan 44'ü bu haritanın çekirdeğindedir) sürdürüyor ve enerji, lojistik, sağlık, endüstriyel kontrol ile internet sektörlerine yazılım ve donanım entegre çözümler sunuyor. “Öğrenmenin kıdemi olmaz — ustalık saygı kazandırır” sözüyle yaşıyoruz.

Açık kaynak bileşenleri NuGet'ten <!--nuget-total:start-->6.48M<!--nuget-total:end--> kez indirildi (ekosistem genelinde, 2026-10 itibarıyla).

Web sitesi: https://newlifex.com · Açık kaynak kuruluşu: https://github.com/NewLifeX

<details>
<summary>WeChat Resmi Hesabı: 智能大石头 (takip etmek için tarayın)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lisans

MIT, tamamen açık. Ticari kullanım / değiştirme / yeniden dağıtma serbesttir (“NewLife” adını özel dağıtımlar için kurumunuzun markasıyla değiştirebilirsiniz). `newlife.snk` güçlü ad sertifikası yerleşiktir.

> Bu proje size yardımcı oluyorsa lütfen Star verin, ekibinizle paylaşın veya Issue/PR yoluyla iyileştirme önerileri gönderin.
