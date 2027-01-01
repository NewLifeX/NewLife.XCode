# NewLife.XCode – Daten-Middleware / Super-ORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ Diese Übersetzung kann veraltet sein, einschließlich ihrer Struktur; maßgeblich ist das [englische README](README.md).

**NewLife.XCode** ist eine hochperformante .NET-Daten-Middleware mit dem Fokus auf „CRUD + extreme Performance + massenhafte Daten“. Sie umfasst mehrstufiges Caching, automatische Modellierung/Migration, Sharding, stark typisierte Abfragen und datenbankübergreifende Migration. Unterstützt werden MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner und weitere. In Produktivumgebungen werden zig Milliarden Zeilen pro Tabelle erreicht, und der Abfragedurchsatz kann (mit Caching-Strategien) Milliarden QPS erreichen.

Dokumentation: https://newlifex.com/xcode   Community-QQ-Gruppen: 1600800 / 1600838

**Inhalt**: [Schnellstart](#schnellstart) · [Warum XCode](#warum-xcode) · [Hauptfunktionen](#hauptfunktionen) · [Ökosystem-Karte](#ökosystem-karte) · [Dokumentation](#dokumentation) · [Mitwirken](#mitwirken) · [Team](#team) · [Lizenz](#lizenz)

## Unterstützte Datenbanken

XCode greift über ein separates ADO.NET-Treiberpaket auf jede Datenbank zu. Installieren Sie das Paket für Ihre Datenbank; fehlt der Treiber, nennt die Fehlermeldung auch das hinzuzufügende Paket. Derzeit werden **33 Kommunikationsprotokoll-Anbieter** unterstützt – relational, eingebettet, Time-Series, spaltenorientiert, dokumentbasiert, föderierte Abfragen und Cloud-Data-Warehouses – die insgesamt **55 Datenbanken** abdecken: 33 dedizierte Anbieter plus **22 protokollkompatible Datenbanken**, die den MySQL-, PostgreSQL- oder Prometheus-Anbieter wiederverwenden.

| Datenbank | Anbieter | NuGet-Treiberpaket | Typ |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | Relational |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | Relational |
| PostgreSQL | `PostgreSQL` | `Npgsql` | Relational |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | Relational |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | Eingebettet |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | Relational |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | Relational |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | Relational |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | Relational |
| Kingbase | `KingBase` | `Kdbndp` | Relational |
| HighGo | `HighGo` | `Nhgdb` | Relational |
| VastBase | `VastBase` | `Npgsql` | Relational |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | Relational |
| Hana | `Hana` | `Sap.Data.Hana` | In-Memory |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | Multimodell |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | Spaltenbasiert |
| Vertica | `Vertica` | `Vertica.Data` | Spaltenbasiert |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | Spaltenbasiert |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | Eingebettetes OLAP |
| Snowflake | `Snowflake` | `Snowflake.Data` | Cloud-Data-Warehouse |
| Teradata | `Teradata` | `Teradata.Client.Provider` | Cloud-Data-Warehouse |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | Cloud |
| TDengine | `TDengine` | NewLife.TDengine | Zeitreihen |
| InfluxDB | `InfluxDB` | Integriert | Zeitreihen |
| OpenTSDB | `OpenTSDB` | Integriert | Zeitreihen |
| IoTDB | `IoTDB` | Integriert | Zeitreihen |
| Prometheus | `Prometheus` | Integriert | Zeitreihen |
| MongoDB | `MongoDB` | `MongoDB.Driver` | Dokument |
| Presto | `Presto` | `NewLife.Presto` | Föderiert |
| Trino | `Trino` | `NewLife.Presto` | Föderiert |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | Eingebettet / Netzwerk |
| SonnetDB | `SonnetDB` | `SonnetDB` | Eingebettet / Remote |
| Network | `Network` | Integriert | Virtuell |

Protokollkompatible Datenbanken benötigen keinen neuen Anbieter; der Anbietername in der Verbindungszeichenfolge wählt den integrierten Alias:

| Datenbank | Wiederverwendeter Anbieter | Anbietername in der Verbindung |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (MySQL-Modus) | `MySql` | `oceanbase` |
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

Derselbe Katalog ist zur Laufzeit über `DatabaseProducts.All` verfügbar; `DatabaseProducts.ProtocolCount` und `DatabaseProducts.Count` liefern die beiden Summen. Die Anbieter Access und SqlCe bleiben erhalten, sind aber deaktiviert.

## Schnellstart

### Installation

NuGet-Referenz (beliebiges Projekt):

```
dotnet add package NewLife.XCode
```

Oder das Projektgerüst aus der Vorlage verwenden:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> Das Strong-Name-Zertifikat ist integriert (newlife.snk); für ein unternehmenseigenes Framework kann neu kompiliert werden.

### Das Modell definieren (db.xml)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Tables Version="1.0" Output="MyEntity" NameSpace="Model" BaseClass="Entity" ConnName="DB">
  <Table Name="UserInfo" Description="Benutzerinformationen">
    <Columns>
      <Column Name="Id" DataType="Int32" Identity="True" PrimaryKey="True" Description="Mitglieds-ID" />
      <Column Name="UserName" DataType="String" Nullable="False" Description="Mitgliedsname" />
      <Column Name="Password" DataType="String" Nullable="False" Description="Mitgliedspasswort" />
      <Column Name="Age" DataType="Int32" Description="Mitgliedsalter" />
    </Columns>
  </Table>
</Tables>
```

### Entitätsklassen generieren

- xcodetool.exe in das Verzeichnis herunterladen und doppelklicken oder ausführen: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- Erzeugt: 用户信息.cs (Datenklasse, wird überschrieben) + 用户信息.Biz.cs (Geschäftsklasse, wird nicht überschrieben).

### CRUD

```csharp
using XCode;

var user = new UserInfo { UserName = "Hans Müller", Password = "123456", Age = 18 };
user.Insert();
Console.WriteLine("Neuer Datensatz eingefügt, Benutzer-ID: " + user.Id);

var u2 = UserInfo.FindById(user.Id);
u2.Age = 19;
u2.Update();

var list = UserInfo.FindAll(UserInfo._.Age > 10 & UserInfo._.UserName == "Hans Müller");
UserInfo.FindById(user.Id)?.Delete();
```

> Bei Verwendung von Caches: weniger als 1000 Entitäten → Ganztabellen-Cache; andernfalls reguläre Abfragen / Einzelobjekt-Cache verwenden.

## Warum XCode

- **Eigenentwicklung und eigenständig**: vollständig in China entwickelt, ohne Komponenten von Drittanbietern, selbst kontrolliert und langfristig gepflegt.
- **Einfachheit**: 90 % der Geschäftsszenarien benötigen nur Entitätsoperationen auf einer einzelnen Tabelle – ohne handgeschriebenes SQL.
- **Dapper-kompatibel**: führt beliebige SQL-Abfragen aus und ordnet sie einem beliebigen Entitätsmodell zu; vollständig kompatibel zur Dapper-Nutzung, ergänzt um Caching, Lese-/Schreibtrennung und Tracing.
- **Extreme Performance**: mehrstufiges Caching auf dem Kernpfad + Batch-Optimierung + In-Memory-Joins; die Abfragegeschwindigkeit kann deutlich über rohem SQL liegen.
- **Massive Datenmengen**: native Paging- und Sharding-Strategien; Produktivprojekte erreichen zig Milliarden Zeilen pro Tabelle; die Paging-Algorithmen passen sich an verschiedene Datenbanken an.
- **Stabil und ausgereift**: über 20 Jahre Weiterentwicklung und breite Produktionsvalidierung; bleibt mit älteren .NET-Framework-Versionen kompatibel (ab net45).
- **Automatische Migration**: Modell/Entität ist das Schema; neue Felder werden beim Deployment automatisch synchronisiert – ohne zusätzliche SQL-Skripte.
- **Verteilte Evolution**: native Sharding-Strategien auf Tabellen-, Zeit- und Primärschlüsselbasis für nahtlose Aufteilung und Skalierung.
- **Plug-in-fähig**: DAL-Abstraktion + getrennte Provider; eigene Datenbankadapter werden unterstützt.

## Hauptfunktionen

<details>
<summary><b>Modellierung &amp; Codegenerierung</b> (5)</summary>

| Funktion | Wesentliche Merkmale |
| --- | --- |
| XML-Modell (Tables/Columns/Indexes) | Das Modell ist die einzige Wahrheitsquelle; Attribute decken Indizes, Eindeutigkeitsbedingungen, Standardwerte, Beschreibungen und erweiterte Eigenschaften ab. |
| Codegenerator | `xcodetool` (globales Tool / exe) oder die VS-T4-Vorlage erzeugt aus dem XML-Modell Entitätsklassen. |
| Datenklasse (`.cs`) | Wird bei jeder Generierung überschrieben; enthält Felder und Basisabfragen. |
| Geschäftsklasse (`.Biz.cs`) | Wird nach der ersten Generierung nicht mehr überschrieben; hier gehört eigene Logik hin. |
| Automatisch generierte Methoden | Indizes und Spalten erzeugen automatisch `FindByXxx`- / `Search`-Hilfsmethoden und -Vorlagen. |

</details>

<details>
<summary><b>Entitäts-Laufzeit &amp; DAL</b> (7)</summary>

| Komponente | Verantwortung |
| --- | --- |
| `IEntity` / `Entity` | Reichhaltiges Domänenmodell, das Felder, Validierung und Lebenszyklus kapselt. |
| `IEntityOperate` | Statischer Operations-Einstiegspunkt (Find / FindAll / Query usw.). |
| `EntityFactory` | Fabrik für den Cache der Entitätsmetadaten. |
| `EntitySession` (`Meta.Session`) | Kontext einer Entität auf einer bestimmten Verbindung/Tabelle, mit Cache/Statistik auf Sitzungsebene. |
| `Meta` | Statischer Entitätskontext (Tabellenschema, Felder, Caches, Sharding-Richtlinie usw.). |
| `DAL` / `IDatabase` / `IDbSession` | Einheitlicher Datenbankzugriff und Metadatenoperationen. |
| `CheckTables()` | Prüft und synchronisiert das Schema beim Start/zum ersten Zugriff – je nach Bedarf asynchron oder synchron. |

</details>

<details>
<summary><b>Abfrage-DSL</b> (8)</summary>

| Fähigkeit | Wesentliche Merkmale |
| --- | --- |
| `IQueryable<T>` LINQ (v12.0) | `Entity<T>.Query` liefert `IQueryable<T>` und unterstützt Standard-LINQ-Operationen wie `Where/OrderBy/Skip/Take/Count/First/ToList`. |
| `DAL.Select<T>()`-Fluent-Abfragen (v12.1) | `DAL.Select<T>()` liefert ein an die aktuelle Verbindung gebundenes `IQueryable<T>` und unterstützt vollständig verkettete Fluent-Aufrufe `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| Navigationseigenschaften (v12.1) | Die `HasOne`/`HasMany`-Fluent-API konfiguriert Navigationsbeziehungen; `Include` baut Pfade auf und lädt gebündelt; `SelectBuilder` unterstützt JOINs über Navigationsbeziehungen hinweg. |
| `WhereIf`-Inline-Bedingungen | `Query.WhereIf(condition, predicate)` und `FindAllWhereIf` ermöglichen dynamische Filterung. |
| `WhereExpression` | Verkettbare Ausdruckskomposition aus `&` / `\|` / `Contains` / `Between` / `Like`. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | Einstiegspunkte für Abfragen; Paging ist in `PageFindAll` integriert. |
| `Pager` / `PageParameter` | Trägt Paging, Sortierung, `TotalCount`-Statistiken und Erweiterungen für den Datenbereich. |
| Fensterfunktionen (v12.0) | `SelectBuilder.Window` + `WindowFunction` unterstützen ROW_NUMBER/RANK/DENSE_RANK sowie Aggregat-Fensterfunktionen. |

</details>

<details>
<summary><b>Mehrstufiges Cache-System</b> (6)</summary>

Ausgelegt auf leselastige, schreibarme Workloads:

| Cache | Wesentliche Merkmale |
| --- | --- |
| `Meta.Count` | Schneller Zeilenzahl-Cache (nutzt Systemindizes bei >1000; SQLite verwendet Max(identity) plus asynchrone exakte Kompensation). |
| `EntityCache` (`Meta.Cache.Entities`) | Ganztabellen-Cache (empfohlen für kleine Tabellen <1000 Zeilen; ab 10000 Zeilen untersagt). |
| `SingleCache` (`Meta.SingleCache[key]`) | Einzelobjekt-Cache auf Dictionary-Ebene nach Primär-/Alternativschlüssel; geeignet für häufige Punktabfragen etwa zu Benutzern. |
| Ablaufrichtlinie | Standardmäßig 60 s. Abgelaufene Lesevorgänge liefern sofort veraltete Daten + aktualisieren asynchron. Schreibvorgänge invalidieren/aktualisieren Caches sofort. |
| Transaktionsbewusstsein | Innerhalb einer Transaktion sammeln sich Änderungen; nach Commit/Rollback werden die Caches einheitlich geleert oder zurückgerollt. |
| Sekundär-Cache (v12.0) | `CacheInvalidator.Provider` bindet Redis ein und koordiniert die Entitäts-Cache-Invalidierung prozessübergreifend über einen Versionsmechanismus. |

</details>

<details>
<summary><b>Reverse Engineering &amp; Migration</b> (3)</summary>

| Fähigkeit | Wesentliche Merkmale |
| --- | --- |
| Schema-Reverse-Engineering | Erzeugt/ändert Tabellenschemata und Indizes rückwärts aus den Entitäten und hält sie automatisch konsistent. |
| Migration pro Entität | Die `Migration`-Konfiguration auf Tabellenebene (Modellattribut `Table` / `[BindTable]` / `TableItem`-Startüberschreibung) steuert die Reverse-Engineering-Strategie je Entität (Off / ReadOnly / On / Full). |
| Modellextraktion & datenbankübergreifende Migration | Unterstützt die Modellextraktion aus beliebigen Datenbanken + datenbankübergreifende Datenmigration (mit dem Begleitwerkzeug DataMigration). |

</details>

<details>
<summary><b>Sharding (ShardPolicy)</b> (3)</summary>

| Fähigkeit | Wesentliche Merkmale |
| --- | --- |
| `ShardPolicy`-Abstraktion | Beispiel `TimeShardPolicy`: Tabellenname Table_yyyyMMdd nach Datum. |
| Transparentes Routing | Geschäftscode ruft weiterhin Find / Insert / Update auf und kümmert sich nicht um den tatsächlichen Tabellennamen. |
| Eigene Strategien | Anpassbare Primärschlüssel-Hash-, Zeit- und Bereichsstrategien. |

</details>

<details>
<summary><b>Transaktionen &amp; Cache-Konsistenz</b> (3)</summary>

| Szenario | Wesentliche Merkmale |
| --- | --- |
| Nicht-transaktionale Schreibvorgänge | Schreibvorgänge lassen zugehörige Caches sofort verfallen und bauen sie asynchron neu auf; dabei wird versucht, In-Memory-Objekte direkt zu aktualisieren, um Lese-/Schreibkonsistenz zu wahren. |
| Commit | Innerhalb einer Transaktion werden Ganztabellen-Caches nicht geleert; nur getroffene Objekte werden lokal geändert; nach dem Commit werden sie einheitlich geleert oder aktualisiert. |
| Rollback | Beim Rollback werden innerhalb der Transaktion vorgenommene Änderungen rückgängig gemacht. |

</details>

<details>
<summary><b>Performance-Optimierungen</b> (6)</summary>

| Technik | Wesentliche Merkmale |
| --- | --- |
| Mehrstufiges Caching | Hält heiße Abfragen von der Datenbank fern. |
| Batch-Schreiben | Fasst Operationen über mehrere Felder und Datensätze zusammen (interne Optimierung). |
| Paging-Algorithmen | Wählt je Datenbank/Version die optimale Strategie. |
| Lazy/asynchron | Zeilenzählungen, Modellprüfungen und Cache-Aktualisierungen können alle asynchron laufen. |
| Reflection-Cache / Delegate-Beschleunigung | Wärmt Eigenschaftszugriffe von Entitäten vorab auf. |
| In-Memory-Verknüpfung | Lädt die Haupttabelle zuerst in den Cache und führt dann „Pseudo-Joins“ im Speicher aus. |

</details>

<details>
<summary><b>Datenbereich &amp; Mehrinstanzenfähigkeit</b> (5)</summary>

| Fähigkeit | Wesentliche Merkmale |
| --- | --- |
| Datenbereich | Zeilenbasierte Datenzugriffskontrolle mit fünf Bereichen: „Alle / Abteilung und Unterabteilungen / Abteilung / nur eigene Daten / benutzerdefiniert“. |
| Bereichs-Anbindung | `DataScopeContext` + `DataScopeInterceptor` wenden automatisch Abfragefilter an, setzen beim Einfügen die Standardzuständigkeit und validieren beim Aktualisieren/Löschen. |
| Opt-in je Entität | Entitäten implementieren `IUserScope` / `IDepartmentScope` / `IDataScope`; Abteilungsleiter werden automatisch in den sichtbaren Bereich einbezogen, und die eigenen Daten sind stets zugänglich. |
| Mehrinstanzenfähigkeit | Sobald eine Entität `ITenantScope` implementiert, hängt `TenantInterceptor` bei Abfragen automatisch Mandantenfilter an und validiert/füllt beim Schreiben die Mandantenkennung; EntityBuilder implementiert `ITenantScope` automatisch für Geschäftsklassen, die eine Spalte `TenantId` enthalten. |
| Details | Siehe `Doc/数据权限.md` und `Doc/权限管理.md` für Einzelheiten. |

</details>

<details>
<summary><b>Konfiguration für mehrere Datenbanken</b> (4)</summary>

| Fähigkeit | Wesentliche Merkmale |
| --- | --- |
| SQLite als Standard | SQLite ist der Standard für die Entwicklung (ohne Konfiguration). |
| Verbindungseinstellungen | Beim Deployment `XCode_{ConnName}` in der Konfigurationsdatei oder in Umgebungsvariablen konfigurieren. |
| Provider-Kennung | Die Verbindungszeichenfolge muss die Provider-Kennung enthalten (zum Beispiel: `provider=MySql;server=...;user=...;******;database=...;`). |
| Mehrere Verbindungen | Mehrere Verbindungsnamen (ConnName) können im selben Prozess gemeinsam verwendet werden. |

</details>

### Anwendungsbeispiele

#### Dynamische Bedingungen und Paging

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### Bestimmte Felder aktualisieren (umgeht den Cache; für den regulären Einsatz nicht empfohlen)

```csharp
UserInfo.Update(UserInfo._.UserName == "Anna Weber" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### Eigene Sortierung und Spaltenprojektion

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### Indizes und generierte Methoden

Indizes zum Modell hinzufügen:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

Nach der Neugenerierung erscheinen `FindByUserName` sowie Hilfsmethoden für kombinierte Bedingungen / Search-Vorlagen automatisch.

Strategie für den Entitäts-Cache: bei `Meta.Session.Count < 1000` die Suche in der In-Memory-Auflistung verwenden; andernfalls auf die Datenbank oder den Einzelobjekt-Cache zugreifen.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### Sharding-Beispiel

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // anpassbare Richtlinie für den Datenbanknamen
    TablePolicy = "{0}_{1:yyyyMMdd}", // Vorlage für den Tabellennamen
    Step = TimeSpan.FromDays(1)
};
```

Der gesamte übrige Code wie Insert / Query bleibt unverändert und wird automatisch an die passende Datumstabelle geroutet.

#### Ursprüngliche Beispiele (beibehalten)

<details>
<summary><b>Ursprüngliche CRUD- und komplexe Abfragebeispiele</b></summary>

##### Erstellen, Lesen, Aktualisieren, Löschen

```csharp
var user = new UserInfo();
user.UserName = "Hans Müller";
user.Password = "123456";
user.Age = 18;
user.Insert();
Console.WriteLine("Neuer Datensatz eingefügt, Benutzer-ID: " + user.Id);

var u = UserInfo.FindById(1);
u.UserName = "Hans Müller";
u.Password = "123456";
u.Age = 19;
u.Update();

u = UserInfo.FindById(1);
Console.WriteLine($"Benutzer-ID={u.Id}, Alter aktualisiert auf: {u.Age}");
```

##### Komplexe Abfrage

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Hans Müller" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### Benchmarks

| Fähigkeit | Kennzahl (typische Umgebung) | Hinweise |
| ---- | ---------------- | ---- |
| Insert auf einer Maschine | bis zu ~890k TPS | Kombinationstests aus Batch / Cache + SQLite / RAM-Disk |
| Abfrage auf einer Maschine | bis zu ~1,8 Milliarden QPS | Szenarien mit kleinen Tabellen + Entitäts-Cache / Einzelobjekt-Cache |
| Datenmenge pro Tabelle | zig Milliarden im Produktivbetrieb | Paging- + Sharding-Strategien |

> Die tatsächliche Leistung hängt von Datenbanktyp / Hardware / Sharding-Strategie / Cache-Trefferrate ab.

### FAQ

- Warum ist der erste Count schnell? `Meta.Count` nutzt Systemindizes; SQLite nimmt möglicherweise zuerst das Identity-Maximum und verfeinert asynchron.
- Wie schnell ist der Cache nach einer Aktualisierung konsistent? Schreibvorgänge im aktuellen Prozess werden sofort wirksam; prozessübergreifend muss man auf den Cache-Ablauf warten oder eine aktive Invalidierungsstrategie verwenden.
- Lässt sich die automatische Migration deaktivieren? `Migration=Off` setzen (global oder pro Tabelle) oder je nach Bedarf ReadOnly/On/Full verwenden.
- Komplexe Abfragen über mehrere Tabellen? Empfohlen sind mehrere Einzeltabellen-Abfragen + In-Memory-Verknüpfung (bei Cache-Treffern schneller und strukturell klarer).

## Dokumentation

- [XCode-Dokumentationsnavigation](Doc/XCode文档导航.md): vollständiger Dokumentindex, nach Modulen gruppiert
- [XCode-Benutzerhandbuch](Doc/XCode使用手册.md): durchgängige Einführung in die Anwendung
- [Architekturdesign](Doc/架构设计.md): Schichtung, Komponenten und zentrale Designentscheidungen
- [Mehrsprachige Lokalisierung](Doc/多语言本地化.md): Nachrichtenmodell, Sprachtabellen und Laufzeitüberschreibungen
- Online-Dokumentation: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): Versionshistorie

