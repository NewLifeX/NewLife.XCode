# NewLife.XCode — промежуточное ПО для данных / супер-ORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ Этот перевод может устареть, включая структуру; авторитетной является [версия на английском](README.md).

**NewLife.XCode** — это высокопроизводительное промежуточное ПО для работы с данными в .NET, ориентированное на «CRUD + предельную производительность + огромные объёмы данных». Оно включает многоуровневое кэширование, автоматическое моделирование и миграцию, шардирование, строго типизированные запросы и межбазовую миграцию. Поддерживаются MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner и многие другие. В промышленной эксплуатации достигаются десятки миллиардов строк на таблицу, а пропускная способность запросов может достигать миллиардов QPS (при использовании стратегий кэширования).

Документация: https://newlifex.com/xcode   QQ-группы сообщества: 1600800 / 1600838

**Содержание**: [Быстрый старт](#быстрый-старт) · [Почему XCode](#почему-xcode) · [Основные возможности](#основные-возможности) · [Карта экосистемы](#карта-экосистемы) · [Документация](#документация) · [Участие в проекте](#участие-в-проекте) · [Команда](#команда) · [Лицензия](#лицензия)

## Поддерживаемые базы данных

XCode обращается к каждой базе данных через отдельный пакет драйвера ADO.NET. Установите пакет для своей базы данных; если драйвер отсутствует, сообщение об ошибке также укажет нужный пакет. Сейчас поддерживается **33 провайдера протоколов связи** (реляционные, встраиваемые, временные ряды, колоночные, документные, федеративные запросы и облачные хранилища данных), которые охватывают **55 баз данных**: 33 выделенных провайдера и **22 базы данных с совместимым протоколом**, использующие провайдер MySQL, PostgreSQL или Prometheus.

| База данных | Провайдер | NuGet-пакет драйвера | Тип |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | Реляционная |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | Реляционная |
| PostgreSQL | `PostgreSQL` | `Npgsql` | Реляционная |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | Реляционная |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | Встроенная |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | Реляционная |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | Реляционная |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | Реляционная |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | Реляционная |
| Kingbase | `KingBase` | `Kdbndp` | Реляционная |
| HighGo | `HighGo` | `Nhgdb` | Реляционная |
| VastBase | `VastBase` | `Npgsql` | Реляционная |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | Реляционная |
| Hana | `Hana` | `Sap.Data.Hana` | В памяти |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | Мультимодельная |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | Колоночная |
| Vertica | `Vertica` | `Vertica.Data` | Колоночная |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | Колоночная |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | Встроенная OLAP |
| Snowflake | `Snowflake` | `Snowflake.Data` | Облачное хранилище данных |
| Teradata | `Teradata` | `Teradata.Client.Provider` | Облачное хранилище данных |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | Облачная |
| TDengine | `TDengine` | NewLife.TDengine | Временных рядов |
| InfluxDB | `InfluxDB` | Встроенный | Временных рядов |
| OpenTSDB | `OpenTSDB` | Встроенный | Временных рядов |
| IoTDB | `IoTDB` | Встроенный | Временных рядов |
| Prometheus | `Prometheus` | Встроенный | Временных рядов |
| MongoDB | `MongoDB` | `MongoDB.Driver` | Документная |
| Presto | `Presto` | `NewLife.Presto` | Федеративная |
| Trino | `Trino` | `NewLife.Presto` | Федеративная |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | Встроенная / сеть |
| SonnetDB | `SonnetDB` | `SonnetDB` | Встроенная / удалённая |
| Network | `Network` | Встроенный | Виртуальная |

Базам данных с совместимым протоколом не нужен новый провайдер: имя провайдера в строке подключения выбирает встроенный псевдоним:

| База данных | Используемый провайдер | Псевдоним провайдера в подключении |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (режим MySQL) | `MySql` | `oceanbase` |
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

Тот же каталог доступен во время выполнения через `DatabaseProducts.All`; `DatabaseProducts.ProtocolCount` и `DatabaseProducts.Count` возвращают обе суммы. Провайдеры Access и SqlCe сохранены, но отключены.

## Быстрый старт

### Установка

Ссылка на NuGet (в любом проекте):

```
dotnet add package NewLife.XCode
```

Или используйте шаблон-заготовку:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> Сертификат строгого имени встроен (newlife.snk); при необходимости можно пересобрать сборку для частного корпоративного фреймворка.

### Определение модели (db.xml)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Tables Version="1.0" Output="MyEntity" NameSpace="Model" BaseClass="Entity" ConnName="DB">
  <Table Name="UserInfo" Description="Информация о пользователе">
    <Columns>
      <Column Name="Id" DataType="Int32" Identity="True" PrimaryKey="True" Description="Идентификатор участника" />
      <Column Name="UserName" DataType="String" Nullable="False" Description="Имя участника" />
      <Column Name="Password" DataType="String" Nullable="False" Description="Пароль участника" />
      <Column Name="Age" DataType="Int32" Description="Возраст участника" />
    </Columns>
  </Table>
</Tables>
```

### Генерация классов сущностей

- Скачайте xcodetool.exe в нужный каталог и запустите двойным щелчком либо выполните: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- Генерируются: 用户信息.cs (класс данных, перезаписывается) + 用户信息.Biz.cs (бизнес-класс, больше не перезаписывается).

### CRUD

```csharp
using XCode;

var user = new UserInfo { UserName = "Zhang San", Password = "123456", Age = 18 };
user.Insert();
Console.WriteLine("Вставлена новая запись, id пользователя: " + user.Id);

var u2 = UserInfo.FindById(user.Id);
u2.Age = 19;
u2.Update();

var list = UserInfo.FindAll(UserInfo._.Age > 10 & UserInfo._.UserName == "Zhang San");
UserInfo.FindById(user.Id)?.Delete();
```

> При использовании кэша: менее 1000 сущностей → кэш всей таблицы; иначе обычные запросы / кэш одного объекта.

## Почему XCode

- **Собственная разработка**: полностью создан в Китае, без сторонних компонентов, полностью контролируем и обеспечен долгосрочной поддержкой.
- **Простота**: 90 % бизнес-сценариев требуют лишь операций с одной таблицей, без ручного написания SQL.
- **Совместимость с Dapper**: выполняет произвольные SQL-запросы и сопоставляет их с любой моделью сущностей; полностью совместим с практикой использования Dapper, добавляя кэширование, разделение чтения и записи и трассировку.
- **Предельная производительность**: многоуровневое кэширование на основном пути + пакетная оптимизация + соединения в памяти; скорость запросов может быть значительно выше, чем у обычного SQL.
- **Огромные данные**: собственные стратегии разбиения на страницы и шардирования; в промышленных проектах — десятки миллиардов строк на таблицу; алгоритмы разбиения на страницы адаптированы к разным базам данных.
- **Стабильность и зрелость**: более 20 лет эволюции и широкая производственная проверка; сохранена совместимость со старыми версиями .NET Framework (начиная с net45).
- **Автоматическая миграция**: модель/сущность — это и есть схема; новые поля синхронизируются автоматически при развёртывании, без дополнительных SQL-скриптов.
- **Распределённая эволюция**: собственные стратегии шардирования по таблицам / времени / первичному ключу для плавного разделения и масштабирования.
- **Подключаемость**: абстракция DAL + отдельные провайдеры; поддерживаются собственные адаптеры баз данных.

## Основные возможности

<details>
<summary><b>Моделирование и генерация кода</b> (5)</summary>

| Возможность | Ключевые особенности |
| --- | --- |
| XML-модель (Tables/Columns/Indexes) | Модель — единственный источник истины; атрибуты охватывают индексы, уникальные ограничения, значения по умолчанию, описания и расширенные свойства. |
| Генератор кода | `xcodetool` (глобальный инструмент / exe) или T4-шаблон VS превращает XML-модель в классы сущностей. |
| Класс данных (`.cs`) | Перезаписывается при каждой генерации; содержит поля и базовые запросы. |
| Бизнес-класс (`.Biz.cs`) | После первой генерации не перезаписывается; размещайте здесь собственную логику. |
| Автоматически генерируемые методы | Индексы и столбцы автоматически порождают вспомогательные методы `FindByXxx` / `Search` и шаблоны. |

</details>

<details>
<summary><b>Среда выполнения сущностей и DAL</b> (7)</summary>

| Компонент | Ответственность |
| --- | --- |
| `IEntity` / `Entity` | Насыщенная доменная модель, инкапсулирующая поля, валидацию и жизненный цикл. |
| `IEntityOperate` | Статическая точка входа операций (Find / FindAll / Query и т. д.). |
| `EntityFactory` | Фабрика кэша метаданных сущностей. |
| `EntitySession` (`Meta.Session`) | Контекст сущности на конкретном соединении/таблице с кэшем и статистикой уровня сессии. |
| `Meta` | Статический контекст сущности (схема таблицы, поля, кэши, политика шардирования и т. д.). |
| `DAL` / `IDatabase` / `IDbSession` | Унифицированный доступ к базе данных и операции с метаданными. |
| `CheckTables()` | Проверяет и синхронизирует схему при запуске/первом обращении — асинхронно или синхронно по необходимости. |

</details>

<details>
<summary><b>Query DSL</b> (8)</summary>

| Возможность | Ключевые особенности |
| --- | --- |
| `IQueryable<T>` LINQ (v12.0) | `Entity<T>.Query` возвращает `IQueryable<T>` с поддержкой стандартных LINQ-операций: `Where/OrderBy/Skip/Take/Count/First/ToList`. |
| Свободные запросы `DAL.Select<T>()` (v12.1) | `DAL.Select<T>()` возвращает `IQueryable<T>`, привязанный к текущему соединению, и поддерживает полностью цепочечные вызовы `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| Навигационные свойства (v12.1) | Fluent API `HasOne`/`HasMany` настраивает навигационные связи; `Include` строит пути и выполняет пакетную загрузку; `SelectBuilder` поддерживает JOIN по навигационным связям. |
| Встроенные условия `WhereIf` | `Query.WhereIf(condition, predicate)` и `FindAllWhereIf` обеспечивают динамическую фильтрацию. |
| `WhereExpression` | Цепочечная композиция выражений `&` / `\|` / `Contains` / `Between` / `Like`. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | Точки входа запросов; разбиение на страницы встроено в `PageFindAll`. |
| `Pager` / `PageParameter` | Несёт разбиение на страницы, сортировку, статистику `TotalCount` и расширения области данных. |
| Оконные функции (v12.0) | `SelectBuilder.Window` + `WindowFunction` поддерживают ROW_NUMBER/RANK/DENSE_RANK и агрегатные оконные функции. |

</details>

<details>
<summary><b>Многоуровневая система кэширования</b> (6)</summary>

Рассчитана на нагрузки с преобладанием чтения и редкой записью:

| Кэш | Ключевые особенности |
| --- | --- |
| `Meta.Count` | Быстрый кэш количества строк (при >1000 использует системные индексы; SQLite использует Max(identity) и асинхронную точную компенсацию). |
| `EntityCache` (`Meta.Cache.Entities`) | Кэш всей таблицы (рекомендуется для небольших таблиц <1000 строк; запрещён при >10000 строк). |
| `SingleCache` (`Meta.SingleCache[key]`) | Кэш отдельных объектов уровня словаря по первичному/альтернативному ключу; подходит для частых точечных выборок, например пользователей. |
| Политика истечения | По умолчанию 60 с. Просроченное чтение немедленно возвращает устаревшие данные + асинхронно их обновляет. Запись немедленно инвалидирует/обновляет кэши. |
| Осведомлённость о транзакциях | Внутри транзакции изменения накапливаются; после commit/rollback кэши единообразно очищаются или откатываются. |
| Вторичный кэш (v12.0) | `CacheInvalidator.Provider` подключает Redis и согласует инвалидацию кэша сущностей между процессами через механизм версий. |

</details>

<details>
<summary><b>Обратный инжиниринг и миграция</b> (3)</summary>

| Возможность | Ключевые особенности |
| --- | --- |
| Обратный инжиниринг схемы | Создаёт/изменяет схемы таблиц и индексы из сущностей в обратном порядке, автоматически поддерживая их согласованность. |
| Политика миграции на уровне сущности | Конфигурация `Migration` уровня таблицы (атрибут модели `Table` / `[BindTable]` / переопределение при запуске через `TableItem`) управляет стратегией обратного инжиниринга для каждой сущности (Off / ReadOnly / On / Full). |
| Извлечение модели и межбазовая миграция | Поддерживает извлечение модели из любой базы данных + межбазовую миграцию данных (с сопутствующим инструментом DataMigration). |

</details>

<details>
<summary><b>Шардирование (ShardPolicy)</b> (3)</summary>

| Возможность | Ключевые особенности |
| --- | --- |
| Абстракция `ShardPolicy` | Пример `TimeShardPolicy`: имя таблицы Table_yyyyMMdd по дате. |
| Прозрачная маршрутизация | Бизнес-код по-прежнему вызывает Find / Insert / Update и не заботится о фактическом имени таблицы. |
| Собственные стратегии | Настраиваемые стратегии по хэшу первичного ключа / времени / диапазону. |

</details>

<details>
<summary><b>Транзакции и согласованность кэша</b> (3)</summary>

| Сценарий | Ключевые особенности |
| --- | --- |
| Нетранзакционная запись | Запись немедленно инвалидирует связанные кэши и асинхронно перестраивает их, одновременно пытаясь напрямую обновить объекты в памяти для согласованности чтения и записи. |
| Commit | Внутри транзакции кэши всей таблицы не очищаются; локально изменяются только затронутые объекты; после commit они очищаются или обновляются единообразно. |
| Rollback | При откате изменения, сделанные внутри транзакции, отменяются. |

</details>

<details>
<summary><b>Оптимизация производительности</b> (6)</summary>

| Приём | Ключевые особенности |
| --- | --- |
| Многоуровневое кэширование | Удерживает горячие запросы в стороне от базы данных. |
| Пакетная запись | Объединяет операции с несколькими полями и записями (внутренняя оптимизация). |
| Алгоритмы разбиения на страницы | Выбирает оптимальную стратегию для каждой базы данных/версии. |
| Ленивость/асинхронность | Количество строк, проверка модели и обновление кэша могут выполняться асинхронно. |
| Кэш рефлексии / ускорение делегатами | Предварительно прогревает аксессоры свойств сущностей. |
| Соединение в памяти | Сначала кэширует основную таблицу, затем выполняет «псевдосоединения» в памяти. |

</details>

<details>
<summary><b>Область данных и мультитенантность</b> (5)</summary>

| Возможность | Ключевые особенности |
| --- | --- |
| Область данных | Управление доступом к данным на уровне строк с пятью областями: «Все / Отдел и подотделы / Отдел / Только свои / Настраиваемая». |
| Подключение области | `DataScopeContext` + `DataScopeInterceptor` автоматически применяют фильтры запросов, владельца по умолчанию при вставке и проверку при обновлении/удалении. |
| Включение в сущности | Сущности реализуют `IUserScope` / `IDepartmentScope` / `IDataScope`; руководители отделов автоматически включаются в видимую область, а собственные данные всегда доступны. |
| Мультитенантность | После реализации сущностью `ITenantScope` `TenantInterceptor` автоматически добавляет фильтры арендатора в запросы и проверяет/заполняет идентификатор арендатора при записи; EntityBuilder автоматически реализует `ITenantScope` для бизнес-классов, содержащих столбец `TenantId`. |
| Подробности | Подробнее см. `Doc/数据权限.md` и `Doc/权限管理.md`. |

</details>

<details>
<summary><b>Конфигурация нескольких баз данных</b> (4)</summary>

| Возможность | Ключевые особенности |
| --- | --- |
| SQLite по умолчанию | SQLite используется по умолчанию для разработки (без конфигурации). |
| Настройки подключения | При развёртывании настройте `XCode_{ConnName}` в файле конфигурации или в переменных среды. |
| Идентификатор провайдера | Строка подключения должна содержать идентификатор провайдера (например: `provider=MySql;server=...;user=...;******;database=...;`). |
| Несколько подключений | Несколько имён подключений к базам данных (ConnName) можно использовать совместно в одном процессе. |

</details>

### Примеры использования

#### Динамические условия и разбиение на страницы

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### Обновление указанных полей (обходит кэш; не рекомендуется для обычного использования)

```csharp
UserInfo.Update(UserInfo._.UserName == "Li Si" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### Пользовательская сортировка и проекция столбцов

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### Индексы и генерируемые методы

Добавьте индексы в модель:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

После повторной генерации автоматически появляются `FindByUserName`, вспомогательные методы для комбинированных условий / шаблоны Search.

Стратегия кэша сущностей: когда `Meta.Session.Count < 1000`, используйте поиск по коллекции в памяти; иначе обращайтесь к базе данных или к кэшу одного объекта.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### Пример шардирования

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // настраиваемая политика имени базы данных
    TablePolicy = "{0}_{1:yyyyMMdd}", // шаблон имени таблицы
    Step = TimeSpan.FromDays(1)
};
```

Весь остальной код, например Insert / Query, остаётся неизменным и автоматически маршрутизируется в соответствующую таблицу даты.

#### Исходные примеры (сохранены)

<details>
<summary><b>Исходные примеры CRUD и сложных запросов</b></summary>

##### Создание, чтение, обновление, удаление

```csharp
var user = new UserInfo();
user.UserName = "Zhang San";
user.Password = "123456";
user.Age = 18;
user.Insert();
Console.WriteLine("Вставлена новая запись, id пользователя: " + user.Id);

var u = UserInfo.FindById(1);
u.UserName = "Zhang San";
u.Password = "123456";
u.Age = 19;
u.Update();

u = UserInfo.FindById(1);
Console.WriteLine($"ID пользователя={u.Id}, возраст обновлён на: {u.Age}");
```

##### Сложный запрос

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Zhang San" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### Бенчмарки

| Возможность | Показатель (типовая среда) | Примечания |
| ---- | ---------------- | ---- |
| Вставка на одной машине | до ~890 тыс. TPS | комбинированные тесты пакетов / кэша + SQLite / RAM-диска |
| Запрос на одной машине | до ~1,8 млрд QPS | сценарии небольших таблиц + кэша сущностей / кэша одного объекта |
| Объём данных на таблицу | десятки миллиардов в производстве | стратегии разбиения на страницы + шардирования |

> Фактическая производительность зависит от типа базы данных / оборудования / стратегии шардирования / доли попаданий в кэш.

### FAQ

- Почему первый Count выполняется быстро? `Meta.Count` использует системные индексы; SQLite может сначала взять максимальное значение identity, а затем асинхронно уточнить его.
- Насколько быстро кэш становится согласованным после обновления? Записи в текущем процессе отражаются немедленно; между процессами дождитесь истечения кэша или используйте активную стратегию инвалидации.
- Можно ли отключить автоматическую миграцию? Установите `Migration=Off` (глобально или для отдельной таблицы) либо используйте ReadOnly/On/Full по необходимости.
- Сложные запросы к нескольким таблицам? Рекомендуются несколько запросов к одной таблице + соединение в памяти (быстрее при попаданиях в кэш и понятнее по структуре).

## Документация

- [Навигация по документации XCode](Doc/XCode文档导航.md): полный индекс документов, сгруппированный по модулям
- [Руководство пользователя XCode](Doc/XCode使用手册.md): сквозной обзор использования
- [Архитектурный дизайн](Doc/架构设计.md): слои, компоненты и ключевые проектные решения
- [Многоязычная локализация](Doc/多语言本地化.md): модель сообщений, таблицы языков и переопределения во время выполнения
- Онлайн-документация: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): история версий

