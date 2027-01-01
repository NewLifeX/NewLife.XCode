# NewLife.XCode – Gegevensmiddleware / Super-ORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ Deze vertaling kan verouderd zijn, inclusief de structuur; het [Engelse README](README.md) is de maatgevende versie.

**NewLife.XCode** is een krachtige .NET-gegevensmiddleware gericht op “CRUD + extreme prestaties + enorme gegevensvolumes”. Het omvat caching op meerdere niveaus, automatische modellering/migratie, sharding, sterk getypeerde query's en migratie tussen databases. Ondersteund worden MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / virtuele netwerkdatabase / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner en meer; engines die compatibel zijn met het MySQL- of PostgreSQL-protocol (TiDB / Doris / StarRocks / openGauss / Redshift en andere) hergebruiken die providers. In productieomgevingen worden tientallen miljarden rijen per tabel bereikt, en de querydoorvoer kan (met cachingstrategieën) miljarden QPS bereiken.

Documentatie: https://newlifex.com/xcode   Community-QQ-groepen: 1600800 / 1600838

**Inhoud**: [Snelstart](#snelstart) · [Waarom XCode](#waarom-xcode) · [Hoofdfuncties](#hoofdfuncties) · [Ecosysteemkaart](#ecosysteemkaart) · [Documentatie](#documentatie) · [Bijdragen](#bijdragen) · [Team](#team) · [Licentie](#licentie)

## Ondersteunde databases

XCode krijgt toegang tot elke database via een afzonderlijk ADO.NET-stuurprogrammapakket. Installeer het pakket dat bij je database past; ontbreekt een stuurprogramma, dan vermeldt de foutmelding ook welk pakket je moet toevoegen. **33 communicatieprotocolproviders** zijn ingebouwd — relationeel, ingebed, tijdreeksen, kolomgeoriënteerd, documentgeoriënteerd, federatief en clouddatawarehouses — samen goed voor **55 databases**: 33 speciale providers plus **22 protocolcompatibele databases** die de MySQL-, PostgreSQL- of Prometheus-provider hergebruiken.

| Database | Provider | NuGet-stuurprogrammapakket | Type |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | Relationeel |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | Relationeel |
| PostgreSQL | `PostgreSQL` | `Npgsql` | Relationeel |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | Relationeel |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | Ingebed |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | Relationeel |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | Relationeel |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | Relationeel |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | Relationeel |
| Kingbase | `KingBase` | `Kdbndp` | Relationeel |
| HighGo | `HighGo` | `Nhgdb` | Relationeel |
| VastBase | `VastBase` | `Npgsql` | Relationeel |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | Relationeel |
| Hana | `Hana` | `Sap.Data.Hana` | In-memory |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | Multimodel |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | Kolomgeoriënteerd |
| Vertica | `Vertica` | `Vertica.Data` | Kolomgeoriënteerd |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | Kolomgeoriënteerd |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | Ingebed OLAP |
| Snowflake | `Snowflake` | `Snowflake.Data` | Clouddatawarehouse |
| Teradata | `Teradata` | `Teradata.Client.Provider` | Clouddatawarehouse |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | Cloud |
| TDengine | `TDengine` | NewLife.TDengine | Tijdreeksen |
| InfluxDB | `InfluxDB` | Ingebouwd | Tijdreeksen |
| OpenTSDB | `OpenTSDB` | Ingebouwd | Tijdreeksen |
| IoTDB | `IoTDB` | Ingebouwd | Tijdreeksen |
| Prometheus | `Prometheus` | Ingebouwd | Tijdreeksen |
| MongoDB | `MongoDB` | `MongoDB.Driver` | Document |
| Presto | `Presto` | `NewLife.Presto` | Federatief |
| Trino | `Trino` | `NewLife.Presto` | Federatief |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | Ingebed / netwerk |
| SonnetDB | `SonnetDB` | `SonnetDB` | Ingebed / remote |
| Network | `Network` | Ingebouwd | Virtueel |

Protocolcompatibele databases hebben geen nieuwe provider nodig; de providernaam in de verbindingsreeks kiest de ingebouwde alias:

| Database | Hergebruikte provider | Provideralias in de verbinding |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (MySQL-modus) | `MySql` | `oceanbase` |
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

Dezelfde catalogus is tijdens runtime beschikbaar via `DatabaseProducts.All`; `DatabaseProducts.ProtocolCount` en `DatabaseProducts.Count` geven de twee totalen. De providers Access en SqlCe blijven behouden, maar zijn uitgeschakeld.

## Snelstart

### Installatie

NuGet-verwijzing (elk project):

```
dotnet add package NewLife.XCode
```

Of gebruik het projectsjabloon:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> Het strong-name-certificaat is ingebouwd (newlife.snk); je kunt opnieuw compileren voor een eigen bedrijfsframework.

### Het model definiëren (db.xml)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Tables Version="1.0" Output="MyEntity" NameSpace="Model" BaseClass="Entity" ConnName="DB">
  <Table Name="UserInfo" Description="Gebruikersinformatie">
    <Columns>
      <Column Name="Id" DataType="Int32" Identity="True" PrimaryKey="True" Description="Lid-id" />
      <Column Name="UserName" DataType="String" Nullable="False" Description="Lidnaam" />
      <Column Name="Password" DataType="String" Nullable="False" Description="Lidwachtwoord" />
      <Column Name="Age" DataType="Int32" Description="Lidleeftijd" />
    </Columns>
  </Table>
</Tables>
```

### Entiteitsklassen genereren

- Download xcodetool.exe naar de map en dubbelklik erop, of voer uit: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- Genereert: 用户信息.cs (gegevensklasse, wordt overschreven) + 用户信息.Biz.cs (bedrijfsklasse, wordt niet overschreven).

### CRUD

```csharp
using XCode;

var user = new UserInfo { UserName = "Jan Jansen", Password = "123456", Age = 18 };
user.Insert();
Console.WriteLine("Nieuw record ingevoegd, gebruikers-id: " + user.Id);

var u2 = UserInfo.FindById(user.Id);
u2.Age = 19;
u2.Update();

var list = UserInfo.FindAll(UserInfo._.Age > 10 & UserInfo._.UserName == "Jan Jansen");
UserInfo.FindById(user.Id)?.Delete();
```

> Bij gebruik van caches: minder dan 1000 entiteiten → cache voor de volledige tabel; gebruik anders gewone query's / single-objectcache.

## Waarom XCode

- **Eigen ontwikkeling en zelfstandig**: volledig in China ontwikkeld, zonder componenten van derden, in eigen beheer en met langdurig onderhoud.
- **Eenvoud**: 90% van de bedrijfsscenario's heeft alleen entiteitsbewerkingen op één tabel nodig, zonder handgeschreven SQL.
- **Dapper-compatibel**: voert willekeurige SQL-query's uit en mapt ze naar elk entiteitsmodel; volledig compatibel met Dapper-gebruik, aangevuld met caching, lees-/schrijfsplitsing en tracing.
- **Extreme prestaties**: caching op meerdere niveaus op het kernpad + batchoptimalisatie + joins in het geheugen; de querysnelheid kan ver boven die van ruwe SQL liggen.
- **Enorme gegevensvolumes**: native paginerings- en shardingstrategieën; productieprojecten bereiken tientallen miljarden rijen per tabel; pagineringsalgoritmen passen zich aan meerdere databases aan.
- **Stabiel en volwassen**: meer dan 20 jaar evolutie en brede productievalidatie; blijft compatibel met oudere .NET Framework-versies (vanaf net45).
- **Automatische migratie**: model/entiteit is het schema; nieuwe velden worden bij de implementatie automatisch gesynchroniseerd, zonder extra SQL-scripts.
- **Gedistribueerde evolutie**: native shardingstrategieën op het niveau van tabel, tijd en primaire sleutel voor soepele opsplitsing en schaalvergroting.
- **Plug-in mogelijk**: DAL-abstractie + gescheiden providers; eigen databaseadapters worden ondersteund.

## Hoofdfuncties

<details>
<summary><b>Modellering &amp; codegeneratie</b> (5)</summary>

| Functie | Kernkenmerken |
| --- | --- |
| XML-model (Tables/Columns/Indexes) | Het model is de enige bron van waarheid; attributen dekken indexen, unieke beperkingen, standaardwaarden, beschrijvingen en uitgebreide eigenschappen. |
| Codegenerator | `xcodetool` (global tool / exe) of de VS T4-sjabloon zet het XML-model om in entiteitsklassen. |
| Gegevensklasse (`.cs`) | Wordt bij elke generatie overschreven; bevat velden en basisquery's. |
| Bedrijfsklasse (`.Biz.cs`) | Wordt na de eerste generatie niet overschreven; plaats hier je eigen logica. |
| Automatisch gegenereerde methoden | Indexen en kolommen produceren automatisch `FindByXxx`- / `Search`-hulpmethoden en -sjablonen. |

</details>
<details>
<summary><b>Entiteitsruntime &amp; DAL</b> (7)</summary>

| Component | Verantwoordelijkheid |
| --- | --- |
| `IEntity` / `Entity` | Rijk domeinmodel dat velden, validatie en levenscyclus inkapselt. |
| `IEntityOperate` | Statisch toegangspunt voor bewerkingen (Find / FindAll / Query, enz.). |
| `EntityFactory` | Factory voor de cache van entiteitsmetadata. |
| `EntitySession` (`Meta.Session`) | Context van een entiteit op een bepaalde verbinding/tabel, met cache/statistieken op sessieniveau. |
| `Meta` | Statische entiteitscontext (tabelschema, velden, caches, shardingbeleid, enz.). |
| `DAL` / `IDatabase` / `IDbSession` | Uniforme databasetoegang en metadata-bewerkingen. |
| `CheckTables()` | Controleert en synchroniseert het schema bij het starten/de eerste toegang, asynchroon of synchroon al naargelang de behoefte. |

</details>

<details>
<summary><b>Query-DSL</b> (8)</summary>

| Mogelijkheid | Kernkenmerken |
| --- | --- |
| `IQueryable<T>` LINQ (v12.0) | `Entity<T>.Query` retourneert `IQueryable<T>` en ondersteunt standaard LINQ-bewerkingen zoals `Where/OrderBy/Skip/Take/Count/First/ToList`. |
| `DAL.Select<T>()`-fluentquery's (v12.1) | `DAL.Select<T>()` retourneert een aan de huidige verbinding gebonden `IQueryable<T>` en ondersteunt volledig geketende fluent-aanroepen `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| Navigatie-eigenschappen (v12.1) | De `HasOne`/`HasMany`-Fluent-API configureert navigatierelaties; `Include` bouwt paden op en laadt in batches; `SelectBuilder` ondersteunt JOIN's over navigatierelaties heen. |
| `WhereIf`-inlinevoorwaarden | `Query.WhereIf(condition, predicate)` en `FindAllWhereIf` maken dynamische filtering mogelijk. |
| `WhereExpression` | Ketenbare expressiesamenstelling met `&` / `\|` / `Contains` / `Between` / `Like`. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | Toegangspunten voor query's, met ingebouwde paginering in `PageFindAll`. |
| `Pager` / `PageParameter` | Draagt paginering, sortering, `TotalCount`-statistieken en uitbreidingen voor het gegevensbereik. |
| Vensterfuncties (v12.0) | `SelectBuilder.Window` + `WindowFunction` ondersteunen ROW_NUMBER/RANK/DENSE_RANK en aggregaatvensterfuncties. |

</details>

<details>
<summary><b>Meerlaags cachesysteem</b> (6)</summary>

Ontworpen voor leesintensieve, schrijfarme workloads:

| Cache | Kernkenmerken |
| --- | --- |
| `Meta.Count` | Snelle cache voor rijenaantallen (gebruikt systeemindexen bij >1000; SQLite gebruikt Max(identity) plus asynchrone exacte compensatie). |
| `EntityCache` (`Meta.Cache.Entities`) | Cache voor de volledige tabel (aanbevolen voor kleine tabellen <1000 rijen; verboden boven 10000 rijen). |
| `SingleCache` (`Meta.SingleCache[key]`) | Single-objectcache op dictionaryniveau op basis van de primaire of alternatieve sleutel; geschikt voor veelvoorkomende puntopvragingen zoals gebruikers. |
| Verloopbeleid | Standaard 60 s. Verlopen leesacties retourneren onmiddellijk verouderde gegevens + verversen asynchroon. Schrijfacties invalideren/updaten caches onmiddellijk. |
| Transactiebewustzijn | Binnen een transactie worden wijzigingen verzameld; na commit/rollback worden caches uniform geleegd of teruggedraaid. |
| Tweede-niveaucache (v12.0) | `CacheInvalidator.Provider` injecteert Redis en coördineert de invalidatie van entiteitscaches tussen processen via een versiemechanisme. |

</details>

<details>
<summary><b>Reverse engineering &amp; migratie</b> (3)</summary>

| Mogelijkheid | Kernkenmerken |
| --- | --- |
| Reverse engineering van schema's | Maakt/wijzigt tabelschema's en indexen in omgekeerde richting vanuit entiteiten en houdt ze automatisch consistent. |
| Migratiebeleid per entiteit | `Migration`-configuratie op tabelniveau (modelattribuut `Table` / `[BindTable]` / `TableItem`-startoverschrijving) bepaalt de reverse-engineeringstrategie per entiteit (Off / ReadOnly / On / Full). |
| Modelextractie & migratie tussen databases | Ondersteunt modelextractie uit elke database + gegevensmigratie tussen databases (met het begeleidende hulpprogramma DataMigration). |

</details>
<details>
<summary><b>Sharding (ShardPolicy)</b> (3)</summary>

| Mogelijkheid | Kernkenmerken |
| --- | --- |
| `ShardPolicy`-abstractie | Voorbeeld `TimeShardPolicy`: tabelnaam Table_yyyyMMdd op basis van datum. |
| Transparante routing | Bedrijfscode roept nog steeds Find / Insert / Update aan en hoeft zich niet bezig te houden met de werkelijke tabelnaam. |
| Eigen strategieën | Aanpasbare strategieën op primaire-sleutelhash / tijd / bereik. |

</details>

<details>
<summary><b>Transacties &amp; cacheconsistentie</b> (3)</summary>

| Scenario | Kernkenmerken |
| --- | --- |
| Niet-transactionele schrijfacties | Schrijfacties laten gerelateerde caches onmiddellijk verlopen en bouwen ze asynchroon opnieuw op; tegelijk wordt geprobeerd objecten in het geheugen rechtstreeks bij te werken voor lees-/schrijfconsistentie. |
| Commit | Binnen een transactie worden caches voor de volledige tabel niet geleegd; alleen geraakte objecten worden lokaal gewijzigd; na de commit worden ze uniform geleegd of ververst. |
| Rollback | Bij een rollback worden de wijzigingen binnen de transactie teruggedraaid. |

</details>

<details>
<summary><b>Prestatie-optimalisaties</b> (6)</summary>

| Techniek | Kernkenmerken |
| --- | --- |
| Meerlaags cachen | Houdt hete query's weg van de database. |
| Batchschrijfacties | Voegt bewerkingen over meerdere velden en records samen (interne optimalisatie). |
| Pagineringsalgoritmen | Kiest per database/versie de optimale strategie. |
| Lazy/asynchroon | Rijenaantallen, modelcontroles en cacheverversingen kunnen allemaal asynchroon lopen. |
| Reflectiecache / delegate-versnelling | Warmt property-accessors van entiteiten vooraf op. |
| Associatie in het geheugen | Cachet eerst de hoofdtabel en voert daarna “pseudo-joins” in het geheugen uit. |

</details>
<details>
<summary><b>Gegevensbereik &amp; multi-tenancy</b> (7)</summary>

| Mogelijkheid | Kernkenmerken |
| --- | --- |
| Gegevensbereik | Datatoegangscontrole op rijniveau met vijf bereiken: “Alles / Afdeling en onderafdelingen / Afdeling / Alleen eigen gegevens / Aangepast”. |
| Bereikkoppeling | `DataScopeContext` + `DataScopeFilter` passen queryfilters toe, leggen bij het invoegen de standaard eigenaar vast en valideren bij bijwerken/verwijderen; de compatibiliteitsalias `DataScopeInterceptor` verwijst naar de filterpijplijn. |
| Opt-in per entiteit | Entiteiten implementeren `IUserScope` / `IDepartmentScope` / `IDataScope`; afdelingsmanagers worden automatisch in het zichtbare bereik opgenomen en eigen gegevens zijn altijd toegankelijk. |
| Multi-tenancy | Nadat een entiteit `ITenantScope` implementeert, voegt `TenantFilter` tenantfilters toe aan query's, valideert/vult de tenant-id bij schrijfacties en dekt ook batch- en voorwaardelijke schrijfacties; cachelezingen omzeilen filters; de compatibiliteitsalias `TenantInterceptor` verwijst naar de filterpijplijn en EntityBuilder implementeert automatisch `ITenantScope` voor bedrijfsklassen met een kolom `TenantId`. |
| Bewerkingsfilters | `IEntityFilter` + `EntityContext` (v12.4) bieden interceptie voor en na enkelvoudige, batch- en querybewerkingen, met `Order`-prioriteit, omzeiling via `EntityFilterScope` en voorwaardelijke schrijffiltering. |
| Plug-ingrens | De kern behoudt CRUD, caching, sharding en batch-orkestratie; `IEntityFilter` (entiteit), `IDbCommandFilter` (commando) en `IDatabase` (provider) zijn expliciete uitbreidingscontracten. |
| Details | Zie `Doc/实体过滤器（IEntityFilter）.md`, `Doc/插件化架构.md`, `Doc/数据权限.md` en `Doc/权限管理.md` voor details. |

</details>

<details>
<summary><b>Configuratie voor meerdere databases</b> (4)</summary>

| Mogelijkheid | Kernkenmerken |
| --- | --- |
| SQLite als standaard | SQLite is de standaard voor ontwikkeling (geen configuratie nodig). |
| Verbindingsinstellingen | Configureer bij de implementatie `XCode_{ConnName}` in het configuratiebestand of in omgevingsvariabelen. |
| Provideraanduiding | De verbindingsreeks moet de provideraanduiding bevatten (bijvoorbeeld: `provider=MySql;server=...;user=...;******;database=...;`). |
| Meerdere verbindingen | Meerdere verbindingsnamen (ConnName) kunnen samen in hetzelfde proces worden gebruikt. |

</details>

### Toepassingsvoorbeelden

#### Dynamische voorwaarden en paginering

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### Specifieke velden bijwerken (omzeilt de cache; niet aanbevolen voor normaal gebruik)

```csharp
UserInfo.Update(UserInfo._.UserName == "Piet de Vries" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### Eigen sortering en kolomprojectie

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### Indexen en gegenereerde methoden

Voeg indexen toe aan het model:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

Na opnieuw genereren verschijnen automatisch `FindByUserName` en hulpmethoden voor gecombineerde voorwaarden / Search-sjablonen.

Strategie voor de entiteitscache: gebruik bij `Meta.Session.Count < 1000` zoeken in de in-memory collectie; ga anders naar de database of de single-objectcache.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### Sharding-voorbeeld

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // aanpasbaar beleid voor de databasenaam
    TablePolicy = "{0}_{1:yyyyMMdd}", // sjabloon voor de tabelnaam
    Step = TimeSpan.FromDays(1)
};
```

Alle overige code zoals Insert / Query blijft ongewijzigd en wordt automatisch naar de juiste datumtabel gerouteerd.

#### Oorspronkelijke voorbeelden (behouden)

<details>
<summary><b>Oorspronkelijke CRUD- en complexe queryvoorbeelden</b></summary>

##### Aanmaken, lezen, bijwerken en verwijderen

```csharp
var user = new UserInfo();
user.UserName = "Jan Jansen";
user.Password = "123456";
user.Age = 18;
user.Insert();
Console.WriteLine("Nieuw record ingevoegd, gebruikers-id: " + user.Id);

var u = UserInfo.FindById(1);
u.UserName = "Jan Jansen";
u.Password = "123456";
u.Age = 19;
u.Update();

u = UserInfo.FindById(1);
Console.WriteLine($"Gebruikers-id={u.Id}, leeftijd bijgewerkt naar: {u.Age}");
```

##### Complexe query

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Jan Jansen" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### Benchmarks

| Mogelijkheid | Kengetal (typische omgeving) | Opmerkingen |
| ---- | ---------------- | ---- |
| Insert op één machine | tot ~890k TPS | combinatietests van batch / cache + SQLite / RAM-schijf |
| Query op één machine | tot ~1,8 miljard QPS | scenario's met kleine tabellen + entiteitscache / single-objectcache |
| Gegevensvolume per tabel | tientallen miljarden in productie | paginerings- + shardingstrategieën |

> De werkelijke prestaties hangen af van databasetype / hardware / shardingstrategie / cache-hitratio.

### FAQ

- Waarom is de eerste Count snel? `Meta.Count` gebruikt systeemindexen; SQLite neemt mogelijk eerst het identiteitsmaximum en verfijnt daarna asynchroon.
- Hoe snel is de cache consistent na een update? Schrijfacties in het huidige proces worden onmiddellijk zichtbaar; wacht tussen processen op cacheverloop of gebruik een actieve invalidatiestrategie.
- Kan automatische migratie worden uitgeschakeld? Stel `Migration=Off` in (globaal of per tabel), of gebruik ReadOnly/On/Full al naargelang de behoefte.
- Complexe query's over meerdere tabellen? Meerdere query's op één tabel + associatie in het geheugen worden aanbevolen (sneller bij cache-hits en duidelijker van structuur).

## Documentatie

- [XCode-documentatienavigatie](Doc/XCode文档导航.md): volledige documentindex, gegroepeerd per module
- [XCode-gebruikershandleiding](Doc/XCode使用手册.md): end-to-end doorloop van het gebruik
- [Architectuurontwerp](Doc/架构设计.md): gelaagdheid, componenten en belangrijke ontwerpbeslissingen
- [Database-ondersteuningsmatrix](Doc/数据库支持矩阵.md): ondersteunde engines, ADO.NET-stuurprogramma's en capaciteitsgrenzen
- [Meertalige lokalisatie](Doc/多语言本地化.md): berichtmodel, taaltabellen en runtime-overschrijvingen
- Online documentatie: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): versiegeschiedenis

