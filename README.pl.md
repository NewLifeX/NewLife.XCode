# NewLife.XCode – middleware danych / Super ORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ To tłumaczenie może być nieaktualne, w tym jego struktura; wiążące jest [angielskie README](README.md).

**NewLife.XCode** to wysokowydajne oprogramowanie pośredniczące do danych dla platformy .NET, skoncentrowane na „CRUD + ekstremalna wydajność + ogromne ilości danych”. Zawiera wielopoziomowe buforowanie, automatyczne modelowanie i migracje, fragmentowanie (sharding), zapytania silnie typowane oraz migrację między bazami danych. Obsługuje MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / wirtualną bazę sieciową / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner i wiele innych; silniki zgodne protokołowo z MySQL i PostgreSQL (TiDB / Doris / StarRocks / openGauss / Redshift i inne) korzystają z tych samych dostawców. Wdrożenia produkcyjne osiągają dziesiątki miliardów wierszy w jednej tabeli, a przepustowość zapytań może sięgać miliardów QPS (dzięki strategiom buforowania).

Dokumentacja: https://newlifex.com/xcode   Grupy QQ społeczności: 1600800 / 1600838

**Spis treści**: [Szybki start](#szybki-start) · [Dlaczego XCode](#dlaczego-xcode) · [Główne funkcje](#główne-funkcje) · [Mapa ekosystemu](#mapa-ekosystemu) · [Dokumentacja](#dokumentacja) · [Współtworzenie](#współtworzenie) · [Zespół](#zespół) · [Licencja](#licencja)

## Obsługiwane bazy danych

XCode dociera do każdej bazy danych przez osobny pakiet sterownika ADO.NET. Zainstaluj pakiet dopasowany do swojej bazy danych; gdy brakuje sterownika, komunikat błędu podaje również pakiet, który należy dodać. Wbudowano **33 dostawców protokołów komunikacyjnych** — dla baz relacyjnych, wbudowanych, szeregów czasowych, kolumnowych, dokumentowych, sfederowanych i chmurowych hurtowni danych — obejmujących łącznie **55 baz danych**: 33 dedykowanych dostawców oraz **22 bazy zgodne protokołowo**, które wykorzystują dostawcę MySQL, PostgreSQL lub Prometheus.

| Baza danych | Dostawca | Pakiet sterownika NuGet | Typ |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | Relacyjna |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | Relacyjna |
| PostgreSQL | `PostgreSQL` | `Npgsql` | Relacyjna |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | Relacyjna |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | Wbudowana |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | Relacyjna |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | Relacyjna |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | Relacyjna |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | Relacyjna |
| Kingbase | `KingBase` | `Kdbndp` | Relacyjna |
| HighGo | `HighGo` | `Nhgdb` | Relacyjna |
| VastBase | `VastBase` | `Npgsql` | Relacyjna |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | Relacyjna |
| Hana | `Hana` | `Sap.Data.Hana` | W pamięci |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | Wielomodelowa |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | Kolumnowa |
| Vertica | `Vertica` | `Vertica.Data` | Kolumnowa |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | Kolumnowa |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | Wbudowana OLAP |
| Snowflake | `Snowflake` | `Snowflake.Data` | Chmurowa hurtownia danych |
| Teradata | `Teradata` | `Teradata.Client.Provider` | Chmurowa hurtownia danych |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | Chmurowa |
| TDengine | `TDengine` | NewLife.TDengine | Szeregi czasowych |
| InfluxDB | `InfluxDB` | Wbudowany | Szeregi czasowych |
| OpenTSDB | `OpenTSDB` | Wbudowany | Szeregi czasowych |
| IoTDB | `IoTDB` | Wbudowany | Szeregi czasowych |
| Prometheus | `Prometheus` | Wbudowany | Szeregi czasowych |
| MongoDB | `MongoDB` | `MongoDB.Driver` | Dokumentowa |
| Presto | `Presto` | `NewLife.Presto` | Sfederowana |
| Trino | `Trino` | `NewLife.Presto` | Sfederowana |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | Wbudowana / sieciowa |
| SonnetDB | `SonnetDB` | `SonnetDB` | Wbudowana / zdalna |
| Network | `Network` | Wbudowany | Wirtualna |

Bazy zgodne protokołowo nie wymagają nowego dostawcy; nazwa dostawcy w ciągu połączenia wybiera wbudowany alias:

| Baza danych | Wykorzystywany dostawca | Alias dostawcy w połączeniu |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (tryb MySQL) | `MySql` | `oceanbase` |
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

Ten sam katalog jest dostępny w czasie działania przez `DatabaseProducts.All`; `DatabaseProducts.ProtocolCount` i `DatabaseProducts.Count` zwracają obie sumy. Dostawcy Access i SqlCe są nadal obecni, lecz wyłączeni.

## Szybki start

### Instalacja

Odwołanie NuGet (dowolny projekt):

```
dotnet add package NewLife.XCode
```

Możesz też użyć szablonu projektu:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> Certyfikat silnej nazwy jest wbudowany (newlife.snk); możesz przekompilować bibliotekę na prywatny framework firmowy.

### Definiowanie modelu (db.xml)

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

### Generowanie klas encji

- Pobierz xcodetool.exe do katalogu i kliknij go dwukrotnie albo uruchom: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- Generuje: 用户信息.cs (klasa danych, nadpisywana) + 用户信息.Biz.cs (klasa biznesowa, nienadpisywana).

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

> Przy korzystaniu z pamięci podręcznej: mniej niż 1000 encji → pełny bufor tabeli; w przeciwnym razie używaj zwykłych zapytań / bufora pojedynczych obiektów.

## Dlaczego XCode

- **Rodzimy i oryginalny**: w pełni rozwijany w Chinach, bez komponentów firm trzecich, pod własną kontrolą i z długoterminowym wsparciem.
- **Prostota**: 90% scenariuszy biznesowych wymaga tylko operacji na encjach jednej tabeli, bez ręcznie pisanego SQL.
- **Zgodność z Dapper**: wykonuje dowolne zapytania SQL i mapuje je na dowolny model encji; pełna zgodność ze sposobem użycia Dappera, wzbogacona o buforowanie, rozdzielenie odczytu i zapisu oraz śledzenie.
- **Ekstremalna wydajność**: wielopoziomowe buforowanie na ścieżce krytycznej + optymalizacja wsadowa + złączenia w pamięci; szybkość zapytań może znacznie przewyższać surowy SQL.
- **Ogromne dane**: natywne strategie stronicowania i fragmentowania; projekty produkcyjne osiągają dziesiątki miliardów wierszy w jednej tabeli; algorytmy stronicowania dostosowują się do wielu baz danych.
- **Stabilność i dojrzałość**: ponad 20 lat rozwoju i szeroka walidacja produkcyjna; zachowana zgodność ze starszymi wersjami .NET Framework (od net45).
- **Automatyczna migracja**: model/encja jest schematem; nowe pola są automatycznie synchronizowane przy wdrożeniu, bez dodatkowych skryptów SQL.
- **Ewolucja rozproszona**: natywne strategie fragmentowania na poziomie tabeli / czasu / klucza głównego, umożliwiające płynne dzielenie i skalowanie.
- **Rozszerzalność wtyczkowa**: abstrakcja DAL + rozdzieleni dostawcy; obsługiwane są własne adaptery baz danych.

## Główne funkcje

<details>
<summary><b>Modelowanie i generowanie kodu</b> (5)</summary>

| Funkcja | Najważniejsze cechy |
| --- | --- |
| Model XML (Tables/Columns/Indexes) | Model jest jedynym źródłem prawdy; atrybuty obejmują indeksy, ograniczenia unikalności, wartości domyślne, opisy i właściwości rozszerzone. |
| Generator kodu | `xcodetool` (narzędzie globalne / exe) lub szablon T4 w Visual Studio zamienia model XML na klasy encji. |
| Klasa danych (`.cs`) | Nadpisywana przy każdym generowaniu; zawiera pola i podstawowe zapytania. |
| Klasa biznesowa (`.Biz.cs`) | Po pierwszym wygenerowaniu nie jest nadpisywana; tutaj umieszcza się własną logikę. |
| Automatycznie generowane metody | Indeksy i kolumny automatycznie tworzą metody pomocnicze `FindByXxx` / `Search` oraz szablony. |

</details>

<details>
<summary><b>Środowisko uruchomieniowe encji i DAL</b> (7)</summary>

| Komponent | Odpowiedzialność |
| --- | --- |
| `IEntity` / `Entity` | Bogaty model domenowy kapsułkujący pola, walidację i cykl życia. |
| `IEntityOperate` | Statyczny punkt wejścia operacji (Find / FindAll / Query itp.). |
| `EntityFactory` | Fabryka pamięci podręcznej metadanych encji. |
| `EntitySession` (`Meta.Session`) | Kontekst encji na konkretnym połączeniu/tabeli, z pamięcią podręczną i statystykami na poziomie sesji. |
| `Meta` | Statyczny kontekst encji (schemat tabeli, pola, pamięci podręczne, polityka fragmentowania itp.). |
| `DAL` / `IDatabase` / `IDbSession` | Ujednolicony dostęp do bazy danych i operacje na metadanych. |
| `CheckTables()` | Sprawdza i synchronizuje schemat przy starcie/pierwszym dostępie, asynchronicznie lub synchronicznie zależnie od potrzeb. |

</details>

<details>
<summary><b>DSL zapytań</b> (8)</summary>

| Możliwość | Najważniejsze cechy |
| --- | --- |
| `IQueryable<T>` LINQ (v12.0) | `Entity<T>.Query` zwraca `IQueryable<T>` i obsługuje standardowe operacje LINQ, takie jak `Where/OrderBy/Skip/Take/Count/First/ToList`. |
| Zapytania fluent `DAL.Select<T>()` (v12.1) | `DAL.Select<T>()` zwraca `IQueryable<T>` powiązane z bieżącym połączeniem i obsługuje w pełni łańcuchowe wywołania `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| Właściwości nawigacji (v12.1) | Fluent API `HasOne`/`HasMany` konfiguruje relacje nawigacyjne; `Include` buduje ścieżki i ładuje dane wsadowo; `SelectBuilder` obsługuje JOIN-y przez relacje nawigacyjne. |
| Warunki wbudowane `WhereIf` | `Query.WhereIf(condition, predicate)` i `FindAllWhereIf` umożliwiają dynamiczne filtrowanie. |
| `WhereExpression` | Łańcuchowe składanie wyrażeń przez `&` / `\|` / `Contains` / `Between` / `Like`. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | Punkty wejścia zapytań, ze stronicowaniem wbudowanym w `PageFindAll`. |
| `Pager` / `PageParameter` | Przenoszą stronicowanie, sortowanie, statystyki `TotalCount` i rozszerzenia zakresu danych. |
| Funkcje okienkowe (v12.0) | `SelectBuilder.Window` + `WindowFunction` obsługują ROW_NUMBER/RANK/DENSE_RANK oraz agregujące funkcje okienkowe. |

</details>

<details>
<summary><b>Wielopoziomowy system pamięci podręcznej</b> (6)</summary>

Zaprojektowany dla obciążeń z przewagą odczytów i niewielką liczbą zapisów:

| Pamięć podręczna | Najważniejsze cechy |
| --- | --- |
| `Meta.Count` | Szybki bufor liczby wierszy (korzysta z indeksów systemowych przy >1000; SQLite używa Max(identity) plus asynchronicznej dokładnej korekty). |
| `EntityCache` (`Meta.Cache.Entities`) | Bufor całej tabeli (zalecany dla małych tabel <1000 wierszy; zabroniony powyżej 10000 wierszy). |
| `SingleCache` (`Meta.SingleCache[key]`) | Bufor pojedynczych obiektów na poziomie słownika według klucza głównego/alternatywnego; odpowiedni do częstych odczytów punktowych, np. użytkowników. |
| Polityka wygasania | Domyślnie 60 s. Wygasłe odczyty natychmiast zwracają nieaktualne dane + odświeżają je asynchronicznie. Zapisy natychmiast unieważniają/aktualizują pamięci podręczne. |
| Świadomość transakcji | W transakcji zmiany się kumulują; po zatwierdzeniu/wycofaniu pamięci podręczne są jednolicie czyszczone lub wycofywane. |
| Bufor drugiego poziomu (v12.0) | `CacheInvalidator.Provider` wstrzykuje Redis i koordynuje unieważnianie pamięci podręcznych encji między procesami za pomocą mechanizmu wersji. |

</details>

<details>
<summary><b>Inżynieria odwrotna i migracje</b> (3)</summary>

| Możliwość | Najważniejsze cechy |
| --- | --- |
| Inżynieria odwrotna schematu | Tworzy/modyfikuje schematy tabel i indeksy wstecz na podstawie encji, utrzymując je automatycznie spójne. |
| Polityka migracji dla encji | Konfiguracja `Migration` na poziomie tabeli (atrybut modelu `Table` / `[BindTable]` / nadpisanie startowe `TableItem`) steruje strategią inżynierii odwrotnej dla każdej encji (Off / ReadOnly / On / Full). |
| Ekstrakcja modelu i migracja między bazami | Obsługuje ekstrakcję modelu z dowolnej bazy danych + migrację danych między bazami (z towarzyszącym narzędziem DataMigration). |

</details>

<details>
<summary><b>Fragmentowanie (ShardPolicy)</b> (3)</summary>

| Możliwość | Najważniejsze cechy |
| --- | --- |
| Abstrakcja `ShardPolicy` | Przykład `TimeShardPolicy`: nazwa tabeli Table_yyyyMMdd według daty. |
| Przezroczyste trasowanie | Kod biznesowy nadal wywołuje Find / Insert / Update i nie interesuje się rzeczywistą nazwą tabeli. |
| Własne strategie | Konfigurowalne strategie mieszania klucza głównego / czasu / zakresu. |

</details>

<details>
<summary><b>Transakcje i spójność pamięci podręcznej</b> (3)</summary>

| Scenariusz | Najważniejsze cechy |
| --- | --- |
| Zapisy poza transakcją | Zapisy natychmiast wygaszają powiązane pamięci podręczne i odbudowują je asynchronicznie, próbując jednocześnie aktualizować obiekty w pamięci, aby zachować spójność odczytu i zapisu. |
| Zatwierdzenie | Wewnątrz transakcji bufory całych tabel nie są czyszczone; lokalnie zmieniane są tylko trafione obiekty; po zatwierdzeniu są one jednolicie czyszczone lub odświeżane. |
| Wycofanie | Przy wycofaniu zmiany wykonane w transakcji są odwracane. |

</details>

<details>
<summary><b>Optymalizacje wydajności</b> (6)</summary>

| Technika | Najważniejsze cechy |
| --- | --- |
| Wielopoziomowe buforowanie | Utrzymuje gorące zapytania poza bazą danych. |
| Zapisy wsadowe | Łączy operacje na wielu polach i rekordach (optymalizacja wewnętrzna). |
| Algorytmy stronicowania | Wybierają optymalną strategię dla danej bazy danych/wersji. |
| Leniwe/asynchroniczne | Liczenie wierszy, sprawdzanie modelu i odświeżanie pamięci podręcznych mogą działać asynchronicznie. |
| Bufor odbić / akceleracja delegatów | Wstępnie rozgrzewa akcesory właściwości encji. |
| Powiązania w pamięci | Najpierw buforuje tabelę główną, a następnie wykonuje „pseudo-złączenia” w pamięci. |

</details>

<details>
<summary><b>Zakres danych i wielodostępność</b> (5)</summary>

| Możliwość | Najważniejsze cechy |
| --- | --- |
| Zakres danych | Kontrola dostępu do danych na poziomie wierszy z pięcioma zakresami: „Wszystkie / Dział i poddziały / Dział / Tylko własne / Niestandardowy”. |
| Podłączenie zakresu | `DataScopeContext` + `DataScopeFilter` stosują filtry zapytań, domyślną własność przy wstawianiu i walidację przy aktualizacji/usuwaniu; zgodnościowy alias `DataScopeInterceptor` mapuje do potoku filtrów. |
| Opt-in encji | Encje implementują `IUserScope` / `IDepartmentScope` / `IDataScope`; kierownicy działów są automatycznie uwzględniani w widocznym zakresie, a własne dane są zawsze dostępne. |
| Wielodostępność | Gdy encja implementuje `ITenantScope`, `TenantFilter` dołącza filtry najemcy do zapytań, waliduje/uzupełnia identyfikator najemcy przy zapisie i obejmuje zapisy wsadowe oraz warunkowe; odczyty z pamięci podręcznej omijają filtry; zgodnościowy alias `TenantInterceptor` mapuje do potoku filtrów, a EntityBuilder automatycznie implementuje `ITenantScope` dla klas biznesowych zawierających kolumnę `TenantId`. |
| Szczegóły | Filtry operacji (`IEntityFilter` + `EntityContext`, v12.4) oraz jawne kontrakty rozszerzeń (`IEntityFilter` dla encji, `IDbCommandFilter` dla polecenia i `IDatabase` dla dostawcy) opisano w `Doc/实体过滤器（IEntityFilter）.md`, `Doc/插件化架构.md`, `Doc/数据权限.md` i `Doc/权限管理.md`. |

</details>

<details>
<summary><b>Konfiguracja wielu baz danych</b> (4)</summary>

| Możliwość | Najważniejsze cechy |
| --- | --- |
| SQLite domyślnie | SQLite jest domyślną bazą w środowisku programistycznym (zerowa konfiguracja). |
| Ustawienia połączenia | Przy wdrożeniu skonfiguruj `XCode_{ConnName}` w pliku konfiguracji lub w zmiennych środowiskowych. |
| Identyfikator dostawcy | Ciąg połączenia musi zawierać identyfikator dostawcy (na przykład: `provider=MySql;server=...;user=...;******;database=...;`). |
| Wiele połączeń | W tym samym procesie można jednocześnie używać wielu nazw połączeń (ConnName). |

</details>

### Przykłady użycia

#### Dynamiczne warunki i stronicowanie

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### Aktualizacja wybranych pól (omija pamięć podręczną; niezalecana w typowym użyciu)

```csharp
UserInfo.Update(UserInfo._.UserName == "Li Si" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### Własne sortowanie i projekcja kolumn

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### Indeksy i generowane metody

Dodaj indeksy do modelu:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

Po ponownym wygenerowaniu automatycznie pojawiają się `FindByUserName`, metody pomocnicze dla warunków złożonych / szablony Search.

Strategia pamięci podręcznej encji: gdy `Meta.Session.Count < 1000`, używaj wyszukiwania w kolekcji w pamięci; w przeciwnym razie sięgaj do bazy danych lub do bufora pojedynczych obiektów.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### Przykład fragmentowania

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // customizable database name policy
    TablePolicy = "{0}_{1:yyyyMMdd}", // table name template
    Step = TimeSpan.FromDays(1)
};
```

Cały pozostały kod, taki jak Insert / Query, pozostaje bez zmian i jest automatycznie kierowany do odpowiedniej tabeli daty.

#### Zachowane oryginalne przykłady

<details>
<summary><b>Oryginalne przykłady CRUD i zapytań złożonych</b></summary>

##### Tworzenie, odczyt, aktualizacja, usuwanie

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

##### Zapytanie złożone

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Zhang San" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### Benchmarki

| Możliwość | Wskaźnik (typowe środowisko) | Uwagi |
| ---- | ---------------- | ---- |
| Insert na jednej maszynie | do ~890 tys. TPS | testy kombinowane zapisów wsadowych / pamięci podręcznej + SQLite / dysku RAM |
| Zapytanie na jednej maszynie | do ~1,8 mld QPS | scenariusze małych tabel + bufor encji / bufor pojedynczych obiektów |
| Wolumen danych na tabelę | dziesiątki miliardów w produkcji | strategie stronicowania + fragmentowania |

> Rzeczywista wydajność zależy od typu bazy danych / sprzętu / strategii fragmentowania / współczynnika trafień pamięci podręcznej.

### FAQ

- Dlaczego pierwszy Count jest szybki? `Meta.Count` korzysta z indeksów systemowych; SQLite może najpierw pobrać maksimum identity, a następnie doprecyzować wynik asynchronicznie.
- Jak szybko pamięć podręczna staje się spójna po aktualizacji? Zapisy w bieżącym procesie są widoczne natychmiast; między procesami trzeba poczekać na wygaśnięcie pamięci podręcznej lub zastosować aktywną strategię unieważniania.
- Czy można wyłączyć automatyczną migrację? Ustaw `Migration=Off` (globalnie lub dla tabeli) albo użyj ReadOnly/On/Full zależnie od potrzeb.
- Złożone zapytania wielotabelowe? Zalecane są liczne zapytania pojedynczotabelowe + powiązanie w pamięci (szybsze przy trafieniach w pamięć podręczną i o jaśniejszej strukturze).

## Dokumentacja

- [Nawigacja po dokumentacji XCode](Doc/XCode文档导航.md): pełny indeks dokumentów pogrupowany według modułów
- [Podręcznik użytkownika XCode](Doc/XCode使用手册.md): kompleksowy przewodnik po zastosowaniu
- [Projekt architektury](Doc/架构设计.md): warstwowanie, komponenty i kluczowe decyzje projektowe
- [Macierz obsługi baz danych](Doc/数据库支持矩阵.md): obsługiwane silniki, sterowniki ADO.NET, granice możliwości
- [Lokalizacja wielojęzyczna](Doc/多语言本地化.md): model komunikatów, tabele językowe i nadpisania w czasie działania
- Dokumentacja online: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): historia wersji

## Współtworzenie

### Kompilacja i testy

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- Dodawaj przypadki testowe w `XUnitTest.XCode`; sugestie dotyczące wydajności powinny zawierać benchmarki lub wyjaśnienia.
- Przestrzegaj konwencji repozytorium (strong naming, wiele TFM, komentarze XML, kompilacja warunkowa).
- Zmiany publicznego API wymagają strategii migracji (Obsolete → usunięcie).

### Wydanie

Wypchnij tag z prefiksem `v` (na przykład `v2026.1018`), aby uruchomić `.github/workflows/publish.yml`. Przepływ pracy pakuje XCode, XCodeTool i pakiety dostawców (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`, `XCode.SonnetDB`) i publikuje je w NuGet.org oraz GitHub Packages.

