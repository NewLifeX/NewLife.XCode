# NewLife.XCode - Middleware dati / Super ORM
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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ Questa traduzione potrebbe essere obsoleta, inclusa la sua struttura; fa fede il [README inglese](README.md).

**NewLife.XCode** è un middleware dati .NET ad alte prestazioni incentrato su «CRUD + prestazioni estreme + dati massivi». Include caching multilivello, modellazione/migrazione automatica, sharding, query fortemente tipizzate e migrazione tra database. Supporta MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network (database virtuale) / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner e altri ancora; i motori compatibili con i protocolli MySQL e PostgreSQL (TiDB / Doris / StarRocks / openGauss / Redshift e altri) riutilizzano quegli stessi provider. Le distribuzioni in produzione raggiungono decine di miliardi di righe per tabella, e la velocità di interrogazione può raggiungere miliardi di QPS (con strategie di caching).

Documentazione: https://newlifex.com/xcode   Gruppi QQ della community: 1600800 / 1600838

**Indice**: [Avvio rapido](#avvio-rapido) · [Perché XCode](#perché-xcode) · [Funzionalità principali](#funzionalità-principali) · [Mappa dell'ecosistema](#mappa-dellecosistema) · [Documentazione](#documentazione) · [Contribuire](#contribuire) · [Team](#team) · [Licenza](#licenza)

## Database supportati

XCode raggiunge ogni database tramite un pacchetto driver ADO.NET separato. Installa il pacchetto corrispondente al tuo database; se un driver manca, il messaggio di errore indica anche il pacchetto da aggiungere. Sono integrati **33 provider di protocollo di comunicazione** — relazionali, embedded, serie temporali, colonnari, documentali, federati e data warehouse cloud — che coprono **55 database** in totale: 33 provider dedicati più **22 database compatibili con il protocollo** che riutilizzano il provider MySQL, PostgreSQL o Prometheus.

| Database | Provider | Pacchetto driver NuGet | Tipo |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | Relazionale |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | Relazionale |
| PostgreSQL | `PostgreSQL` | `Npgsql` | Relazionale |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | Relazionale |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | Embedded |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | Relazionale |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | Relazionale |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | Relazionale |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | Relazionale |
| Kingbase | `KingBase` | `Kdbndp` | Relazionale |
| HighGo | `HighGo` | `Nhgdb` | Relazionale |
| VastBase | `VastBase` | `Npgsql` | Relazionale |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | Relazionale |
| Hana | `Hana` | `Sap.Data.Hana` | In-memory |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | Multi-modello |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | Colonnare |
| Vertica | `Vertica` | `Vertica.Data` | Colonnare |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | Colonnare |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | OLAP embedded |
| Snowflake | `Snowflake` | `Snowflake.Data` | Data warehouse cloud |
| Teradata | `Teradata` | `Teradata.Client.Provider` | Data warehouse cloud |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | Cloud |
| TDengine | `TDengine` | NewLife.TDengine | Serie temporali |
| InfluxDB | `InfluxDB` | Integrato | Serie temporali |
| OpenTSDB | `OpenTSDB` | Integrato | Serie temporali |
| IoTDB | `IoTDB` | Integrato | Serie temporali |
| Prometheus | `Prometheus` | Integrato | Serie temporali |
| MongoDB | `MongoDB` | `MongoDB.Driver` | Documentale |
| Presto | `Presto` | `NewLife.Presto` | Federato |
| Trino | `Trino` | `NewLife.Presto` | Federato |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | Embedded / rete |
| SonnetDB | `SonnetDB` | `SonnetDB` | Embedded / remoto |
| Network | `Network` | Integrato | Virtuale |

I database compatibili con il protocollo non richiedono un nuovo provider; il nome del provider nella stringa di connessione seleziona l'alias integrato:

| Database | Provider riutilizzato | Alias del provider nella connessione |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (modalità MySQL) | `MySql` | `oceanbase` |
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

Lo stesso catalogo è disponibile a runtime tramite `DatabaseProducts.All`; `DatabaseProducts.ProtocolCount` e `DatabaseProducts.Count` restituiscono i due totali. I provider Access e SqlCe sono mantenuti ma disabilitati.

## Avvio rapido

### Installazione

Riferimento NuGet (qualsiasi progetto):

```
dotnet add package NewLife.XCode
```

Oppure usa lo scaffolding del template:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> Il certificato strong-name è integrato (newlife.snk); puoi ricompilare per un framework aziendale privato.

### Definire il modello (db.xml)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Tables Version="1.0" Output="MyEntity" NameSpace="Model" BaseClass="Entity" ConnName="DB">
  <Table Name="UserInfo" Description="Informazioni utente">
    <Columns>
      <Column Name="Id" DataType="Int32" Identity="True" PrimaryKey="True" Description="Id membro" />
      <Column Name="UserName" DataType="String" Nullable="False" Description="Nome membro" />
      <Column Name="Password" DataType="String" Nullable="False" Description="Password membro" />
      <Column Name="Age" DataType="Int32" Description="Età membro" />
    </Columns>
  </Table>
</Tables>
```

### Generare le classi di entità

- Scarica xcodetool.exe nella directory e fai doppio clic, oppure esegui: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- Genera: 用户信息.cs (classe dati, sovrascritta) + 用户信息.Biz.cs (classe di business, non sovrascritta).

### CRUD

```csharp
using XCode;

var user = new UserInfo { UserName = "Mario Rossi", Password = "123456", Age = 18 };
user.Insert();
Console.WriteLine("Nuovo record inserito, id utente: " + user.Id);

var u2 = UserInfo.FindById(user.Id);
u2.Age = 19;
u2.Update();

var list = UserInfo.FindAll(UserInfo._.Age > 10 & UserInfo._.UserName == "Mario Rossi");
UserInfo.FindById(user.Id)?.Delete();
```

> Quando usi le cache: meno di 1000 entità → cache dell'intera tabella; altrimenti usa query normali / cache a oggetto singolo.

## Perché XCode

- **Sviluppo interno e originale**: sviluppato interamente in Cina senza componenti di terze parti, sotto pieno controllo e con manutenzione a lungo termine.
- **Semplicità**: il 90% degli scenari di business richiede solo operazioni su entità a singola tabella, senza SQL scritto a mano.
- **Compatibile con Dapper**: esegue query SQL arbitrarie e le mappa su qualsiasi modello di entità; pienamente compatibile con l'uso di Dapper, con in più caching, separazione lettura/scrittura e tracciamento.
- **Prestazioni estreme**: caching multilivello sul percorso critico + ottimizzazione batch + join in memoria; la velocità delle query può essere molto superiore a quella di SQL grezzo.
- **Dati massivi**: strategie native di paginazione e sharding; i progetti in produzione raggiungono decine di miliardi di righe per tabella; gli algoritmi di paginazione si adattano a più database.
- **Stabile e maturo**: oltre 20 anni di evoluzione e un'ampia validazione in produzione; mantiene la compatibilità con le versioni più vecchie di .NET Framework (da net45).
- **Migrazione automatica**: modello/entità è lo schema; i nuovi campi vengono sincronizzati automaticamente al deployment, senza script SQL aggiuntivi.
- **Evoluzione distribuita**: strategie native di sharding per tabella / tempo / chiave primaria per una suddivisione e uno scale-out senza attriti.
- **Pluggable**: astrazione DAL + provider separati; sono supportati adattatori di database personalizzati.

## Funzionalità principali

<details>
<summary><b>Modellazione e generazione di codice</b> (5)</summary>

| Funzionalità | Caratteristiche principali |
| --- | --- |
| Modello XML (Tables/Columns/Indexes) | Il modello è l'unica fonte di verità; gli attributi coprono indici, vincoli di unicità, valori predefiniti, descrizioni e proprietà estese. |
| Generatore di codice | `xcodetool` (tool globale / exe) oppure il template T4 di Visual Studio trasformano il modello XML in classi di entità. |
| Classe dati (`.cs`) | Sovrascritta a ogni generazione; contiene i campi e le query di base. |
| Classe di business (`.Biz.cs`) | Non viene sovrascritta dopo la prima generazione; inserisci qui la logica personalizzata. |
| Metodi generati automaticamente | Indici e colonne producono automaticamente metodi di supporto `FindByXxx` / `Search` e relativi template. |

</details>

<details>
<summary><b>Runtime delle entità e DAL</b> (7)</summary>

| Componente | Responsabilità |
| --- | --- |
| `IEntity` / `Entity` | Modello di dominio ricco che incapsula campi, validazione e ciclo di vita. |
| `IEntityOperate` | Punto di ingresso statico per le operazioni (Find / FindAll / Query, ecc.). |
| `EntityFactory` | Factory della cache dei metadati delle entità. |
| `EntitySession` (`Meta.Session`) | Contesto di un'entità su una specifica connessione/tabella, con cache/statistiche a livello di sessione. |
| `Meta` | Contesto statico dell'entità (schema della tabella, campi, cache, policy di sharding, ecc.). |
| `DAL` / `IDatabase` / `IDbSession` | Accesso unificato al database e operazioni sui metadati. |
| `CheckTables()` | Verifica e sincronizza lo schema all'avvio/al primo accesso, in modo asincrono o sincrono secondo necessità. |

</details>

<details>
<summary><b>DSL di query</b> (8)</summary>

| Capacità | Caratteristiche principali |
| --- | --- |
| LINQ `IQueryable<T>` (v12.0) | `Entity<T>.Query` restituisce `IQueryable<T>` e supporta operazioni LINQ standard come `Where/OrderBy/Skip/Take/Count/First/ToList`. |
| Query fluent `DAL.Select<T>()` (v12.1) | `DAL.Select<T>()` restituisce un `IQueryable<T>` legato alla connessione corrente, con chiamate fluent completamente concatenabili `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| Proprietà di navigazione (v12.1) | L'API Fluent `HasOne`/`HasMany` configura le relazioni di navigazione; `Include` costruisce i percorsi e carica in batch; `SelectBuilder` supporta JOIN tra relazioni di navigazione. |
| Condizioni inline `WhereIf` | `Query.WhereIf(condition, predicate)` e `FindAllWhereIf` abilitano filtri dinamici. |
| `WhereExpression` | Composizione concatenabile di espressioni con `&` / `\|` / `Contains` / `Between` / `Like`. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | Punti di ingresso delle query, con paginazione integrata in `PageFindAll`. |
| `Pager` / `PageParameter` | Trasporta paginazione, ordinamento, statistiche `TotalCount` ed estensioni dell'ambito dati. |
| Funzioni finestra (v12.0) | `SelectBuilder.Window` + `WindowFunction` supportano ROW_NUMBER/RANK/DENSE_RANK e funzioni finestra di aggregazione. |

</details>

<details>
<summary><b>Sistema di cache multilivello</b> (6)</summary>

Pensato per carichi con molte letture e poche scritture:

| Cache | Caratteristiche principali |
| --- | --- |
| `Meta.Count` | Cache veloce del numero di righe (usa gli indici di sistema quando sono più di 1000; SQLite usa Max(identity) più una compensazione esatta asincrona). |
| `EntityCache` (`Meta.Cache.Entities`) | Cache dell'intera tabella (consigliata per tabelle piccole con meno di 1000 righe; vietata oltre 10000 righe). |
| `SingleCache` (`Meta.SingleCache[key]`) | Cache a oggetto singolo a livello di dizionario per chiave primaria/alternativa; adatta a ricerche puntuali frequenti come quelle sugli utenti. |
| Politica di scadenza | 60 s per impostazione predefinita. Le letture scadute restituiscono subito dati obsoleti + aggiornamento asincrono. Le scritture invalidano/aggiornano subito le cache. |
| Gestione delle transazioni | All'interno di una transazione le modifiche si accumulano; dopo commit/rollback le cache vengono svuotate o ripristinate in modo uniforme. |
| Cache di secondo livello (v12.0) | `CacheInvalidator.Provider` inserisce Redis e coordina l'invalidazione della cache delle entità tra processi tramite un meccanismo di versione. |

</details>

<details>
<summary><b>Reverse engineering e migrazione</b> (3)</summary>

| Capacità | Caratteristiche principali |
| --- | --- |
| Reverse engineering dello schema | Crea/modifica in reverse schemi di tabelle e indici a partire dalle entità, mantenendoli automaticamente coerenti. |
| Policy di migrazione per entità | La configurazione `Migration` a livello di tabella (attributo `Table` del modello / `[BindTable]` / override di avvio `TableItem`) controlla la strategia di reverse engineering di ogni entità (Off / ReadOnly / On / Full). |
| Estrazione del modello e migrazione tra database | Supporta l'estrazione del modello da qualsiasi database + la migrazione dei dati tra database (con lo strumento complementare DataMigration). |

</details>

<details>
<summary><b>Sharding (ShardPolicy)</b> (3)</summary>

| Capacità | Caratteristiche principali |
| --- | --- |
| Astrazione `ShardPolicy` | Esempio `TimeShardPolicy`: nome tabella Table_yyyyMMdd per data. |
| Routing trasparente | Il codice di business continua a chiamare Find / Insert / Update e non si occupa del nome effettivo della tabella. |
| Strategie personalizzate | Strategie personalizzabili per hash della chiave primaria / tempo / intervallo. |

</details>

<details>
<summary><b>Transazioni e coerenza della cache</b> (3)</summary>

| Scenario | Caratteristiche principali |
| --- | --- |
| Scritture non transazionali | Le scritture fanno scadere immediatamente le cache correlate e le ricostruiscono in modo asincrono, tentando inoltre di aggiornare direttamente gli oggetti in memoria per la coerenza lettura/scrittura. |
| Commit | All'interno di una transazione le cache dell'intera tabella non vengono svuotate; solo gli oggetti coinvolti vengono modificati localmente; dopo il commit vengono svuotate o aggiornate in modo uniforme. |
| Rollback | Al rollback, le modifiche effettuate all'interno della transazione vengono annullate. |

</details>

<details>
<summary><b>Ottimizzazioni delle prestazioni</b> (6)</summary>

| Tecnica | Caratteristiche principali |
| --- | --- |
| Caching multilivello | Tiene le query più frequenti lontane dal database. |
| Scritture batch | Fonde operazioni su più campi e più record (ottimizzazione interna). |
| Algoritmi di paginazione | Sceglie la strategia ottimale per database/versione. |
| Lazy/asincrono | Conteggi di righe, controlli del modello e aggiornamenti della cache possono essere tutti eseguiti in modo asincrono. |
| Cache di reflection / accelerazione tramite delegate | Pre-riscalda gli accessor delle proprietà delle entità. |
| Associazione in memoria | Mette prima in cache la tabella principale, poi esegue «pseudo join» in memoria. |

</details>

<details>
<summary><b>Ambito dati e multi-tenancy</b> (5)</summary>

| Capacità | Caratteristiche principali |
| --- | --- |
| Ambito dati | Controllo degli accessi ai dati a livello di riga con cinque ambiti: «Tutti / Reparto e sottoreparti / Reparto / Solo propri / Personalizzato». |
| Collegamento dell'ambito | `DataScopeContext` + `DataScopeFilter` applicano i filtri di query, impostano la titolarità predefinita all'inserimento e validano in aggiornamento/eliminazione; l'alias di compatibilità `DataScopeInterceptor` mappa sulla pipeline dei filtri. |
| Opt-in per entità | Le entità implementano `IUserScope` / `IDepartmentScope` / `IDataScope`; i responsabili di reparto sono inclusi automaticamente nell'ambito visibile e i propri dati sono sempre accessibili. |
| Multi-tenancy | Dopo che un'entità implementa `ITenantScope`, `TenantFilter` aggiunge i filtri del tenant alle query, valida/compila l'identificativo del tenant in scrittura e copre le scritture batch e condizionali; le letture dalla cache ignorano i filtri; l'alias di compatibilità `TenantInterceptor` mappa sulla pipeline dei filtri, ed EntityBuilder implementa automaticamente `ITenantScope` per le classi di business che contengono una colonna `TenantId`. |
| Dettagli | Vedi `Doc/实体过滤器（IEntityFilter）.md`, `Doc/插件化架构.md`, `Doc/数据权限.md` e `Doc/权限管理.md` per i dettagli. |

</details>

<details>
<summary><b>Configurazione multi-database</b> (4)</summary>

| Capacità | Caratteristiche principali |
| --- | --- |
| SQLite come impostazione predefinita | SQLite è il default per lo sviluppo (zero configurazione). |
| Impostazioni di connessione | In fase di deployment, configura `XCode_{ConnName}` nel file di configurazione o nelle variabili d'ambiente. |
| Identificativo del provider | La stringa di connessione deve includere l'identificativo del provider (ad esempio: `provider=MySql;server=...;user=...;******;database=...;`). |
| Connessioni multiple | Più nomi di connessione (ConnName) possono essere usati insieme nello stesso processo. |

</details>

### Esempi di utilizzo

#### Condizioni dinamiche e paginazione

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### Aggiornamento di campi specifici (aggira la cache; non consigliato nell'uso normale)

```csharp
UserInfo.Update(UserInfo._.UserName == "Mario Rossi" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### Ordinamento personalizzato e proiezione delle colonne

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### Indici e metodi generati

Aggiungi indici al modello:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

Dopo la rigenerazione compaiono automaticamente `FindByUserName`, metodi di supporto per condizioni combinate e template Search.

Strategia della cache delle entità: quando `Meta.Session.Count < 1000`, usa le ricerche sulla raccolta in memoria; altrimenti ricorri al database o alla cache a oggetto singolo.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### Esempio di sharding

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // policy del nome del database personalizzabile
    TablePolicy = "{0}_{1:yyyyMMdd}", // template del nome della tabella
    Step = TimeSpan.FromDays(1)
};
```

Tutto il resto del codice, come Insert / Query, resta invariato e viene instradato automaticamente alla tabella datata corrispondente.

#### Esempi originali (mantenuti)

<details>
<summary><b>Esempi originali di CRUD e query complesse</b></summary>

##### Creazione, lettura, aggiornamento, eliminazione

```csharp
var user = new UserInfo();
user.UserName = "Mario Rossi";
user.Password = "123456";
user.Age = 18;
user.Insert();
Console.WriteLine("Nuovo record inserito, id utente: " + user.Id);

var u = UserInfo.FindById(1);
u.UserName = "Mario Rossi";
u.Password = "123456";
u.Age = 19;
u.Update();

u = UserInfo.FindById(1);
Console.WriteLine($"ID utente={u.Id}, età aggiornata a: {u.Age}");
```

##### Query complessa

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Mario Rossi" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### Benchmark

| Capacità | Metrica (ambiente tipico) | Note |
| ---- | ---------------- | ---- |
| Insert su singola macchina | fino a ~890k TPS | test combinati batch / cache + SQLite / RAM disk |
| Query su singola macchina | fino a ~1,8 miliardi di QPS | scenari con tabelle piccole + cache delle entità / cache a oggetto singolo |
| Volume di dati per tabella | decine di miliardi in produzione | strategie di paginazione + sharding |

> Le prestazioni effettive dipendono dal tipo di database / hardware / strategia di sharding / percentuale di cache hit.

### FAQ

- Perché il primo Count è veloce? `Meta.Count` usa gli indici di sistema; SQLite può prima prendere il massimo dell'identity e poi raffinare in modo asincrono.
- Quanto rapidamente la cache è coerente dopo un aggiornamento? Le scritture nel processo corrente si riflettono subito; tra processi occorre attendere la scadenza della cache o usare una strategia di invalidazione attiva.
- È possibile disattivare la migrazione automatica? Imposta `Migration=Off` (globalmente o per tabella), oppure usa ReadOnly/On/Full secondo necessità.
- Query complesse su più tabelle? Si consigliano più query su singola tabella + associazione in memoria (più veloci con cache hit e con una struttura più chiara).

## Mappa dell'ecosistema

NewLife è un ecosistema a livelli di progetti open source con versioni indipendenti. La mappa seguente è condivisa testualmente da ogni repository NewLife; ogni progetto rimanda al proprio repository e al pacchetto NuGet principale.

| Progetto | Funzione | Download |
| --- | --- | --- |
| **Fondamenta** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Logging, configurazione, caching, rete, serializzazione, pianificazione e tracciamento APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware dati: tabelle singole su scala di decine di miliardi di righe, sharding automatico, separazione lettura/scrittura, oltre 10 database. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Libreria di rete ad alte prestazioni: 1,77 M pps / 14,5 Gbps su una singola macchina (TCP 1KB, 2026-10), 4 M connessioni TCP persistenti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Comunicazione di protocollo e framework RPC per applicazioni client/server e dispositivi IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Installa applicazioni .NET come servizi di sistema operativo: servizi Windows e systemd di Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Modelli di progetto `dotnet new` per console, web, API, servizi, dati e IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Dati e messaggistica** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Client Redis con latenza in microsecondi, milioni di operazioni al secondo e code di messaggi integrate. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Client RocketMQ interamente gestito per Apache RocketMQ e Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Client e server MQTT, inclusa la connettività IoT di Alibaba Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Database ibrido in C#: embedded o in rete, relazionale, serie temporali, coda di messaggi e KV in un unico prodotto. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Driver MySql e livello di supporto basati sullo stack dati NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Driver ADO.NET TDengine interamente gestito con trasporti REST, WebSocket e RPC nativo, senza dipendenze native. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Driver ADO.NET Presto/Trino in puro C# senza dipendenze di terze parti e con integrazione dell'ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web e distribuzione** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Framework rapido per piattaforme di amministrazione: permessi, SSO, server OAuth e scaffolding CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Esempio front-end disaccoppiato per Cube: back-end WebAPI con Swagger e client React, Vue e Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Piattaforma di servizi distribuiti: gestione dei nodi, APM, centro di configurazione, registry e centro di rilascio. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Piattaforma di scheduling per attività distribuite e dati in tempo reale con sharding, nuovi tentativi e backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **IA e visione** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Client unificato per 46 provider LLM, più ChatAI, un'applicazione web di chat pronta all'uso. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Base di imaging interamente gestita: modello di pixel, contratti dei codec, disegno e metadati senza alcuna dipendenza nativa. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Algoritmi di visione: OCR, codici a barre, rilevamento di oggetti e riconoscimento facciale su NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Machine learning tabellare per .NET: trasforma tabelle di database e fogli Excel in modelli di previsione e classificazione distribuibili. | — |
| **Industriale e IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Libreria standard IoT che definisce contratti di protocollo e astrazioni dei dispositivi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Implementazione Modbus TCP/RTU/ASCII su NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Protocollo per PLC Siemens su NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Protocollo per PLC Omron su NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Protocollo per PLC Mitsubishi Melsec su NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Driver di comunicazione per PLC Schneider basato su Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Client OPC per l'accesso ai dati industriali. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Stack del protocollo BACnet per l'automazione degli edifici. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Protocollo LoRaWAN a basso consumo per connettività IoT a lungo raggio. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Piattaforma IoT open source leggera con gestione di gateway e dispositivi. | — |
| **Telematica veicolare** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Protocollo di posizionamento veicolare JT/T 808: oltre 70 corpi di messaggio, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protocollo piattaforma-piattaforma JT/T 809 per le autorità dei trasporti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Video a bordo veicolo JT/T 1078: parsing RTP, remuxing FLV/fMP4 e streaming live. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Componenti di dominio** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Un unico pacchetto per Excel, Word, PPT, PDF e oltre 15 formati di documento. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Audio multipiattaforma: codec, I/O dei dispositivi, DSP, container e streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Codec video, formati di container, elaborazione dei frame e streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Interfaccia unificata per Baidu, AMap, Tencent e Tianditu con geocodifica e conversione di coordinate. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Geolocalizzazione IPv4 con database offline mappato in memoria e fallback su API online. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Libreria per l'identificazione delle festività cinesi e dei giorni lavorativi compensati, con dati annuali integrati e supporto alle festività lunari, completamente offline. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Strumenti e prodotti** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Cassetta degli attrezzi per sviluppatori: rete, porta seriale, crittografia, regex, Modbus e MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Estensioni per gli unit test: classi base di test, test basati su dati e supporto alla dependency injection. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Sistema di gestione del codice sorgente Git ospitato autonomamente. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Installa automaticamente il runtime .NET corrispondente quando viene avviato da un host meno recente. | — |

> I badge mostrano il pacchetto principale di ogni progetto; i pacchetti di tema, estensione e satellite sono elencati nelle rispettive pagine NuGet. Gli oltre 30 pacchetti non elencati qui (FTP, estensioni Office, driver di protocollo e altro) sono disponibili nell'[organizzazione NewLifeX](https://github.com/NewLifeX) e su [newlifex.com](https://newlifex.com).

## Documentazione

- [Navigazione della documentazione XCode](Doc/XCode文档导航.md): indice completo dei documenti raggruppato per modulo
- [Manuale utente XCode](Doc/XCode使用手册.md): percorso d'uso end-to-end
- [Progettazione dell'architettura](Doc/架构设计.md): stratificazione, componenti e decisioni chiave di progettazione
- [Matrice di supporto dei database](Doc/数据库支持矩阵.md): motori supportati, driver ADO.NET e limiti di capacità
- [Localizzazione multilingue](Doc/多语言本地化.md): modello dei messaggi, tabelle delle lingue e override a runtime
- Documentazione online: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): cronologia delle versioni

## Contribuire

### Compilazione e test

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- Aggiungi i casi in `XUnitTest.XCode`; i suggerimenti sulle prestazioni dovrebbero includere benchmark o spiegazioni.
- Segui le convenzioni del repository (strong naming, multi-TFM, commenti XML, compilazione condizionale).
- Le modifiche alle API pubbliche richiedono una strategia di migrazione (Obsolete → rimozione).

### Rilascio

Esegui il push di un tag con prefisso `v` (ad esempio `v2026.1018`) per attivare `.github/workflows/publish.yml`. Il workflow crea i pacchetti XCode, XCodeTool e quelli dei provider (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`, `XCode.SonnetDB`) e li pubblica su NuGet.org e GitHub Packages.

### Feedback

- Issue / PR sono benvenute: ottimizzazione delle prestazioni / nuovi provider di database / miglioramenti alla documentazione.
- Prima di inviare, assicurati che `dotnet build` e gli unit test pertinenti abbiano esito positivo; segui le convenzioni del repository per lo stile del codice e i messaggi di commit.
- Segnala bug e suggerimenti tramite [Issue](https://github.com/NewLifeX/NewLife.XCode/issues); Star e PR sono benvenute.

## Team

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Fondato nel 2002, il team NewLife si occupa da più di due decenni dell'ecosistema .NET e IoT, mantiene quasi 100 progetti open source (44 dei quali sono il nucleo di questa mappa) e offre soluzioni integrate hardware e software per i settori energia, logistica, sanità, controllo industriale e internet. Il nostro motto è "l'apprendimento non ha anzianità — la padronanza conquista il rispetto".

I componenti open source sono stati scaricati <!--nuget-total:start-->6.48M<!--nuget-total:end--> volte da NuGet (a livello di ecosistema, al 2026-10).

Sito web: https://newlifex.com · Organizzazione open source: https://github.com/NewLifeX

<details>
<summary>Account ufficiale WeChat: 智能大石头 (scansiona per seguire)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licenza

MIT, completamente aperto. Sono consentiti uso commerciale / modifica / ridistribuzione (puoi sostituire «NewLife» con il marchio della tua azienda per distribuzioni private). Il certificato strong-name `newlife.snk` è integrato.

> Se questo progetto ti è utile, lascia una Star, condividilo con il tuo team o invia suggerimenti di miglioramento tramite Issue/PR.