## Участие в проекте

### Сборка и тестирование

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- Добавляйте тестовые случаи в `XUnitTest.XCode`; предложения, связанные с производительностью, должны сопровождаться бенчмарками или объяснениями.
- Соблюдайте соглашения репозитория (строгое именование, multi-TFM, XML-комментарии, условная компиляция).
- Изменения публичного API требуют стратегии миграции (Obsolete → удаление).

### Релиз

Отправьте тег с префиксом `v` (например, `v2026.1018`), чтобы запустить `.github/workflows/publish.yml`. Рабочий процесс упаковывает XCode, XCodeTool и пакеты провайдеров (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`) и публикует их в NuGet.org и GitHub Packages.

### Обратная связь

- Issues / PR приветствуются: оптимизация производительности / новые провайдеры баз данных / улучшение документации.
- Перед отправкой убедитесь, что `dotnet build` и соответствующие модульные тесты проходят; соблюдайте соглашения репозитория по стилю кода и сообщениям коммитов.
- Сообщайте об ошибках и предложениях через [Issue](https://github.com/NewLifeX/NewLife.XCode/issues); Stars и PR приветствуются.

## Карта экосистемы

Экосистема NewLife организована по уровням зависимостей: каждый проект версионируется и выпускается независимо. Приведённая ниже карта дословно совпадает во всех репозиториях NewLife; каждый проект ссылается на репозиторий с исходным кодом и соответствующий пакет NuGet.

| Проект | Что делает | Загрузки |
| --- | --- | --- |
| **Базовый слой** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Базовая библиотека экосистемы NewLife: логирование, конфигурация, кэширование, сетевые функции, сериализация, планировщик задач и APM-трассировка в одном наборе, сочетающем высокую производительность с минимальными выделениями памяти. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Высокопроизводительное промежуточное ПО для данных на .NET: многоуровневый кэш, автоматическое секционирование таблиц и баз данных и строго типизированные запросы позволяют работать с таблицами в десятки миллиардов строк; поддерживаются десятки СУБД. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Высокопроизводительная библиотека сетевого взаимодействия для .NET с поддержкой TCP/UDP и SRMP: на одной машине измерено 1,77 млн pps и 4 млн долгоживущих TCP-соединений. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Единая платформа удалённого взаимодействия для .NET: на базе SRMP, HTTP и WebSocket реализованы RPC, потоковая передача, доставка команд устройствам и автоматическое обновление. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Кроссплатформенная сервисная платформа для длительно работающих .NET-приложений: устанавливает программу как системную службу и централизованно обеспечивает запуск, остановку, мониторинг, перезапуск и самовосстановление. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Набор шаблонов dotnet new для проектов NewLife: панели администрирования, WebApi, уровень данных, фоновые задачи, системные демоны и сетевые сервисы. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Хранение данных и обмен сообщениями** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Высокопроизводительный клиент Redis для .NET: задержка в микросекундах, встроенные пул соединений и очереди сообщений, поддержка Redis в Alibaba Cloud, Tencent Cloud и Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Полностью управляемый клиент RocketMQ для .NET: подключение по двум протоколам, Remoting и gRPC, без сторонних зависимостей; совместим с Apache RocketMQ и облачными очередями сообщений разных провайдеров. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Реализация протокола MQTT без сторонних зависимостей: один пакет предоставляет и клиент, и брокер, охватывает версии 3.1–5.0 и включает кластеризацию, мосты и движок правил. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Гибридная база данных на чистом C#: работает во встраиваемом и сетевом режимах; единый движок объединяет реляционное хранилище, временные ряды, очередь сообщений и хранилище «ключ — значение». Для резервной копии и переноса достаточно скопировать папку. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Драйвер MySQL ADO.NET на чистом C# без сторонних зависимостей: конвейерная пакетная запись и асинхронность на всём пути выполнения повышают пропускную способность; поддерживает XCode и EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Драйвер TDengine ADO.NET на чистом C#: по адресу автоматически выбирает REST, WebSocket или нативный RPC; для первых двух локальные динамические библиотеки не требуются. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Драйвер ADO.NET на чистом C# без сторонних зависимостей: один пакет поддерживает PrestoDB и Trino, в первую очередь адаптирован к XCode, а также поддерживает EF Core/EF6 в режиме только для чтения. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web и распределённые системы** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Инфраструктура для быстрой разработки административных панелей на .NET: достаточно определить сущности, чтобы получить панель с правами пользователей и стандартным API; встроены SSO, сервер OAuth и мультиарендность. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Интерфейсная тема Cube на Vue 3 и Element Plus: после определения контроллеров и метаданных полей на сервере сразу получаются готовые CRUD-страницы; поддерживаются локальные переопределения и подключение в качестве микрофронтенда. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Интерфейсная тема Cube на React 19 и Ant Design 6: по метаданным полей с сервера строит списки и формы; вместе с NewLife.Cube достаточно подключить пакет, чтобы получить полноценную административную панель. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Единая платформа для распределённых приложений: регистрация и обнаружение, конфигурация, мониторинг, публикация и шлюз; для подключения достаточно двух строк кода в приложении и одного агента на узле. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Платформа распределённого планирования задач и вычислений над данными в реальном времени на чистом .NET: большие задачи делятся на параллельные шарды, при сбое выполнение автоматически повторяется, а бизнес-логике достаточно написать один Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI, пользовательские интерфейсы и компьютерное зрение** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Открытая базовая библиотека AI для .NET: единый интерфейс IChatClient для подключения 47 поставщиков моделей; поддерживает вызов функций, MCP, мультимодальность и мультиагентные сценарии. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Открытая стандартная веб-система диалога и AI-шлюз на основе NewLife.AI: диалоги с несколькими моделями, управление навыками и учёт использования; развёртывается отдельно или встраивается в ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Полностью управляемая базовая библиотека изображений для .NET: кодирование и декодирование многих форматов, обработка пикселей и 2D-рендеринг без системных графических компонентов; поддерживает NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Кроссплатформенный UI-фреймворк для промышленных HMI, панелей мониторинга и офисных приложений на китайском импортозамещающем ИТ-стеке: полностью управляемый, предоставляет дерево интерфейса, компоновку, стили и маршрутизацию ввода; приоритет — нативный мост, запасной вариант — собственная отрисовка. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Библиотека компьютерного зрения для .NET: преобразует пиксели в пригодные для поиска и принятия решений результаты — текст, штрихкоды, объекты и лица; движок распознавания можно заменять. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Библиотека машинного обучения для табличных и потоковых данных на .NET: четыре шага — получение данных, обучение, сохранение и прогнозирование — превращают бизнес-таблицу в готовую к развёртыванию модель; результаты внешнего обучения можно использовать через ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Промышленность и IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Стандартная библиотека IoT: унифицированные интерфейсы драйверов, модель устройства и транспортные контракты отделяют IoT-платформу от аппаратных драйверов; содержит общие драйверы для последовательного порта, TCP, HTTP и других каналов. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Библиотека промышленного протокола Modbus: реализованы ведущая и ведомая стороны, 19 функциональных кодов и передача по TCP/UDP/RTU/ASCII; поддерживает объединение последовательных адресов для пакетного сбора данных. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Библиотека протокола Siemens S7: полностью управляемый доступ к семействам от S7-200 до S7-1500, чтение и запись DB и областей ввода-вывода, встроенный симулятор ПЛК; может использоваться как стандартный драйвер IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Библиотека протоколов ПЛК Omron: FINS/TCP, FINS/UDP и HostLink охватывают модели с сетевым интерфейсом и последовательным портом; без сторонних зависимостей реализованы чтение и запись областей памяти и мониторинг устройств. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Библиотека связи с ПЛК Mitsubishi: последовательный FxLinks и кадры MC и SLMP по Ethernet охватывают семейства FX, Q, iQ-R и другие; полностью управляемая, без зависимости от коммерческих лицензируемых библиотек. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Драйвер связи с ПЛК Schneider: на основе Modbus TCP разбирает нативные адреса %MW, %M, %I, %QW и другие; чтение и запись по тегам и автоматическое преобразование типов скрывают детали протокола. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Драйверы протоколов OPC UA и OPC DA: оба типа OPC-серверов объединены в единый интерфейс чтения и записи точек IoT; результаты содержат код качества и метку времени; ориентированы на управление технологическими процессами и сбор данных в производстве. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Стек протокола автоматизации зданий BACnet/IP: полностью управляемая реализация обнаружения устройств, чтения и записи свойств, подписки на изменения COV и обработки тревожных событий; есть клиент и сервер, может использоваться как драйвер IoT-платформы. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Полный стек сетевого сервера и сервера приложений LoRaWAN: реализован на чистом C#, подключает шлюзы Semtech, поддерживает активацию OTAA/ABP, нисходящее планирование для классов A/C и сохранение данных. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Лёгкая IoT-платформа и пограничный шлюз: собирает данные устройств через драйверы NewLife.IoT, передаёт их внешним системам по HTTP/MQTT и доставляет команды управления; может служить каркасом для собственной платформы. | — |
| **Телематика транспорта** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Полный контур позиционирования и мониторинга транспорта JT/T 808: три версии протокола — 2011, 2013 и 2019 — и более 70 типов сообщений; в комплекте TCP-шлюз, веб-панель управления и сервис-потребитель. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Протокол взаимодействия платформ JT/T 809: клиент и сервер для вышестоящих и нижестоящих платформ транспортного надзора, шифрование канала, три версии бизнес-сообщений — 2011, 2013 и 2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Протокол автомобильного видео JT/T 1078: разбирает RTP и переупаковывает его в FLV/fMP4, обеспечивает приём по TCP/UDP, прямые трансляции через HTTP/WebSocket и воспроизведение записей. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Прикладные компоненты** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Открытая библиотека офисных документов для .NET: без внешних зависимостей читает и записывает Excel, Word, PPT, PDF и другие форматы; для редактирования с помощью AI предоставляет снимок структуры и патчи по якорям. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Кроссплатформенная библиотека обработки звука для .NET: кодеки, DSP, предобработка речи и чтение/запись контейнеров реализованы в первую очередь на полностью управляемом коде; сигнальную цепочку можно свободно комбинировать. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Библиотека видео для .NET, ориентированная на мониторинг IoT и потоковое вещание в реальном времени: покадровый API для работы с кодеками, контейнерами и публикацией потока; охватывает ONVIF, GB/T 28181 и другие видеосценарии. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Единый интерфейс IMap объединяет геосервисы Baidu, AMap, Tencent, Tianditu и других: встроены взаимное преобразование координат и механизм автоматического отключения при сбоях для нескольких ключей; сменить поставщика можно без изменений в бизнес-коде. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Серверная библиотека геолокации IPv4: в офлайн-режиме двоичный поиск по отображённому в память файлу избавляет от загрузки всей таблицы; онлайн-режим доступен как опция и использует кэш; файлы данных обновляются автоматически. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Офлайн-библиотека китайских праздников для учёта посещаемости, составления графиков и тарификации: содержит праздничные дни и переносы выходных за прошедшие годы, умеет рассчитывать праздники на будущие годы, а также включает лунный календарь и 24 солнечных сезона. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Инструменты и продукты** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Кроссплатформенный офлайн-инструментарий для разработчиков и инженеров эксплуатации: генерация кода, отладка сетей и промышленного оборудования, шифрование и расшифровка, работа с регулярными выражениями и текстом, а также другие повседневные задачи. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Библиотека управления порядком выполнения тестов xUnit: поддерживает запуск в порядке исходного кода и указание приоритета атрибутом TestOrder, чтобы зависимые по порядку тесты выполнялись как ожидается. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Хост прокси-сервера: в одном процессе одновременно обслуживает NAT-перенаправление портов, прямой и обратный HTTP-прокси; устанавливается как системная служба, поддерживает горячую перезагрузку конфигурации и NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Готовая к работе платформа для самостоятельного размещения Git: поддерживает публичные и приватные репозитории, права доступа двух уровней — для команд и отдельных пользователей, встроенные просмотр кода, Blame и аудит операций. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Установщик среды выполнения .NET, запускаемый на старом хосте: автоматически выбирает версию LTS/STS для системы и устанавливает её в тихом режиме; работает в старых версиях Windows и Linux. | — |

> Бейджи показывают основной пакет NuGet каждого проекта; для OPC рядом показаны пакеты UA и DA. Остальные тематические пакеты, пакеты расширений и сопутствующие пакеты смотрите на соответствующих страницах NuGet. Другие компоненты, не перечисленные в таблице (расширения Office, различные драйверы протоколов, темы оформления и т. п.), см. в [организации NewLifeX](https://github.com/NewLifeX) и на [newlifex.com](https://newlifex.com).

## Команда

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Команда NewLife основана в 2002 году; более двадцати лет она работает в экосистеме технологий .NET, IoT и AI, ведёт почти сотню открытых проектов (в карту экосистемы входят 48 основных проектов) и следует девизу «в учении нет старших — мастерство приносит уважение».

Открытые проекты охватывают энергетику, логистику и экспресс-доставку, здравоохранение, автомобильную электронику, промышленную автоматизацию, образование, трансграничную электронную коммерцию, управление предприятиями, интернет-индустрию, большие данные и сферу импортозамещения ИТ, предоставляя для этих отраслей интегрированные программно-аппаратные решения.

Компоненты с открытым исходным кодом скачали с NuGet <!--nuget-total:start-->6.97M<!--nuget-total:end--> раз (по всей экосистеме, по состоянию на 2026-12).

Сайт: https://newlifex.com · Организация с открытым исходным кодом: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>Официальный аккаунт WeChat: 智能大石头 (отсканируйте, чтобы подписаться)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Лицензия

MIT, полностью открытая. Разрешены коммерческое использование / модификация / распространение (для частных развёртываний вы можете заменить "NewLife" на бренд вашего предприятия). Сертификат строгого имени `newlife.snk` встроен.

> Если этот проект вам помог, поставьте Star, поделитесь им с командой или пришлите предложения по улучшению через Issue/PR.
