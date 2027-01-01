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

## Ekosistem Haritası

NewLife ekosistemi bağımlılıklara göre katmanlanır; her proje bağımsız sürümlenir ve bağımsız olarak yayımlanır. Aşağıdaki harita tüm NewLife depolarında birebir aynıdır; her proje kendi kod deposuna ve ilgili NuGet paketine bağlantı verir.

| Proje | Ne yapar | İndirmeler |
| --- | --- | --- |
| **Temel Altyapı** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | NewLife ekosisteminin temel çekirdek kitaplığı: günlük kaydı, yapılandırma, önbellek, ağ, serileştirme, zamanlama ve APM izlemeyi tek çatı altında sunar; yüksek performansı düşük bellek ayırmayla birleştirir. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Yüksek performanslı .NET veri ara yazılımı: çok katmanlı önbellek, otomatik tablo ve veritabanı bölümleme ile tür güvenli sorgularla on milyarlarca satırlık tek tabloları destekler, onlarca veritabanıyla uyumludur. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Yüksek performanslı .NET ağ iletişim kitaplığı: TCP/UDP ve SRMP protokollerini destekler; tek makinede 1,77 milyon pps ve 4 milyon uzun ömürlü bağlantı ölçülmüştür. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Birleşik .NET uzak iletişim çerçevesi: SRMP, HTTP ve WebSocket üzerinden RPC, akışlı gönderim, cihaz komutu dağıtımı ve otomatik güncelleme sunar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Uzun süre çalışan .NET uygulamaları için platformlar arası hizmet çerçevesi: uygulamayı sistem hizmeti olarak kurar; başlatma/durdurma, izleme, yeniden başlatma ve kendi kendini onarmayı tek çatı altında sağlar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | NewLife projeleri için dotnet new şablonları: yönetim arka uçları, WebApi, veri katmanı, arka plan görevleri, sistem artalan süreçleri ve ağ hizmetlerini kapsar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Veri Depolama ve Mesajlaşma** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Yüksek performanslı .NET Redis istemcisi: mikrosaniye düzeyinde gecikme, yerleşik bağlantı havuzu ve ileti kuyrukları sunar; Alibaba Cloud, Tencent Cloud ve Huawei Cloud Redis ile uyumludur. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Tamamen yönetilen .NET RocketMQ istemcisi: Remoting ve gRPC olmak üzere iki protokolle bağlanır, üçüncü taraf bağımlılığı yoktur; Apache RocketMQ ve çeşitli bulut ileti kuyruklarıyla uyumludur. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Üçüncü taraf bağımlılığı olmayan MQTT protokolü uygulaması: aynı pakette istemci ve Broker sunar, 3.1'den 5.0'a kadar sürümleri kapsar; yerleşik kümeleme, köprüleme ve kural motoru içerir. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Saf C# karma veritabanı: hem gömülü hem ağ üzerinden çalışır; tek motorda ilişkisel, zaman serisi, ileti kuyruğu ve anahtar-değer depolamayı birleştirir, klasörü kopyalayarak yedek alıp taşıyabilirsiniz. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Saf C# ile yazılmış, üçüncü taraf bağımlılığı olmayan MySQL ADO.NET sürücüsü: pipeline tabanlı toplu yazma ve uçtan uca zaman uyumsuz işlemlerle verimi artırır; XCode ve EF desteği sunar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Saf C# TDengine ADO.NET sürücüsü: adrese göre REST, WebSocket veya yerel RPC'yi otomatik seçer; ilk ikisi için makinede yerel dinamik kitaplık gerekmez. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Saf C# ile yazılmış, üçüncü taraf bağımlılığı olmayan ADO.NET sürücüsü: tek paket PrestoDB ve Trino ile uyumludur; XCode ile öncelikli olarak uyumludur, salt okunur EF Core/EF6 desteği sunar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web ve Dağıtık** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | .NET için hızlı yönetim arka ucu geliştirme altyapısı: bir varlığı tanımladığınız anda kullanıcı izinleri ve standart API'lerle yönetim arka ucunuz hazır olur; SSO, OAuth sunucusu ve çok kiracılı yapı yerleşiktir. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Cube için Vue 3 + Element Plus ön yüz teması: arka uçta denetleyici ve alan meta verilerini tanımladığınızda kullanılabilir CRUD sayfaları hemen oluşur; kısmi geçersiz kılmayı ve mikro ön yüz birleştirmeyi destekler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Cube için React 19 + Ant Design 6 ön yüz teması: arka uçtaki alan meta verilerine göre liste ve formlar üretir; NewLife.Cube ile birlikte paketi eklediğinizde eksiksiz bir yönetim arka ucu elde edersiniz. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Dağıtık uygulamaların hizmet kaydı ve keşfi, yapılandırma, izleme, yayınlama ve ağ geçidi işlerini tek platformda toplar; uygulamaya iki satır kod eklemek, düğüme bir ajan kurmak yeterlidir. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Saf .NET dağıtık görev zamanlama ve gerçek zamanlı veri hesaplama platformu: büyük görevleri paralel parçalara böler, hataları otomatik yeniden dener; sizin tek yapmanız gereken bir Handler yazmaktır. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **Yapay Zeka, Arayüz ve Görü** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | .NET için açık kaynak AI temel kitaplığı: birleşik IChatClient arabirimiyle 47 model sağlayıcısına bağlanır; işlev çağırma, MCP, çok modlu ve çok ajanlı yetenekler sunar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | NewLife.AI tabanlı açık kaynak standart web sohbet sistemi ve AI ağ geçidi: çok modelli sohbet, beceri ve kullanım yönetimi sunar; bağımsız olarak dağıtılabilir veya ASP.NET Core içine gömülebilir. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Tamamen yönetilen .NET görüntü temel kitaplığı: sistem grafik bileşenlerine ihtiyaç duymadan çok biçimli kodlama/kod çözme, piksel işleme ve 2D oluşturma yapar; NativeAOT desteği sunar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Endüstriyel kontrol HMI uygulamaları, izleme panelleri ve yerli bilişim ofis çözümleri için platformlar arası arayüz çerçevesi: arayüz ağacı, yerleşim, stil ve giriş yönlendirmesini tamamen yönetilen biçimde sunar; yerel köprülemeyi önceler, gerektiğinde kendi çizimine düşer. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | .NET için görüntü anlama kitaplığı: pikselleri aranabilir ve karar vermeye elverişli metin, barkod, nesne ve yüz sonuçlarına dönüştürür; tanıma motoru değiştirilebilir. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | .NET için tablosal ve akış verileri üzerinde makine öğrenmesi kitaplığı: veri alma, eğitme, kaydetme ve tahmin olmak üzere dört adımda iş tablolarını dağıtılabilir modellere dönüştürür; ONNX ile dışarıda eğitilmiş modelleri yeniden kullanır. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Endüstriyel ve IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Nesnelerin İnterneti standart kitaplığı: birleşik sürücü arabirimlerini, cihaz modellerini ve aktarım sözleşmelerini tanımlar; IoT platformunu donanım sürücülerinden ayırır ve seri port, TCP, HTTP gibi ortak sürücüler sunar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Endüstriyel saha Modbus protokol kitaplığı: hem master hem slave tarafı hazırdır; 19 işlev kodunu ve TCP/UDP/RTU/ASCII aktarımlarını kapsar, ardışık adresleri birleştirip toplu okumayı destekler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Siemens S7 protokol kitaplığı: S7-200'den S7-1500'e kadar serilere tamamen yönetilen erişim sağlar; DB ve giriş/çıkış alanlarında okuma-yazmayı destekler, yerleşik PLC emülatörü içerir ve standart IoT sürücüsü olarak kullanılabilir. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Omron PLC protokol kitaplığı: FINS/TCP, FINS/UDP ve HostLink ile ağ ve seri port modellerini kapsar; üçüncü taraf bağımlılığı olmadan bellek alanı okuma-yazma ve cihaz izleme sağlar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Mitsubishi PLC iletişim kitaplığı: seri FxLinks ile MC ve SLMP Ethernet çerçeveleri üzerinden FX, Q, iQ-R gibi serileri kapsar; tamamen yönetilen biçimde çalışır ve ticari lisanslı kitaplıklara ihtiyaç duymaz. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Schneider PLC iletişim sürücüsü: Modbus TCP üzerinden %MW, %M, %I, %QW gibi yerel adresleri çözümler; etiket tabanlı okuma-yazma ve otomatik tür dönüşümüyle protokol ayrıntılarını gizler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | OPC UA ve OPC DA protokol sürücüsü: iki tür OPC sunucusunu birleşik IoT nokta okuma-yazma arabirimine dönüştürür; kalite kodu ve zaman damgası içeren sonuçlar döndürür; süreç denetimi ve üretim verisi toplamaya yöneliktir. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet/IP bina otomasyonu protokol yığını: cihaz keşfi, özellik okuma-yazma, COV değişiklik aboneliği ve alarm işlemeyi tamamen yönetilen biçimde uygular; hem istemci hem sunucu içerir ve IoT platformu sürücüsü olarak kullanılabilir. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | LoRaWAN ağ ve uygulama sunucusu tam yığını: saf C# ile yazılmıştır; Semtech ağ geçitlerine bağlanır, OTAA/ABP katılımını, Class A/C aşağı yönlü zamanlamasını ve veri kalıcılığını üstlenir. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Hafif bir nesnelerin İnterneti platformu ve uç ağ geçidi: güney yönünde, cihaz tarafında NewLife.IoT sürücüleriyle veri toplar; kuzey yönünde, üst katmana HTTP/MQTT üzerinden raporlar ve denetim komutları gönderir; kendi platformunuzu kurarken başlangıç iskeleti olarak kullanılabilir. | — |
| **Araç Telematiği** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | JT/T 808 araç konumlandırma ve izleme için uçtan uca çözüm: 2011/2013/2019 sürümlerinin üçünü ve 70'ten fazla ileti gövdesini kapsar; TCP ağ geçidi, web yönetimi ve tüketici hizmetleriyle birlikte gelir. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | JT/T 809 standartlarına dayalı platformlar arası bağlantı protokolü: üst ve alt düzey ulaştırma denetim platformları için istemci ve sunucu sağlar; bağlantı şifrelemeyi destekler ve 2011/2013/2019 iş iletilerinin üç sürümünü kapsar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078 araç içi video protokolü: RTP'yi çözümleyip FLV/fMP4'e yeniden sarar; TCP/UDP bağlantısı, HTTP/WebSocket canlı yayını ve kayıt oynatmayı sunar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Alan Bileşenleri** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | .NET için açık kaynak ofis belgesi kitaplığı: dış bağımlılık olmadan Excel, Word, PPT, PDF ve benzeri biçimleri tek çatı altında okur ve yazar; AI ile düzenleme için yapı anlık görüntüsü ve çapa tabanlı yamalar sunar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | .NET için platformlar arası ses işleme kitaplığı: kodlama/kod çözmeyi, DSP'yi, ses ön işlemeyi ve kapsayıcı okuma-yazmayı öncelikle tamamen yönetilen biçimde uygular; sinyal zinciri serbestçe birleştirilebilir. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | IoT izleme ve gerçek zamanlı akış için .NET video kitaplığı: kodlama/kod çözmeyi, kapsayıcıları ve akış gönderimini çerçeve düzeyinde API'lerle düzenler; ONVIF, GB/T 28181 gibi video senaryolarını kapsar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Tek bir IMap arabirimiyle Baidu, AMap, Tencent ve Tianditu gibi coğrafi hizmetleri birleştirir; yerleşik koordinat dönüşümü ve çoklu anahtar için devre kesici sayesinde sağlayıcı değiştirmek için kod değiştirmeniz gerekmez. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Sunucular için IPv4 coğrafi konum kitaplığı: çevrimdışıyken bellek eşlemeli ikili aramayla tüm tabloyu yüklemekten kaçınır; çevrimiçi mod isteğe bağlıdır ve önbelleklidir, veri dosyası otomatik güncellenir. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Personel devam takibi, vardiya planlama ve faturalama için çevrimdışı Çin tatil kitaplığı: yıllara göre tatil ve telafi iş günü düzenlemelerini yerleşik olarak içerir, gelecek yılları hesaplayabilir; ay takvimi ve yirmi dört güneş terimini de sunar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Araçlar ve Ürünler** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Geliştiriciler ve BT operasyon ekipleri için platformlar arası çevrimdışı araç kutusu: kod üretimi, ağ ve endüstriyel cihaz hata ayıklama, şifreleme ve şifre çözme, düzenli ifadeler ve metin işleme gibi günlük işlevleri bir araya getirir. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | xUnit test yürütme sırasını denetleme kitaplığı: kaynak kodu sırasına göre çalışmayı destekler; TestOrder özniteliğiyle öncelik de belirleyebilirsiniz, böylece birbirine bağımlı testler beklenen sırada çalışır. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Proxy sunucusu barındırıcısı: tek süreçte NAT bağlantı noktası yönlendirmesini, HTTP ileri ve ters proxy'lerini birlikte barındırır; sistem hizmeti olarak kurulabilir, yapılandırma sıcak yeniden yüklemesini ve NativeAOT desteğini sunar. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Kutudan çıktığı gibi kullanılabilen, kendi barındırılan Git platformu: genel ve özel depolar ile ekip ve kişi düzeyinde iki kademeli izinleri destekler; kod göz atma, Blame incelemesi ve işlem denetimi yerleşiktir. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Eski bir ana bilgisayar uygulamasından başlatılabilen .NET çalışma zamanı yükleyicisi: işletim sistemine göre LTS/STS sürümünü otomatik seçip sessizce kurar; eski Windows ve Linux sürümlerini kapsar. | — |