## Mitwirken

### Build und Test

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- Neue Testfälle unter `XUnitTest.XCode` ergänzen; performancebezogene Vorschläge sollten Benchmarks oder Erläuterungen enthalten.
- Die Repository-Konventionen einhalten (Strong Naming, Multi-TFM, XML-Kommentare, bedingte Kompilierung).
- Änderungen an öffentlichen APIs erfordern eine Migrationsstrategie (Obsolete → Entfernung).

### Veröffentlichung

Ein Tag mit Präfix `v` pushen (zum Beispiel `v2026.1018`), um `.github/workflows/publish.yml` auszulösen. Der Workflow packt XCode, XCodeTool und die Provider-Pakete (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`) und pusht sie zu NuGet.org und GitHub Packages.

### Feedback

- Issues / PRs sind willkommen: Performance-Optimierung / neue Datenbank-Provider / Dokumentationsverbesserungen.
- Vor dem Einreichen sicherstellen, dass `dotnet build` und die relevanten Unit-Tests durchlaufen; die Repository-Konventionen für Codestil und Commit-Nachrichten einhalten.
- Fehler und Vorschläge über [Issue](https://github.com/NewLifeX/NewLife.XCode/issues) melden; Stars und PRs sind willkommen.

## Ökosystem-Karte

NewLife ist ein geschichtetes Ökosystem aus Open-Source-Projekten, die jeweils eigene Versionen und Release-Zyklen haben. Die folgende Karte ist in allen NewLife-Repositories wortgleich; jedes Projekt verlinkt auf sein Repository und das zugehörige NuGet-Paket.

| Projekt | Funktion | Downloads |
| --- | --- | --- |
| **Grundlagen** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Die grundlegende Kernbibliothek des NewLife-Ökosystems: einheitlich für Protokollierung, Konfiguration, Caching, Netzwerk, Serialisierung, Zeitplanung und APM-Tracing – auf hohe Leistung und wenige Allokationen ausgelegt. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Hochleistungs-Datenmiddleware für .NET: mehrstufiges Caching, automatisches Sharding von Tabellen und Datenbanken sowie stark typisierte Abfragen tragen Einzeltabellen mit Dutzenden Milliarden Zeilen und sind mit Dutzenden Datenbanken kompatibel. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Hochleistungs-Netzwerkbibliothek für .NET mit TCP/UDP und SRMP; auf einer Maschine gemessen 1,77 Mio. pps und 4 Mio. langlebige Verbindungen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Einheitliches .NET-Framework für Fernkommunikation: über SRMP, HTTP und WebSocket für RPC, Streaming-Push, Gerätebefehle und automatische Updates. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Plattformübergreifendes Service-Framework für lang laufende .NET-Anwendungen: installiert Programme als Systemdienst und bietet Start/Stopp, Überwachung, Neustart und Selbstheilung aus einer Hand. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | dotnet-new-Vorlagen für NewLife-Projekte: Verwaltungsbackend, WebApi, Datenschicht, Hintergrundaufgaben, Systemdienste und Netzwerkdienste. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Datenspeicher & Messaging** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Hochleistungs-Redis-Client für .NET: Latenz im Mikrosekundenbereich, integrierter Verbindungspool und Nachrichtenwarteschlangen; angepasst an Redis-Dienste von Alibaba Cloud, Tencent Cloud und Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Vollständig verwalteter RocketMQ-Client für .NET: Anbindung über Remoting und gRPC, ohne Abhängigkeiten von Drittanbietern; geeignet für Apache RocketMQ und Message-Queue-Dienste mehrerer Clouds. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | MQTT-Implementierung ohne Abhängigkeiten von Drittanbietern: Client und Broker in einem Paket, MQTT 3.1 bis 5.0, mit Cluster, Bridging und Regelwerk ab Werk. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Hybride Datenbank in reinem C#: läuft eingebettet oder im Netzwerk; eine Engine vereint relationale, Zeitreihen-, Nachrichtenwarteschlangen- und Schlüssel-Wert-Speicherung. Für Backup und Umzug genügt eine Ordnerkopie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | MySQL-ADO.NET-Treiber in reinem C#, ohne Abhängigkeiten von Drittanbietern: gepipelte Batch-Schreibvorgänge und durchgängige Asynchronität erhöhen den Durchsatz; Unterstützung für XCode und EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | TDengine-ADO.NET-Treiber in reinem C#: wählt anhand der Adresse automatisch REST, WebSocket oder natives RPC; die beiden erstgenannten Varianten benötigen keine lokalen dynamischen Bibliotheken. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | ADO.NET-Treiber in reinem C#, ohne Abhängigkeiten von Drittanbietern: ein Paket für PrestoDB und Trino, vorrangig an XCode angepasst, mit Unterstützung für schreibgeschütztes EF Core/EF6. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & verteilt** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Schnelle Infrastruktur für .NET-Verwaltungsbackends: einmal die Entität definiert, erhält man eine Administrationsoberfläche mit Benutzerrechten und Standard-APIs; SSO, OAuth-Server und Mandantenfähigkeit sind integriert. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Frontend-Theme für Cube auf Vue 3 + Element Plus: Sobald das Backend Controller und Feldmetadaten definiert, stehen nutzbare CRUD-Seiten bereit; partielle Überschreibungen und Micro-Frontend-Montage werden unterstützt. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Frontend-Theme für Cube auf React 19 + Ant Design 6: erzeugt Listen und Formulare aus den Feldmetadaten des Backends; zusammen mit NewLife.Cube genügt das Referenzieren der Pakete für ein vollständiges Verwaltungsbackend. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Bündelt Registrierung/Discovery, Konfiguration, Überwachung, Releases und Gateway einer verteilten Anwendung in einer Plattform: zwei Zeilen Code in der Anwendung und ein Agent pro Knoten genügen zur Anbindung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Reine .NET-Plattform für verteilte Aufgabenplanung und Echtzeit-Datenverarbeitung: teilt große Aufgaben in parallele Shards, wiederholt Fehlschläge automatisch; in der Fachlogik genügt ein Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **KI, Oberfläche & Vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Open-Source-KI-Basisbibliothek für .NET: einheitliches IChatClient-Interface für 47 Modellanbieter, mit Funktionsaufrufen, MCP, Multimodalität und Multi-Agent-Unterstützung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Open-Source-Webchat-System und KI-Gateway auf Basis von NewLife.AI: Unterhaltungen mit mehreren Modellen sowie Skill- und Verbrauchsverwaltung; eigenständig bereitstellbar oder in ASP.NET Core einbettbar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Vollständig verwaltete .NET-Grundbibliothek für Bilder: mehrformatige Kodierung und Dekodierung, Pixelverarbeitung und 2D-Rendering ohne Grafikkomponenten des Systems; NativeAOT-fähig. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Plattformübergreifendes UI-Framework für industrielle HMI, Monitoring-Panels und souveräne Büroanwendungen: Die verwaltete Schicht liefert UI-Baum, Layout, Stile und Eingabe-Routing; native Brücken haben Vorrang, eigenes Zeichnen dient als Rückfallebene. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Bibliothek für visuelles Verstehen in .NET: macht aus Pixeln durchsuchbare und entscheidungsfähige Ergebnisse zu Text, Barcodes, Objekten und Gesichtern; die Erkennungs-Engine ist austauschbar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Machine-Learning-Bibliothek für tabellarische und streamende Daten in .NET: In vier Schritten – Daten abrufen, trainieren, speichern, vorhersagen – werden Fachtabellen zu einsatzfähigen Modellen; über ONNX lassen sich extern trainierte Ergebnisse wiederverwenden. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Industrie & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | IoT-Standardbibliothek: definiert einheitliche Treiberschnittstellen, Gerätemodelle und Transportverträge, entkoppelt IoT-Plattformen von Hardwaretreibern und liefert allgemeine Treiber für serielle Schnittstellen, TCP, HTTP und mehr. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Modbus-Protokollbibliothek für die Industrie: Master und Slave, 19 Funktionscodes und die Übertragungsarten TCP, UDP, RTU und ASCII; aufeinanderfolgende Adressen lassen sich für die Batch-Erfassung zusammenfassen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Siemens-S7-Protokollbibliothek: rein verwalteter Zugriff auf die Reihen S7-200 bis S7-1500, Lesen und Schreiben von DB- sowie Ein- und Ausgangsbereichen, integrierter SPS-Simulator und Einsatz als Standard-IoT-Treiber. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Omron-SPS-Protokollbibliothek: über FINS/TCP, FINS/UDP und HostLink für Geräte mit Netzwerk- oder serieller Schnittstelle; ohne Abhängigkeiten von Drittanbietern werden Speicherbereiche gelesen, geschrieben und Geräte überwacht. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Kommunikationsbibliothek für Mitsubishi-SPS: über serielles FxLinks sowie MC- und SLMP-Ethernet-Frames für die Reihen FX, Q, iQ-R und weitere; rein verwaltet und ohne kommerzielle Lizenzbibliotheken. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Kommunikationstreiber für Schneider-SPS: liest und schreibt native Adressen wie %MW, %M, %I und %QW über Modbus TCP; tagbasiertes Lesen und Schreiben sowie automatische Typumwandlung kapseln die Protokolldetails. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | OPC-UA- und OPC-DA-Treiber: vereinheitlicht beide OPC-Servertypen unter einer Schnittstelle zum Lesen und Schreiben von IoT-Punkten; Ergebnisse enthalten Qualitätskennzeichen und Zeitstempel, gedacht für Prozesssteuerung und Datenerfassung in der Fertigung. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet/IP-Protokollstack für die Gebäudeautomation: rein verwaltete Geräteerkennung, Eigenschafts-Lese- und Schreibzugriffe, COV-Änderungsabonnements und Alarmbehandlung; Client und Server in einem, einsetzbar als IoT-Plattformtreiber. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Kompletter LoRaWAN-Netzwerk- und Anwendungsserver in reinem C#: bindet Semtech-Gateways an und übernimmt OTAA-/ABP-Registrierung, Downlink-Planung für Class A/C sowie Datenpersistenz. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Leichtgewichtige IoT-Plattform und Edge-Gateway: sammelt Gerätedaten über NewLife.IoT-Treiber, meldet per HTTP/MQTT nach oben und sendet Steuerbefehle; dient als Grundgerüst für eigene Plattformen. | — |
| **Fahrzeugtelemetrie** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Kompletter JT/T-808-Pfad für Fahrzeugortung und -überwachung: alle drei Protokollversionen 2011/2013/2019 mit über 70 Nachrichtenkörpern sowie TCP-Gateway, Web-Verwaltung und konsumierende Dienste. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | JT/T-809-Protokoll für die Kopplung von Transportaufsichtsplattformen: Client und Server für über- und untergeordnete Plattformen, verschlüsselte Verbindungen und Geschäftsnachrichten der drei Versionen 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T-1078-Fahrzeugvideoprotokoll: parst RTP und remuxt zu FLV/fMP4; bietet TCP/UDP-Anbindung, Live-Streaming per HTTP/WebSocket sowie Wiedergabe von Aufzeichnungen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Domänenkomponenten** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Open-Source-Bibliothek für Office-Dokumente in .NET: liest und schreibt Excel, Word, PPT, PDF und weitere Formate ohne externe Abhängigkeiten; für KI-gestützte Bearbeitung mit Struktur-Snapshots und Anker-Patches. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Plattformübergreifende Audiobibliothek für .NET: Codecs, DSP, Sprachvorverarbeitung und Container-Lese-/Schreibzugriffe, vorrangig rein verwaltet; die Signalverarbeitungskette lässt sich frei kombinieren. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | .NET-Videobibliothek für IoT-Überwachung und Echtzeit-Streaming: eine Frame-basierte API bündelt Codecs, Container und Streaming-Einspeisung; deckt Szenarien wie ONVIF und GB/T 28181 ab. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Ein IMap-Interface vereint geografische Dienste wie Baidu, AMap, Tencent und Tianditu; eingebaut sind Koordinatenumrechnung und ein Circuit-Breaker für mehrere Schlüssel, sodass ein Anbieterwechsel ohne Codeänderung möglich ist. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | IPv4-Zuordnungsdatenbank für den Servereinsatz: offline per speichergemappter binärer Suche ohne Laden der gesamten Tabelle, online optional mit Cache; die Datendatei wird automatisch aktualisiert. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Offline-Bibliothek chinesischer Feiertage für Anwesenheit, Schichtplanung und Abrechnung: enthält Feiertage und Ausgleichstage vergangener Jahre, kann künftige Jahre ableiten und liefert Mondkalender sowie die 24 Solarterme. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Werkzeuge & Produkte** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Plattformübergreifende Offline-Werkzeugkiste für Entwickler und Betrieb: bündelt Codegenerierung, Debuggen von Netzwerk und Industriegeräten, Ver- und Entschlüsselung, reguläre Ausdrücke und Textverarbeitung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Bibliothek zur Steuerung der Ausführungsreihenfolge von xUnit-Tests: Tests laufen in Quellcode-Reihenfolge oder nach Priorität über das TestOrder-Attribut, sodass voneinander abhängige Fälle wie vorgesehen ausgeführt werden. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Host für Proxyserver: Ein Prozess betreibt gleichzeitig NAT-Portweiterleitung sowie HTTP-Forward- und -Reverse-Proxy; als Systemdienst installierbar, mit Hot Reload der Konfiguration und NativeAOT-Unterstützung. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Sofort einsetzbare selbst gehostete Git-Plattform: unterstützt öffentliche und private Repositorys sowie Rechte auf Team- und Personenebene; Code-Browser, Blame-Überprüfung und Betriebsprotokollierung sind integriert. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | .NET-Laufzeitinstaller, der sich aus älteren Hosts starten lässt: wählt je nach System automatisch eine LTS- oder STS-Version und installiert sie still; deckt auch ältere Windows- und Linux-Systeme ab. | — |

> Die Badges zeigen das Haupt-NuGet-Paket jedes Projekts; bei OPC werden UA und DA nebeneinander aufgeführt. Weitere Theme-, Erweiterungs- und Satellitenpakete stehen auf den jeweiligen NuGet-Seiten. Weitere hier nicht aufgeführte Komponenten (Office-Erweiterungen, Protokolltreiber, Themes und mehr) sind in der [NewLifeX-Organisation](https://github.com/NewLifeX) und auf [newlifex.com](https://newlifex.com) zu finden.

## Team

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

NewLife wurde 2002 gegründet und widmet sich seit mehr als zwei Jahrzehnten dem .NET-, IoT- und KI-Ökosystem. Das Team verantwortet fast 100 Open-Source-Projekte, davon 48 Hauptprojekte in der Ökosystem-Karte. Unser Leitspruch lautet: „Lernen kennt kein Dienstalter – wer es beherrscht, wird zum Lehrmeister“.

Die Open-Source-Projekte decken die Bereiche Energie, Logistik und Paketzustellung, Gesundheitswesen, Automobilelektronik, Industrieautomation, Bildung, grenzüberschreitenden E-Commerce, Unternehmensführung, Internet, Big Data und souveräne IT ab und liefern für diese Branchen integrierte Hard- und Softwarelösungen.

Die Open-Source-Komponenten wurden auf NuGet insgesamt <!--nuget-total:start-->6.97M<!--nuget-total:end--> Mal heruntergeladen (gesamtes Ökosystem, Stand 2026-12).

Website: https://newlifex.com · Open-Source-Organisation: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>WeChat-Offizieller Account: 智能大石头 (zum Folgen scannen)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lizenz

MIT, vollständig offen. Kommerzielle Nutzung / Änderung / Weitergabe sind erlaubt (für private Deployments darf „NewLife“ durch die eigene Unternehmensmarke ersetzt werden). Das Strong-Name-Zertifikat `newlife.snk` ist integriert.

> Wenn dieses Projekt Ihnen hilft, geben Sie ihm bitte einen Star, teilen Sie es mit Ihrem Team oder senden Sie Verbesserungsvorschläge per Issue/PR.