## Bijdragen

### Bouwen en testen

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- Voeg testcases toe onder `XUnitTest.XCode`; prestatiegerelateerde suggesties moeten benchmarks of toelichting bevatten.
- Volg de repositoryconventies (strong naming, multi-TFM, XML-opmerkingen, voorwaardelijke compilatie).
- Wijzigingen aan de openbare API vereisen een migratiestrategie (Obsolete → verwijdering).

### Release

Push een tag met het voorvoegsel `v` (bijvoorbeeld `v2026.1018`) om `.github/workflows/publish.yml` te starten. De workflow pakt XCode, XCodeTool en de providerpakketten (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`, `XCode.SonnetDB`) en pusht ze naar NuGet.org en GitHub Packages.

### Feedback

- Issues / PR's zijn welkom: prestatie-optimalisatie / nieuwe databaseproviders / documentatieverbeteringen.
- Controleer vóór het indienen dat `dotnet build` en de relevante unit-tests slagen; volg de repositoryconventies voor codestijl en commitberichten.
- Meld bugs en suggesties via [Issue](https://github.com/NewLifeX/NewLife.XCode/issues); stars en PR's zijn welkom.

## Ecosysteemkaart

Het NewLife-ecosysteem is opgebouwd uit afhankelijkheidslagen; projecten hebben elk hun eigen versie en releasecyclus. De onderstaande kaart is in alle NewLife-repositories woord voor woord gelijk; elk project linkt naar de broncode-repository en het bijbehorende NuGet-pakket.

| Project | Wat het doet | Downloads |
| --- | --- | --- |
| **Fundament** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | De kernbibliotheek waarop het NewLife-ecosysteem voortbouwt: één pakket voor logboekregistratie, configuratie, caching, netwerken, serialisatie, planning en APM-tracing, met hoge prestaties en beperkte geheugentoewijzingen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Hoogperformante .NET-data-middleware die met meerlaagse caching, automatische sharding over tabellen en databases en sterk getypeerde query's tabellen met tientallen miljarden rijen aankan en met tientallen databases werkt. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Hoogperformante .NET-netwerkbibliotheek met ondersteuning voor TCP/UDP en SRMP; op één machine gemeten: 1,77 miljoen pps en 4 miljoen langdurige verbindingen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Uniform .NET-framework voor communicatie op afstand dat RPC, streaming-pushes, apparaatopdrachten en automatische updates over SRMP, HTTP en WebSocket uitvoert. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Platformonafhankelijk serviceframework voor langdurig draaiende .NET-toepassingen: installeert een programma als systeemservice en voorziet in uniform starten en stoppen, monitoring, herstarten en zelfherstel. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Verzameling `dotnet new`-projectsjablonen voor NewLife: voor onder meer beheeromgevingen, WebApi, datalagen, achtergrondtaken, systeemdaemons en netwerkservices. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Opslag en messaging** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Hoogperformante Redis-client voor .NET: latentie in microseconden, een ingebouwde verbindingspool en berichtenwachtrij, en ondersteuning voor Alibaba Cloud, Tencent Cloud en Huawei Cloud Redis. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Volledig beheerde .NET-client voor RocketMQ: ondersteunt zowel Remoting als gRPC, heeft geen afhankelijkheden van derden en werkt met Apache RocketMQ en meerdere cloud-berichtenwachtrijen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | MQTT-implementatie zonder afhankelijkheden van derden: één pakket levert zowel client als broker, dekt versies 3.1 tot en met 5.0 en bevat clustering, bridging en een regelengine. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Pure C#-hybride database: draait zowel ingebed als via het netwerk; één engine combineert relationele opslag, tijdreeksen, een berichtenwachtrij en sleutel-waardopslag, en voor back-up en migratie volstaat het kopiëren van een map. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Pure C#-ADO.NET-stuurprogramma voor MySQL zonder afhankelijkheden van derden: verhoogt de doorvoer via pipelining van batchschrijfacties en end-to-end asynchrone verwerking; ondersteunt XCode en EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Pure C#-ADO.NET-stuurprogramma voor TDengine: kiest op basis van het adres automatisch REST, WebSocket of native RPC; de eerste twee vragen geen lokale dynamische bibliotheken. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Pure C#-ADO.NET-stuurprogramma zonder afhankelijkheden van derden: één pakket werkt met PrestoDB en Trino, is primair afgestemd op XCode en ondersteunt alleen-lezen-gebruik met EF Core/EF6. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web en gedistribueerd** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Snelle ontwikkelingsbasis voor .NET-beheeromgevingen: definieer een entiteit en krijg direct een beheeromgeving met gebruikersmachtigingen en standaard-API's; SSO, een OAuth-server en multitenancy zijn ingebouwd. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Frontend voor NewLife.Cube op basis van Vue 3 en Element Plus: zodra de backend controllers en veldmetadata definieert, zijn werkende CRUD-pagina's beschikbaar; ondersteunt gedeeltelijke overschrijving en opbouw als microfrontend. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Frontend voor NewLife.Cube op basis van React 19 en Ant Design 6: genereert lijsten en formulieren uit de veldmetadata van de backend; met NewLife.Cube en één pakketverwijzing krijg je een complete beheeromgeving. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Brengt serviceregistratie en -detectie, configuratie, monitoring, releases en gateways voor gedistribueerde toepassingen samen in één platform; aansluiten kost twee regels code in de toepassing en één agent per knooppunt. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Gedistribueerd .NET-platform voor taakplanning en realtime gegevensverwerking: splitst grote taken in parallelle shards en probeert mislukte uitvoeringen automatisch opnieuw; de zakelijke logica bestaat uit één Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI, gebruikersinterface en vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Open-source AI-basisbibliotheek voor .NET: ontsluit 47 modelaanbieders via één uniforme IChatClient-interface en biedt functieaanroepen, MCP, multimodale verwerking en multi-agentmogelijkheden. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Open-source standaard-webchatsysteem en AI-gateway op basis van NewLife.AI: biedt gesprekken met meerdere modellen en beheer van skills en verbruik, en kan zelfstandig worden uitgerold of in ASP.NET Core worden ingebed. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Volledig beheerde beeldbibliotheek voor .NET: codeert en decodeert meerdere formaten, verwerkt pixels en rendert 2D zonder systeemgrafische componenten, en ondersteunt NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Platformonafhankelijk UI-framework voor industriële HMI, monitoringspanelen en kantoortoepassingen op een onafhankelijke Chinese IT-stack: volledig beheerd, met een UI-boom, lay-out, stijlen en invoerrouting; native bridges krijgen voorrang en eigen rendering dient als terugval. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Bibliotheek voor visuele analyse op .NET: zet pixels om in doorzoekbare resultaten voor tekst, barcodes, objecten en gezichten waarop beslissingen kunnen worden gebaseerd; de herkenningsengine is verwisselbaar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Machine-learning-bibliotheek voor .NET met tabelgegevens en datastromen: maakt in vier stappen—gegevens ophalen, trainen, opslaan en voorspellen—van bedrijfstabellen inzetbare modellen en hergebruikt externe trainingsresultaten via ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Industrie en IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | IoT-standaardbibliotheek: definieert uniforme stuurprogramma-interfaces, een apparaatmodel en transportcontracten, scheidt IoT-platforms van hardwaredrivers en levert algemene drivers voor onder meer seriële poorten, TCP en HTTP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Industriële Modbus-protocolbibliotheek met zowel master als slave, 19 functiecodes en TCP/UDP/RTU/ASCII-transport; ondersteunt het samenvoegen van aaneengesloten adressen voor batchgewijze uitlezing. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Siemens S7-protocolbibliotheek: biedt volledig beheerde toegang tot onder meer de series S7-200 tot en met S7-1500, ondersteunt het lezen en schrijven van DB's en I/O-gebieden, bevat een PLC-simulator en kan als IoT-standaarddriver dienen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Omron-PLC-protocolbibliotheek: dekt netwerk- en seriële modellen via FINS/TCP, FINS/UDP en HostLink en biedt lezen en schrijven van geheugengebieden en apparaatbewaking zonder afhankelijkheden van derden. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Mitsubishi Melsec-PLC-communicatiebibliotheek: dekt onder meer de FX-, Q- en iQ-R-series via seriële FxLinks en MC- en SLMP-ethernetframes; volledig beheerd en zonder afhankelijkheid van commercieel gelicentieerde bibliotheken. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Communicatiestuurprogramma voor Schneider-PLC's: interpreteert native adressen zoals %MW, %M, %I en %QW via Modbus TCP en verbergt protocoldetails achter taggebaseerd lezen en schrijven met automatische typeconversie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Protocolstuurprogramma's voor OPC UA en OPC DA: verenigen beide soorten OPC-servers achter één IoT-interface voor puntuitlezing en -schrijving en retourneren resultaten met kwaliteitscode en tijdstempel; bedoeld voor procesbesturing en gegevensverzameling in de productie. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Volledig beheerde BACnet/IP-protocolstack voor gebouwautomatisering: apparaatdetectie, lezen en schrijven van eigenschappen, COV-abonnementen op wijzigingen en alarmafhandeling; zowel client als server, inzetbaar als IoT-platformdriver. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Volledige LoRaWAN-stack voor netwerk- en applicatieservers in pure C#: koppelt Semtech-gateways en verzorgt OTAA/ABP-toetreding, Class A/C-downlinkplanning en gegevensopslag. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Lichtgewicht IoT-platform en edge-gateway: verzamelt zuidwaarts apparaatgegevens met NewLife.IoT-drivers en rapporteert en stuurt besturingen noordwaarts via HTTP/MQTT; bruikbaar als vertrekpunt voor een eigen platform. | — |
| **Voertuigtelemetrie** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | End-to-end keten voor voertuigpositionering en -monitoring met JT/T 808: dekt de edities 2011, 2013 en 2019 en meer dan 70 berichtlichamen, plus TCP-gateway, webbeheer en services die de gegevens verwerken. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | JT/T 809-protocol voor de koppeling van platforms: biedt client en server voor transporttoezichthoudende platforms op hoger en lager niveau, ondersteunt versleutelde verbindingen en dekt zakelijke berichten uit 2011, 2013 en 2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078-protocol voor voertuigvideo: parseert RTP en remuxt naar FLV/fMP4; biedt TCP/UDP-toegang, livestreaming via HTTP/WebSocket en weergave van opnamen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Domeincomponenten** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Open-source bibliotheek voor kantoordocumenten op .NET: leest en schrijft Excel, Word, PPT, PDF en andere formaten via één interface zonder externe afhankelijkheden, en biedt voor AI-bewerking structuursnapshots en ankerpatches. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Platformonafhankelijke audiobibliotheek voor .NET: primair volledig beheerd, met codecs, DSP, spraakvoorbewerking en het lezen en schrijven van containers; signaalketens zijn vrij samen te stellen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Videobibliotheek voor .NET voor IoT-bewaking en realtime streaming: organiseert codecs, containers en het pushen van streams via een framegebaseerde API en dekt videoscenario's zoals ONVIF en GB/T 28181. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Verenigt Baidu, AMap, Tencent, Tianditu en andere geoservices achter één IMap-interface, met ingebouwde coördinatenconversie en circuitbreakers voor meerdere sleutels; het wisselen van provider vereist geen codewijziging. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | IPv4-geolocatiebibliotheek voor servers: zoekt offline via een memory-mapped binaire zoekopdracht zonder de volledige tabel te laden, biedt optioneel online opzoeking met cache en werkt gegevensbestanden automatisch bij. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Offline bibliotheek met Chinese feestdagen voor aanwezigheidsregistratie, roostering en facturatie: bevat de feestdagen en compensatiewerkdagen van eerdere jaren, kan toekomstige jaren berekenen en omvat ook de maankalender en de 24 zonneperioden. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Hulpmiddelen en producten** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Platformonafhankelijke offline gereedschapskist voor ontwikkelaars en beheerders: bundelt dagelijkse functies zoals codegeneratie, foutopsporing van netwerken en industriële apparaten, versleuteling en ontsleuteling, reguliere expressies en tekstverwerking. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Bibliotheek voor het bepalen van de uitvoeringsvolgorde van xUnit-tests: voert tests uit in broncodevolgorde of gebruikt het `TestOrder`-attribuut voor prioriteit, zodat tests met onderlinge afhankelijkheden in de verwachte volgorde draaien. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Host voor proxyservers: één proces beheert tegelijk NAT-portforwarding en HTTP-forward- en reverseproxy's, kan als systeemservice worden geïnstalleerd en ondersteunt hot reload van configuratie en NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Direct inzetbaar Git-platform voor zelfhosting: ondersteunt openbare en privé-repositories en rechten op team- en persoonlijk niveau, met ingebouwde codebrowser, Blame-beoordeling en audittrail. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Installatieprogramma voor de .NET-runtime dat vanuit een oudere host kan starten: kiest automatisch de juiste LTS- of STS-versie voor het systeem en installeert deze stil, ook op oudere Windows- en Linux-systemen. | — |

> De badges tonen het primaire NuGet-pakket van elk project; bij OPC worden de UA- en DA-pakketten naast elkaar weergegeven. Andere thema-, extensie- en satellietpakketten staan op de betreffende NuGet-pagina's. Overige componenten die niet in de tabel staan (Office-extensies, protocolstuurprogramma's, skins enzovoort) vind je bij de [NewLifeX-organisatie](https://github.com/NewLifeX) en op [newlifex.com](https://newlifex.com).

## Team

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Het NewLife-team werd in 2002 opgericht en werkt al meer dan twintig jaar aan het .NET-, IoT- en AI-ecosysteem. Het leidt bijna honderd open-sourceprojecten (waarvan 48 kernprojecten in de ecosysteemkaart staan) en heeft als motto: “leren kent geen anciënniteit — beheersing verdient respect”.

De open-sourceprojecten bestrijken onder meer energie, logistiek en pakketbezorging, gezondheidszorg, voertuigelektronica, industriële besturing, onderwijs, grensoverschrijdende e-commerce, bedrijfsbeheer, internet, big data en Chinese IT-innovatie, en bieden deze sectoren geïntegreerde software- en hardwareoplossingen.

De open-sourcecomponenten zijn <!--nuget-total:start-->6.97M<!--nuget-total:end--> keer gedownload van NuGet (ecosysteembreed, stand 2026-12).

Website: https://newlifex.com · Open-sourceorganisatie: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>WeChat-officieel account: 智能大石头 (scan om te volgen)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licentie

MIT, volledig open. Commercieel gebruik / wijziging / herdistributie zijn toegestaan (voor privé-implementaties mag je “NewLife” vervangen door je eigen bedrijfsmerk). Het strong-name-certificaat `newlife.snk` is ingebouwd.

> Als dit project je helpt, geef het dan een ster, deel het met je team of stuur verbeteringen via Issue/PR.