### Opinie

- Zgłoszenia Issues / PR są mile widziane: optymalizacja wydajności / nowi dostawcy baz danych / ulepszenia dokumentacji.
- Przed zgłoszeniem upewnij się, że `dotnet build` i odpowiednie testy jednostkowe przechodzą; przestrzegaj konwencji repozytorium dotyczących stylu kodu i komunikatów zatwierdzeń.
- Błędy i sugestie zgłaszaj przez [Issue](https://github.com/NewLifeX/NewLife.XCode/issues); gwiazdki i PR-y są mile widziane.

## Mapa ekosystemu

Ekosystem NewLife jest podzielony na warstwy według zależności, a projekty są wersjonowane i wydawane niezależnie. Poniższa mapa jest dosłownie taka sama we wszystkich repozytoriach NewLife; każdy projekt prowadzi do swojego repozytorium i odpowiadającego mu pakietu NuGet.

| Projekt | Co robi | Pobrania |
| --- | --- | --- |
| **Fundament** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Podstawowa biblioteka rdzenia ekosystemu NewLife: w jednym pakiecie zapewnia rejestrowanie logów, konfigurację, pamięć podręczną, obsługę sieci, serializację, harmonogram zadań i śledzenie APM, łącząc wysoką wydajność z małą liczbą alokacji. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Wysokowydajne oprogramowanie pośredniczące do danych dla .NET: dzięki wielopoziomowej pamięci podręcznej, automatycznemu dzieleniu tabel i baz danych oraz zapytaniom silnie typowanym obsługuje pojedyncze tabele o rozmiarze dziesiątek miliardów wierszy i jest zgodne z dziesiątkami baz danych. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Wysokowydajna biblioteka komunikacji sieciowej dla .NET: obsługuje protokoły TCP/UDP i SRMP, a w pomiarach na pojedynczej maszynie osiąga 1,77 mln pps i utrzymuje 4 mln długotrwałych połączeń. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Ujednolicony framework komunikacji zdalnej dla .NET: oparty na SRMP, HTTP i WebSocket, obsługuje RPC, strumieniowe wypychanie danych, wysyłanie poleceń do urządzeń i automatyczne aktualizacje. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Wieloplatformowy framework usług dla długotrwale działających aplikacji .NET: instaluje program jako usługę systemową i zapewnia uruchamianie, zatrzymywanie, monitorowanie, ponowne uruchamianie oraz samonaprawę. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Zestaw szablonów `dotnet new` dla projektów NewLife: obejmuje panele administracyjne, WebAPI, warstwę danych, zadania w tle, demony systemowe i usługi sieciowe. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Przechowywanie danych i komunikacja** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Wysokowydajny klient Redis dla .NET: zapewnia opóźnienia rzędu mikrosekund, wbudowaną pulę połączeń i kolejkę komunikatów oraz współpracę z Redis w chmurach Alibaba Cloud, Tencent Cloud i Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | W pełni zarządzany klient RocketMQ dla .NET: obsługuje protokoły Remoting i gRPC, nie ma zależności zewnętrznych i współpracuje z Apache RocketMQ oraz kolejkami komunikatów wielu dostawców chmury. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Implementacja protokołu MQTT bez zależności zewnętrznych: w jednym pakiecie dostarcza klienta i brokera, obsługuje wersje od 3.1 do 5.0 oraz wbudowane klastrowanie, mosty i silnik reguł. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Hybrydowa baza danych napisana w całości w C#: działa w trybie osadzonym i sieciowym, a jeden silnik łączy model relacyjny, dane szeregów czasowych, kolejkę komunikatów i magazyn klucz-wartość. Skopiowanie katalogu wystarcza do wykonania kopii zapasowej lub migracji. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Sterownik ADO.NET do MySQL napisany w całości w C# bez zależności zewnętrznych: potokowe zapisy wsadowe i asynchroniczność na całej ścieżce zwiększają przepustowość, a wsparcie obejmuje XCode i EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Sterownik ADO.NET do TDengine napisany w całości w C#: na podstawie adresu automatycznie wybiera REST, WebSocket lub natywne RPC, przy czym dwa pierwsze tryby nie wymagają lokalnej biblioteki natywnej. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Sterownik ADO.NET do PrestoDB i Trino napisany w całości w C# bez zależności zewnętrznych: priorytetowo obsługuje XCode, a w EF Core i EF6 zapewnia obsługę tylko do odczytu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web i systemy rozproszone** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Fundament szybkiego tworzenia paneli administracyjnych dla .NET: wystarczy zdefiniować encję, aby otrzymać panel administracyjny z uprawnieniami użytkowników i standardowym API, a wbudowane mechanizmy SSO, serwer OAuth i obsługa wielu dzierżawców przyspieszają rozwój. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Skórka frontendowa dla Cube oparta na Vue 3 i Element Plus: po zdefiniowaniu kontrolerów i metadanych pól na backendzie od razu otrzymujesz działające strony CRUD, z możliwością częściowego nadpisywania i montowania w architekturze mikrofrontendów. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Skórka frontendowa dla Cube oparta na React 19 i Ant Design 6: generuje listy i formularze z metadanych pól backendu, a razem z NewLife.Cube po dodaniu pakietów daje kompletny panel administracyjny. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Platforma usług rozproszonych: łączy rejestrację i odkrywanie usług, konfigurację, monitorowanie, publikowanie i bramę w jednym systemie, dzięki czemu aplikacja wymaga dodania dwóch linii kodu, a węzeł zainstalowania jednego agenta. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Napisana w całości w .NET platforma do rozproszonego planowania zadań i obliczeń danych w czasie rzeczywistym: dzieli duże zadania na równoległe fragmenty, automatycznie ponawia nieudane operacje, a w kodzie biznesowym wystarczy napisać jeden Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI, interfejs użytkownika i wizja komputerowa** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Otwarta biblioteka fundamentowa AI dla .NET: udostępnia ujednolicony interfejs IChatClient do łączenia się z 47 dostawcami usług modelowych oraz zapewnia wywoływanie funkcji, MCP, obsługę wielu modalności i pracę wielu agentów. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Otwarty, standardowy system czatu webowego i brama AI oparte na NewLife.AI: oferują rozmowy z wieloma modelami, zarządzanie umiejętnościami i zużyciem, a także wdrożenie samodzielne lub osadzenie w ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | W pełni zarządzana biblioteka podstawowa do przetwarzania obrazu dla .NET: bez systemowych komponentów graficznych zapewnia kodowanie i dekodowanie wielu formatów, przetwarzanie pikseli i renderowanie 2D, a także obsługę NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Wieloplatformowy framework interfejsu użytkownika dla przemysłowych interfejsów HMI, paneli monitoringu i aplikacji biurowych z chińskiego ekosystemu Xinchuang: w całości zarządzany, dostarcza drzewo elementów interfejsu, układ, style i trasowanie danych wejściowych, preferując mostki natywne z własnym renderowaniem jako rozwiązaniem zastępczym. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Biblioteka rozumienia obrazu dla .NET: zamienia piksele w wyniki, które można przeszukiwać i na których można opierać decyzje — tekst, kody kreskowe, obiekty i twarze; silnik rozpoznawania można wymieniać. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Biblioteka uczenia maszynowego dla .NET przeznaczona do danych tabelarycznych i strumieniowych: w czterech krokach — pobranie danych, uczenie, zapis i predykcja — zamienia tabele biznesowe w gotowe do wdrożenia modele, a dzięki ONNX pozwala ponownie wykorzystać wyniki uczenia uzyskane poza biblioteką. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Przemysł i IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Standardowa biblioteka IoT: definiuje ujednolicone interfejsy sterowników, modele urządzeń i kontrakty transportowe, oddziela platformy IoT od sterowników sprzętowych oraz dostarcza typowe sterowniki dla portu szeregowego, TCP i HTTP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Biblioteka protokołu Modbus dla przemysłowych sieci polowych: udostępnia zarówno stronę master, jak i slave, obsługuje 19 kodów funkcji oraz transport TCP/UDP/RTU/ASCII, a także łączenie ciągłych adresów w zbiorcze odczyty. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Biblioteka protokołu S7 dla sterowników Siemens: w pełni zarządzany dostęp do serii od S7-200 do S7-1500, odczyt i zapis bloków DB oraz obszarów wejść i wyjść, wbudowany symulator PLC i możliwość użycia jako standardowy sterownik IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Biblioteka protokołu sterowników Omron: FINS/TCP, FINS/UDP i HostLink obsługują modele z interfejsem sieciowym i portem szeregowym, a bez zależności zewnętrznych umożliwia odczyt i zapis obszarów pamięci oraz monitorowanie urządzeń. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Biblioteka komunikacji ze sterownikami Mitsubishi PLC: obsługuje serie FX, Q i iQ-R przez szeregowe ramki FxLinks oraz ramki Ethernet MC i SLMP, jest w całości zarządzana i nie wymaga komercyjnych bibliotek z licencją. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Sterownik komunikacji ze sterownikami Schneider PLC: bazuje na Modbus TCP i mapuje natywne adresy %MW, %M, %I i %QW na odczyt i zapis w stylu tagów, a automatyczna konwersja typów ukrywa szczegóły protokołu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Sterownik protokołów OPC UA i OPC DA: ujednolica oba typy serwerów OPC w interfejs odczytu i zapisu punktów IoT, zwraca wyniki z kodem jakości i znacznikiem czasu i jest przeznaczony do sterowania procesami oraz zbierania danych w produkcji. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Stos protokołu automatyki budynkowej BACnet/IP: w pełni zarządzana implementacja odkrywania urządzeń, odczytu i zapisu właściwości, subskrypcji zmian COV oraz obsługi alarmów, dostępna zarówno jako klient, jak i serwer, może też działać jako sterownik platformy IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Kompletny stos serwera sieciowego i aplikacyjnego LoRaWAN: napisany w całości w C#, współpracuje z bramami Semtech, obsługuje dołączanie OTAA/ABP, planowanie transmisji w dół dla klas A i C oraz utrwalanie danych. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Lekka platforma IoT i brama brzegowa: w kierunku południowym zbiera dane urządzeń przez sterowniki NewLife.IoT, a w kierunku północnym raportuje dane przez HTTP/MQTT i przekazuje polecenia sterujące; może służyć jako szkielet własnej platformy. | — |
| **Telematyka pojazdów** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Kompletny łańcuch obsługi pozycjonowania i monitoringu pojazdów w protokole JT/T 808: obejmuje wersje z lat 2011, 2013 i 2019 oraz ponad 70 typów komunikatów, a wraz z nim dostępne są brama TCP, panel webowy i usługi konsumenckie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protokół wymiany między platformami JT/T 809 dla organów nadzoru transportu: dostarcza klienta i serwer dla nadrzędnych i podrzędnych platform nadzoru, obsługuje szyfrowanie łącza i komunikaty biznesowe trzech wersji z lat 2011, 2013 i 2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protokół wideo pokładowego JT/T 1078: parsuje RTP i remuksuje strumień do FLV/fMP4, a także zapewnia dostęp przez TCP/UDP, transmisję na żywo przez HTTP/WebSocket i odtwarzanie nagrań. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Komponenty domenowe** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Otwarta biblioteka dokumentów biurowych dla .NET: bez zewnętrznych zależności ujednolica odczyt i zapis plików Excel, Word, PPT, PDF i innych formatów, a do edycji przez AI udostępnia migawki struktury i łatki oparte na kotwicach. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Wieloplatformowa biblioteka przetwarzania dźwięku dla .NET: w pierwszej kolejności implementuje w czystym kodzie zarządzanym kodeki, DSP, wstępne przetwarzanie mowy oraz odczyt i zapis kontenerów, a łańcuch przetwarzania sygnału można swobodnie komponować. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Biblioteka wideo dla .NET przeznaczona do monitoringu IoT i strumieniowania w czasie rzeczywistym: API działające na poziomie klatek obejmuje kodowanie i dekodowanie, kontenery i publikowanie strumienia, a scenariusze obejmują ONVIF, GB/T 28181 i inne zastosowania wideo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Jeden interfejs IMap ujednolica usługi map Baidu, AMap, Tencent i Tianditu: dzięki wbudowanej konwersji współrzędnych i mechanizmowi circuit breakera dla wielu kluczy API zmiana dostawcy map nie wymaga zmian w kodzie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Biblioteka geolokalizacji IPv4 dla serwerów: w trybie offline korzysta z wyszukiwania binarnego na pliku odwzorowanym w pamięci, unikając wczytywania całej tabeli; tryb online jest opcjonalny, korzysta z pamięci podręcznej, a pliki danych aktualizują się automatycznie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Działająca w pełni offline biblioteka chińskich świąt do ewidencji czasu pracy, planowania zmian i rozliczeń: zawiera historyczne dane o dniach wolnych i dodatkowych dniach roboczych wynikających z przesunięć świąt, potrafi obliczać przyszłe lata, a także uwzględnia kalendarz księżycowy i 24 terminy słoneczne. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Narzędzia i produkty** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Wieloplatformowy zestaw narzędzi offline dla programistów i administratorów: łączy generowanie kodu, debugowanie sieci i urządzeń przemysłowych, szyfrowanie i odszyfrowywanie, wyrażenia regularne oraz przetwarzanie tekstu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Biblioteka sterująca kolejnością wykonywania testów xUnit: pozwala wykonywać testy w kolejności kodu źródłowego lub wyznaczać priorytety atrybutem TestOrder, aby przypadki zależne od siebie działały zgodnie z oczekiwaniem. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Host serwera proxy: w jednym procesie obsługuje jednocześnie przekierowanie portów NAT oraz proxy HTTP w trybie forward i reverse, można go zainstalować jako usługę systemową, a obsługa obejmuje przeładowywanie konfiguracji na gorąco i NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Gotowa do użycia, samodzielnie hostowana platforma Git: obsługuje repozytoria publiczne i prywatne oraz dwupoziomowe uprawnienia zespołowe i indywidualne, a także wbudowane przeglądanie kodu, przeglądanie Blame i audyt operacji. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Instalator środowiska uruchomieniowego .NET uruchamiany z poziomu starszego hosta: automatycznie wybiera wersję LTS lub STS i instaluje ją w trybie cichym, obejmując stare wersje Windows i Linuksa. | — |
> Odznaki pokazują główny pakiet NuGet każdego projektu; OPC ma osobne odznaki dla pakietów UA i DA, a pakiety motywów, rozszerzeń i pakiety satelitarne są wymienione na ich stronach NuGet. Pozostałe komponenty niewymienione w tabeli (rozszerzenia Office, sterowniki różnych protokołów, skórki i inne) znajdują się w [organizacji NewLifeX](https://github.com/NewLifeX) i na [newlifex.com](https://newlifex.com).

## Zespół

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Zespół NewLife, założony w 2002 roku, od ponad dwóch dekad koncentruje się na ekosystemie technologicznym .NET, IoT i AI, prowadzi blisko 100 projektów open source (w mapie ekosystemu ujęto 48 projektów głównych) i kieruje się zasadą „nauka nie ma starszeństwa — mistrzostwo budzi szacunek”.

Projekty open source obejmują branże energetyczną, logistyki i przesyłek ekspresowych, ochrony zdrowia, elektroniki samochodowej, sterowania przemysłowego, edukacji, transgranicznego handlu elektronicznego, zarządzania przedsiębiorstwami, internetową, big data oraz krajowego ekosystemu informatycznego Xinchuang. Dla tych branż dostarczamy zintegrowane rozwiązania sprzętowo-programowe.

Komponenty open source zostały pobrane z NuGet <!--nuget-total:start-->6.97M<!--nuget-total:end--> razy (w całym ekosystemie, stan na 2026-12).

Strona internetowa: https://newlifex.com · Organizacja open source: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>Oficjalne konto WeChat: 智能大石头 (zeskanuj, aby obserwować)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licencja

MIT, w pełni otwarta licencja. Dozwolone jest użycie komercyjne / modyfikacja / redystrybucja (w prywatnych wdrożeniach możesz zastąpić „NewLife” marką własnego przedsiębiorstwa). Certyfikat silnej nazwy `newlife.snk` jest wbudowany.

> Jeśli ten projekt Ci pomaga, dodaj mu gwiazdkę, udostępnij go swojemu zespołowi lub wyślij sugestie ulepszeń przez Issue/PR.