> Rozetler her projenin birincil NuGet paketini gösterir; OPC için UA ve DA olmak üzere iki paket yan yana sunulur. Diğer tema, uzantı ve uydu paketleri ilgili NuGet sayfalarında listelenir. Tabloda listelenmeyen diğer bileşenler (Office uzantıları, çeşitli protokol sürücüleri, temalar vb.) [NewLifeX kuruluşunda](https://github.com/NewLifeX) ve [newlifex.com](https://newlifex.com) adresinde bulunabilir.

## Ekip

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

NewLife ekibi 2002 yılında kuruldu; yirmi yılı aşkın süredir .NET, nesnelerin İnterneti ve yapay zeka teknoloji ekosistemine odaklanıyor. Yaklaşık yüz açık kaynak projeye öncülük ediyor (ekosistem haritasında 48 ana proje yer alıyor) ve “öğrenmenin kıdemi olmaz — ustalık saygı kazandırır” ilkesini benimsiyor.

Açık kaynak projeleri enerji, lojistik ve kargo, sağlık, otomotiv elektroniği, endüstriyel kontrol, eğitim, sınır ötesi e-ticaret, kurumsal yönetim, internet, büyük veri ve yerli bilgi teknolojisi gibi sektörleri kapsıyor; bu sektörlere yazılım ve donanımı bütünleştiren çözümler sunuyor.

Açık kaynak bileşenleri NuGet'ten toplam <!--nuget-total:start-->6.97M<!--nuget-total:end--> kez indirildi (tüm ekosistem genelinde, 2026-12 itibarıyla).

Web sitesi: https://newlifex.com · Açık kaynak kuruluşu: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>WeChat Resmi Hesabı: 智能大石头 (takip etmek için tarayın)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lisans

MIT, tamamen açık. Ticari kullanım / değiştirme / yeniden dağıtma serbesttir (“NewLife” adını özel dağıtımlar için kurumunuzun markasıyla değiştirebilirsiniz). `newlife.snk` güçlü ad sertifikası yerleşiktir.

> Bu proje size yardımcı oluyorsa lütfen Star verin, ekibinizle paylaşın veya Issue/PR yoluyla iyileştirme önerileri gönderin.
