# NewLife.XCode - Middleware de datos / Super ORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

**NewLife.XCode** es un middleware de datos .NET de alto rendimiento centrado en «CRUD + rendimiento extremo + datos masivos». Incluye caché multinivel, modelado y migración automáticos, sharding, consultas fuertemente tipadas y migración entre bases de datos. Es compatible con MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner y muchas más. Los despliegues en producción alcanzan decenas de miles de millones de filas por tabla, y el rendimiento de consulta puede llegar a miles de millones de QPS (con estrategias de caché).

Documentación: https://newlifex.com/xcode   Grupos QQ de la comunidad: 1600800 / 1600838

**Contenido**: [Inicio rápido](#inicio-rápido) · [Por qué XCode](#por-qué-xcode) · [Funciones principales](#funciones-principales) · [Mapa del ecosistema](#mapa-del-ecosistema) · [Documentación](#documentación) · [Contribuir](#contribuir) · [Equipo](#equipo) · [Licencia](#licencia)

## Bases de datos compatibles

XCode accede a cada base de datos mediante un paquete de controlador ADO.NET independiente. Instale el paquete correspondiente a su base de datos; si falta el controlador, el mensaje de error también indica el paquete que debe agregar. Actualmente se admiten **33 proveedores de protocolo de comunicación** (relacionales, embebidos, de series temporales, columnares, documentales, de consulta federada y almacenes de datos en la nube), que cubren **55 bases de datos** en total: 33 proveedores dedicados más **22 bases de datos compatibles con protocolo** que reutilizan el proveedor MySQL, PostgreSQL o Prometheus.

| Base de datos | Proveedor | Paquete NuGet del controlador | Tipo |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | Relacional |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | Relacional |
| PostgreSQL | `PostgreSQL` | `Npgsql` | Relacional |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | Relacional |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | Integrada |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | Relacional |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | Relacional |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | Relacional |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | Relacional |
| Kingbase | `KingBase` | `Kdbndp` | Relacional |
| HighGo | `HighGo` | `Nhgdb` | Relacional |
| VastBase | `VastBase` | `Npgsql` | Relacional |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | Relacional |
| Hana | `Hana` | `Sap.Data.Hana` | En memoria |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | Multimodelo |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | Columnar |
| Vertica | `Vertica` | `Vertica.Data` | Columnar |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | Columnar |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | OLAP integrado |
| Snowflake | `Snowflake` | `Snowflake.Data` | Almacén de datos en la nube |
| Teradata | `Teradata` | `Teradata.Client.Provider` | Almacén de datos en la nube |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | Nube |
| TDengine | `TDengine` | NewLife.TDengine | Series temporales |
| InfluxDB | `InfluxDB` | Incluido | Series temporales |
| OpenTSDB | `OpenTSDB` | Incluido | Series temporales |
| IoTDB | `IoTDB` | Incluido | Series temporales |
| Prometheus | `Prometheus` | Incluido | Series temporales |
| MongoDB | `MongoDB` | `MongoDB.Driver` | Documental |
| Presto | `Presto` | `NewLife.Presto` | Federada |
| Trino | `Trino` | `NewLife.Presto` | Federada |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | Integrada / red |
| SonnetDB | `SonnetDB` | `SonnetDB` | Integrada / remota |
| Network | `Network` | Incluido | Virtual |

Las bases de datos compatibles con protocolo no necesitan un proveedor nuevo; el nombre del proveedor en la cadena de conexión activa el alias integrado:

| Base de datos | Proveedor reutilizado | Alias de proveedor en la conexión |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (modo MySQL) | `MySql` | `oceanbase` |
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

El mismo catálogo está disponible en tiempo de ejecución mediante `DatabaseProducts.All`; `DatabaseProducts.ProtocolCount` y `DatabaseProducts.Count` devuelven los dos totales. Los proveedores Access y SqlCe se conservan pero están deshabilitados.

## Inicio rápido

### Instalación

Referencia NuGet (cualquier proyecto):

```
dotnet add package NewLife.XCode
```

O usa el andamiaje de plantillas:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> El certificado de nombre seguro (strong name) viene integrado (newlife.snk); puedes recompilar para un framework empresarial privado.

### Definir el modelo (db.xml)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Tables Version="1.0" Output="MyEntity" NameSpace="Model" BaseClass="Entity" ConnName="DB">
  <Table Name="UserInfo" Description="Información del usuario">
    <Columns>
      <Column Name="Id" DataType="Int32" Identity="True" PrimaryKey="True" Description="Id del miembro" />
      <Column Name="UserName" DataType="String" Nullable="False" Description="Nombre del miembro" />
      <Column Name="Password" DataType="String" Nullable="False" Description="Contraseña del miembro" />
      <Column Name="Age" DataType="Int32" Description="Edad del miembro" />
    </Columns>
  </Table>
</Tables>
```

### Generar las clases de entidad

- Descarga xcodetool.exe en el directorio y haz doble clic, o ejecuta: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- Genera: 用户信息.cs (clase de datos, se sobrescribe) + 用户信息.Biz.cs (clase de negocio, no se sobrescribe).

### CRUD

```csharp
using XCode;

var user = new UserInfo { UserName = "Zhang San", Password = "123456", Age = 18 };
user.Insert();
Console.WriteLine("Se insertó un nuevo registro, id de usuario: " + user.Id);

var u2 = UserInfo.FindById(user.Id);
u2.Age = 19;
u2.Update();

var list = UserInfo.FindAll(UserInfo._.Age > 10 & UserInfo._.UserName == "Zhang San");
UserInfo.FindById(user.Id)?.Delete();
```

> Al usar cachés: menos de 1000 entidades → caché de tabla completa; en caso contrario, usa consultas normales / caché de objeto único.

## Por qué XCode

- **Desarrollo propio y original**: desarrollado íntegramente en China sin componentes de terceros, autocontrolado y respaldado por un mantenimiento a largo plazo.
- **Simplicidad**: el 90 % de los escenarios de negocio solo necesitan operaciones de entidad sobre una única tabla, sin SQL escrito a mano.
- **Compatible con Dapper**: ejecuta consultas SQL arbitrarias y las mapea a cualquier modelo de entidad; totalmente compatible con el uso de Dapper y, además, con caché, separación lectura/escritura y trazabilidad.
- **Rendimiento extremo**: caché multinivel en la ruta crítica + optimización por lotes + joins en memoria; la velocidad de consulta puede superar ampliamente al SQL puro.
- **Datos masivos**: estrategias nativas de paginación y sharding; proyectos en producción alcanzan decenas de miles de millones de filas por tabla; los algoritmos de paginación se adaptan a múltiples bases de datos.
- **Estable y maduro**: más de 20 años de evolución y una amplia validación en producción; mantiene la compatibilidad con versiones anteriores de .NET Framework (desde net45).
- **Migración automática**: el modelo/entidad es el esquema; los nuevos campos se sincronizan automáticamente al desplegar, sin scripts SQL adicionales.
- **Evolución distribuida**: estrategias nativas de sharding por tabla / tiempo / clave primaria para una división y un escalado fluidos.
- **Conectable**: abstracción DAL + proveedores separados; se admiten adaptadores de base de datos personalizados.

## Funciones principales

<details>
<summary><b>Modelado y generación de código</b> (5)</summary>

| Característica | Características clave |
| --- | --- |
| Modelo XML (Tables/Columns/Indexes) | El modelo es la única fuente de verdad; los atributos cubren índices, restricciones únicas, valores predeterminados, descripciones y propiedades extendidas. |
| Generador de código | `xcodetool` (herramienta global / exe) o la plantilla T4 de VS convierten el modelo XML en clases de entidad. |
| Clase de datos (`.cs`) | Se sobrescribe en cada generación; contiene los campos y las consultas básicas. |
| Clase de negocio (`.Biz.cs`) | No se sobrescribe tras la primera generación; coloca aquí la lógica personalizada. |
| Métodos autogenerados | Los índices y las columnas producen automáticamente métodos auxiliares `FindByXxx` / `Search` y plantillas. |

</details>

<details>
<summary><b>Motor de entidades y DAL</b> (7)</summary>

| Componente | Responsabilidad |
| --- | --- |
| `IEntity` / `Entity` | Modelo de dominio enriquecido que encapsula campos, validación y ciclo de vida. |
| `IEntityOperate` | Punto de entrada estático para operaciones (Find / FindAll / Query, etc.). |
| `EntityFactory` | Fábrica de caché de metadatos de entidades. |
| `EntitySession` (`Meta.Session`) | Contexto de una entidad en una conexión/tabla concreta, con caché y estadísticas a nivel de sesión. |
| `Meta` | Contexto estático de la entidad (esquema de tabla, campos, cachés, política de sharding, etc.). |
| `DAL` / `IDatabase` / `IDbSession` | Acceso unificado a la base de datos y operaciones de metadatos. |
| `CheckTables()` | Comprueba y sincroniza el esquema al iniciar/primer acceso, de forma asíncrona o síncrona según sea necesario. |

</details>

<details>
<summary><b>DSL de consultas</b> (8)</summary>

| Capacidad | Características clave |
| --- | --- |
| LINQ con `IQueryable<T>` (v12.0) | `Entity<T>.Query` devuelve `IQueryable<T>`, con soporte para operaciones LINQ estándar como `Where/OrderBy/Skip/Take/Count/First/ToList`. |
| Consultas fluidas `DAL.Select<T>()` (v12.1) | `DAL.Select<T>()` devuelve `IQueryable<T>` vinculado a la conexión actual, con llamadas fluidas totalmente encadenadas `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| Propiedades de navegación (v12.1) | La Fluent API `HasOne`/`HasMany` configura relaciones de navegación; `Include` construye rutas y carga por lotes; `SelectBuilder` admite JOIN entre relaciones de navegación. |
| Condiciones en línea `WhereIf` | `Query.WhereIf(condition, predicate)` y `FindAllWhereIf` permiten el filtrado dinámico. |
| `WhereExpression` | Composición encadenable de expresiones `&` / `\|` / `Contains` / `Between` / `Like`. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | Puntos de entrada de consulta, con paginación integrada en `PageFindAll`. |
| `Pager` / `PageParameter` | Transporta paginación, ordenación, estadísticas de `TotalCount` y extensiones de alcance de datos. |
| Funciones de ventana (v12.0) | `SelectBuilder.Window` + `WindowFunction` admiten ROW_NUMBER/RANK/DENSE_RANK y funciones de ventana de agregación. |

</details>

<details>
<summary><b>Sistema de caché multinivel</b> (6)</summary>

Diseñado para cargas con muchas lecturas y pocas escrituras:

| Caché | Características clave |
| --- | --- |
| `Meta.Count` | Caché rápido del número de filas (usa índices del sistema cuando >1000; SQLite usa Max(identity) más una compensación exacta asíncrona). |
| `EntityCache` (`Meta.Cache.Entities`) | Caché de tabla completa (recomendado para tablas pequeñas de <1000 filas; prohibido por encima de 10000 filas). |
| `SingleCache` (`Meta.SingleCache[key]`) | Caché de objeto único a nivel de diccionario por clave primaria/alterna; adecuado para búsquedas puntuales frecuentes como usuarios. |
| Política de expiración | 60 s por defecto. Las lecturas expiradas devuelven datos obsoletos de inmediato y se refrescan de forma asíncrona. Las escrituras invalidan/actualizan las cachés de inmediato. |
| Integración con transacciones | Dentro de una transacción, las modificaciones se acumulan; las cachés se limpian o revierten de forma uniforme tras el commit/rollback. |
| Caché de segundo nivel (v12.0) | `CacheInvalidator.Provider` inyecta Redis y coordina la invalidación de la caché de entidades entre procesos mediante un mecanismo de versión. |

</details>

<details>
<summary><b>Ingeniería inversa y migración</b> (3)</summary>

| Capacidad | Características clave |
| --- | --- |
| Ingeniería inversa del esquema | Crea/modifica esquemas de tabla e índices a partir de las entidades en sentido inverso, manteniéndolos consistentes automáticamente. |
| Política de migración por entidad | La configuración `Migration` a nivel de tabla (atributo `Table` del modelo / `[BindTable]` / sobrescritura de `TableItem` al iniciar) controla la estrategia de ingeniería inversa de cada entidad (Off / ReadOnly / On / Full). |
| Extracción de modelos y migración entre bases de datos | Admite la extracción de modelos desde cualquier base de datos + migración de datos entre bases de datos (con la herramienta complementaria DataMigration). |

</details>

<details>
<summary><b>Sharding (ShardPolicy)</b> (3)</summary>

| Capacidad | Características clave |
| --- | --- |
| Abstracción `ShardPolicy` | Ejemplo `TimeShardPolicy`: nombre de tabla Table_yyyyMMdd por fecha. |
| Enrutamiento transparente | El código de negocio sigue llamando a Find / Insert / Update y no le importa el nombre real de la tabla. |
| Estrategias personalizadas | Estrategias personalizables de hash de clave primaria / tiempo / rango. |

</details>

<details>
<summary><b>Transacciones y consistencia de caché</b> (3)</summary>

| Escenario | Características clave |
| --- | --- |
| Escrituras no transaccionales | Las escrituras invalidan de inmediato las cachés relacionadas y las reconstruyen de forma asíncrona, a la vez que intentan actualizar directamente los objetos en memoria para mantener la consistencia lectura/escritura. |
| Commit | Dentro de una transacción, no se limpian las cachés de tabla completa; solo se modifican localmente los objetos afectados; tras el commit se limpian o refrescan de forma uniforme. |
| Rollback | Al revertir, se deshacen los cambios realizados dentro de la transacción. |

</details>

<details>
<summary><b>Optimizaciones de rendimiento</b> (6)</summary>

| Técnica | Características clave |
| --- | --- |
| Caché multinivel | Mantiene las consultas frecuentes fuera de la base de datos. |
| Escrituras por lotes | Fusiona operaciones de varios campos y varios registros (optimización interna). |
| Algoritmos de paginación | Elige la estrategia óptima según la base de datos/versión. |
| Perezoso/asíncrono | El recuento de filas, la comprobación del modelo y el refresco de la caché pueden ejecutarse de forma asíncrona. |
| Caché de reflexión / aceleración por delegados | Precalienta los accesores de propiedades de las entidades. |
| Asociación en memoria | Cachea primero la tabla principal y luego realiza «pseudo joins» en memoria. |

</details>

<details>
<summary><b>Alcance de datos y multiinquilino</b> (5)</summary>

| Capacidad | Características clave |
| --- | --- |
| Alcance de datos | Control de acceso a datos a nivel de fila con cinco alcances: «Todos / Departamento y subdepartamentos / Departamento / Solo propio / Personalizado». |
| Configuración del alcance | `DataScopeContext` + `DataScopeInterceptor` aplican automáticamente filtros de consulta, la propiedad predeterminada al insertar y la validación al actualizar/eliminar. |
| Adopción por entidad | Las entidades implementan `IUserScope` / `IDepartmentScope` / `IDataScope`; los responsables de departamento se incluyen automáticamente en el alcance visible y los datos propios siempre son accesibles. |
| Multiinquilino | Tras implementar `ITenantScope`, `TenantInterceptor` añade automáticamente filtros de inquilino en las consultas y valida/rellena el identificador de inquilino en las escrituras; EntityBuilder implementa automáticamente `ITenantScope` para las clases de negocio que contienen una columna `TenantId`. |
| Detalles | Consulta `Doc/数据权限.md` y `Doc/权限管理.md` para más detalles. |

</details>

<details>
<summary><b>Configuración multibase de datos</b> (4)</summary>

| Capacidad | Características clave |
| --- | --- |
| SQLite por defecto | SQLite es el valor predeterminado para desarrollo (configuración cero). |
| Ajustes de conexión | En el despliegue, configura `XCode_{ConnName}` en el archivo de configuración o en las variables de entorno. |
| Identificador de proveedor | La cadena de conexión debe incluir el identificador del proveedor (por ejemplo: `provider=MySql;server=...;user=...;******;database=...;`). |
| Múltiples conexiones | Se pueden usar varios nombres de conexión (ConnName) de base de datos juntos en el mismo proceso. |

</details>

### Ejemplos de uso

#### Condiciones dinámicas y paginación

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### Actualización de campos específicos (omite la caché; no recomendado para uso habitual)

```csharp
UserInfo.Update(UserInfo._.UserName == "Li Si" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### Ordenación personalizada y proyección de columnas

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### Índices y métodos generados

Añade índices al modelo:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

Tras la regeneración, aparecen automáticamente `FindByUserName` y métodos auxiliares de condiciones combinadas / plantillas Search.

Estrategia de caché de entidades: cuando `Meta.Session.Count < 1000`, usa búsquedas en la colección en memoria; en caso contrario, acude a la base de datos o a la caché de objeto único.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### Ejemplo de sharding

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // política personalizable del nombre de base de datos
    TablePolicy = "{0}_{1:yyyyMMdd}", // plantilla del nombre de tabla
    Step = TimeSpan.FromDays(1)
};
```

Todo el resto del código, como Insert / Query, permanece sin cambios y se enruta automáticamente a la tabla de la fecha correspondiente.

#### Ejemplos originales (conservados)

<details>
<summary><b>Ejemplos originales de CRUD y consultas complejas</b></summary>

##### Crear, leer, actualizar, eliminar

```csharp
var user = new UserInfo();
user.UserName = "Zhang San";
user.Password = "123456";
user.Age = 18;
user.Insert();
Console.WriteLine("Se insertó un nuevo registro, id de usuario: " + user.Id);

var u = UserInfo.FindById(1);
u.UserName = "Zhang San";
u.Password = "123456";
u.Age = 19;
u.Update();

u = UserInfo.FindById(1);
Console.WriteLine($"ID de usuario={u.Id}, edad actualizada a: {u.Age}");
```

##### Consulta compleja

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Zhang San" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### Benchmarks

| Capacidad | Métrica (entorno típico) | Notas |
| ---- | ---------------- | ---- |
| Inserción en una sola máquina | hasta ~890k TPS | pruebas combinadas de lote / caché + SQLite / disco RAM |
| Consulta en una sola máquina | hasta ~1,8 mil millones de QPS | escenarios de tablas pequeñas + caché de entidades / caché de objeto único |
| Volumen de datos por tabla | decenas de miles de millones en producción | estrategias de paginación + sharding |

> El rendimiento real depende del tipo de base de datos / hardware / estrategia de sharding / tasa de aciertos de caché.

### Preguntas frecuentes (FAQ)

- ¿Por qué el primer Count es rápido? `Meta.Count` usa índices del sistema; SQLite puede tomar primero el máximo de identity y luego refinar de forma asíncrona.
- ¿Cuánto tarda la caché en ser consistente tras una actualización? Las escrituras del proceso actual se reflejan de inmediato; entre procesos, espera a que expire la caché o usa una estrategia de invalidación activa.
- ¿Se puede desactivar la migración automática? Establece `Migration=Off` (global o por tabla), o usa ReadOnly/On/Full según sea necesario.
- ¿Consultas complejas de varias tablas? Se recomiendan varias consultas de una sola tabla + asociación en memoria (más rápido con aciertos de caché y con una estructura más clara).

## Documentación

- [Navegación de la documentación de XCode](Doc/XCode文档导航.md): índice completo de documentos agrupado por módulo
- [Manual de usuario de XCode](Doc/XCode使用手册.md): recorrido de uso de extremo a extremo
- [Diseño de arquitectura](Doc/架构设计.md): capas, componentes y decisiones de diseño clave
- [Localización multilingüe](Doc/多语言本地化.md): modelo de mensajes, tablas de idioma y sobrescrituras en tiempo de ejecución
- Documentación en línea: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): historial de versiones

## Contribuir

### Compilar y probar

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- Añade casos en `XUnitTest.XCode`; las sugerencias relacionadas con el rendimiento deben incluir benchmarks o explicaciones.
- Sigue las convenciones del repositorio (strong naming, multi-TFM, comentarios XML, compilación condicional).
- Los cambios de API pública requieren una estrategia de migración (Obsolete → eliminación).

### Publicación

Envía una etiqueta con prefijo `v` (por ejemplo `v2026.1018`) para activar `.github/workflows/publish.yml`. El flujo de trabajo empaqueta XCode, XCodeTool y los paquetes de proveedores (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`) y los publica en NuGet.org y GitHub Packages.

### Comentarios y sugerencias

- Se agradecen Issues / PRs: optimización de rendimiento / nuevos proveedores de base de datos / mejoras de documentación.
- Antes de enviar, asegúrate de que `dotnet build` y las pruebas unitarias relevantes pasan; sigue las convenciones del repositorio para el estilo de código y los mensajes de commit.
- Informa de errores y sugerencias mediante [Issue](https://github.com/NewLifeX/NewLife.XCode/issues); las Stars y los PRs son bienvenidos.

## Mapa del ecosistema

El ecosistema NewLife se organiza en capas según sus dependencias, y cada proyecto tiene su propio versionado y ciclo de publicación. El siguiente mapa es idéntico literalmente en todos los repositorios de NewLife; cada proyecto enlaza a su repositorio de código y a su paquete de NuGet correspondiente.

| Proyecto | Qué hace | Descargas |
| --- | --- | --- |
| **Fundación** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Biblioteca núcleo que sustenta el ecosistema NewLife: reúne en un solo lugar registro de logs, configuración, caché, red, serialización, programación de tareas y seguimiento APM, con alto rendimiento y bajas asignaciones de memoria. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware de datos .NET de alto rendimiento: sostiene tablas individuales de escala de diez mil millones de filas mediante caché multinivel, particionado automático de tablas y bases de datos, y consultas fuertemente tipadas; compatible con decenas de bases de datos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Biblioteca de comunicación de red .NET de alto rendimiento: compatible con TCP/UDP y el protocolo SRMP, con mediciones en una sola máquina de 1,77 millones de pps y 4 millones de conexiones persistentes. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Framework unificado de comunicación remota para .NET: transporta RPC, notificaciones en streaming, comandos a dispositivos y actualizaciones automáticas mediante SRMP, HTTP y WebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Framework de servicios multiplataforma para aplicaciones .NET de ejecución prolongada: instala el programa como servicio del sistema y ofrece de forma unificada arranque, parada, supervisión, reinicio y recuperación automática. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Conjunto de plantillas `dotnet new` para proyectos NewLife: cubre paneles de administración, WebApi, capas de datos, tareas en segundo plano, servicios del sistema y servicios de red. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Almacenamiento de datos y mensajería** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Cliente Redis .NET de alto rendimiento: latencia de microsegundos, grupo de conexiones y cola de mensajes integrados, y adaptación a Redis de Alibaba Cloud, Tencent Cloud y Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Cliente RocketMQ .NET totalmente administrado: accede mediante los protocolos Remoting y gRPC, sin dependencias de terceros, y se adapta a Apache RocketMQ y a numerosas colas de mensajes en la nube. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Implementación del protocolo MQTT sin dependencias de terceros: el mismo paquete incluye cliente y Broker, cubre de la versión 3.1 a la 5.0 e incorpora clúster, puente y motor de reglas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Base de datos híbrida escrita en C# puro: funciona en modo embebido o en red y combina en un solo motor almacenamiento relacional, series temporales, colas de mensajes y clave-valor; copiar la carpeta basta para respaldar y migrar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Controlador ADO.NET de MySQL en C# puro y sin dependencias de terceros: mejora el rendimiento con escritura por lotes canalizada y asincronía de extremo a extremo, y es compatible con XCode y EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Controlador ADO.NET de TDengine en C# puro: elige automáticamente REST, WebSocket o RPC nativo según la dirección; los dos primeros no requieren bibliotecas dinámicas locales. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Controlador ADO.NET en C# puro y sin dependencias de terceros: un solo paquete es compatible con PrestoDB y Trino, se integra preferentemente con XCode y admite EF Core/EF6 en modo de solo lectura. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web y distribuido** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Infraestructura para el desarrollo rápido de paneles de administración .NET: definir una entidad basta para obtener un panel con permisos de usuario y API estándar; incluye SSO, servidor OAuth y soporte para múltiples inquilinos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Interfaz frontend Vue 3 + Element Plus para Cube: basta con definir controladores y metadatos de campos en el backend para obtener páginas CRUD utilizables; admite sobrescritura parcial y ensamblaje de microfrontends. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Interfaz frontend React 19 + Ant Design 6 para Cube: genera listas y formularios a partir de los metadatos de campos del backend; basta con referenciar el paquete junto a NewLife.Cube para obtener un panel de administración completo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Reúne en una sola plataforma el registro y descubrimiento de servicios, la configuración, la supervisión, el despliegue y la puerta de enlace de aplicaciones distribuidas; basta con añadir dos líneas de código a la aplicación e instalar un agente en cada nodo para integrarse. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Plataforma .NET pura de programación distribuida de tareas y cálculo de datos en tiempo real: divide las tareas grandes en fragmentos paralelos y reintenta automáticamente los fallos; el negocio solo necesita escribir un Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **IA, interfaz y visión** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Biblioteca base de IA de código abierto para .NET: conecta 47 proveedores de servicios de modelos mediante la interfaz unificada IChatClient y ofrece llamadas a funciones, MCP, capacidades multimodales y multiagente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Sistema web de conversación estándar y puerta de enlace de IA de código abierto basado en NewLife.AI: ofrece conversación con varios modelos, gestión de habilidades y de uso, y puede desplegarse por separado o incrustarse en ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Biblioteca de imágenes .NET totalmente administrada: decodifica y codifica varios formatos, procesa píxeles y realiza renderizado 2D sin componentes gráficos del sistema, y es compatible con NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Framework de interfaz multiplataforma para HMI de control industrial, paneles de supervisión y ofimática con tecnología nacional: ofrece árbol de interfaz, diseño, estilos y enrutamiento de entrada totalmente administrados, con puente nativo preferente y dibujo propio como respaldo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Biblioteca de comprensión visual para .NET: transforma píxeles en resultados de texto, códigos de barras, objetos y rostros que se pueden consultar y utilizar para tomar decisiones, con motor de reconocimiento intercambiable. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Biblioteca de aprendizaje automático para .NET sobre datos tabulares y de flujo continuo: convierte tablas de negocio en modelos desplegables en cuatro pasos —cargar datos, entrenar, guardar y predecir— y reutiliza entrenamientos externos mediante ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Industrial e IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Biblioteca estándar de Internet de las Cosas: define interfaces de controlador, modelos de dispositivos y contratos de transporte unificados que desacoplan la plataforma IoT de los controladores de hardware, e incluye controladores comunes como puerto serie, TCP y HTTP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Biblioteca del protocolo industrial Modbus: incluye maestro y esclavo, cubre 19 códigos de función y transportes TCP/UDP/RTU/ASCII, y admite adquisición por lotes combinando direcciones contiguas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Biblioteca del protocolo Siemens S7: accede de forma totalmente administrada a las series S7-200 a S7-1500, lee y escribe bloques de datos (DB) y áreas de entradas y salidas, incluye un simulador de PLC y puede usarse como controlador estándar de IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Biblioteca del protocolo de PLC Omron: cubre modelos de Ethernet y de puerto serie mediante FINS/TCP, FINS/UDP y HostLink, con lectura y escritura de áreas de memoria y supervisión de dispositivos sin dependencias de terceros. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Biblioteca de comunicación para PLC Mitsubishi: cubre las series FX, Q, iQ-R y otras mediante FxLinks por puerto serie y tramas Ethernet MC y SLMP; es totalmente administrada y no depende de bibliotecas comerciales con licencia. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Controlador de comunicación para PLC Schneider: analiza direcciones nativas como %MW, %M, %I y %QW mediante Modbus TCP y oculta los detalles del protocolo con lectura y escritura por etiquetas y conversión automática de tipos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Controlador de los protocolos OPC UA y OPC DA: unifica ambos tipos de servidor OPC tras una interfaz de lectura y escritura de puntos IoT que devuelve códigos de calidad y marcas de tiempo, pensada para control de procesos y adquisición en la industria manufacturera. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Pila del protocolo de automatización de edificios BACnet/IP: implementación totalmente administrada con descubrimiento de dispositivos, lectura y escritura de propiedades, suscripción a cambios COV y tratamiento de alarmas; dispone de cliente y servidor y puede actuar como controlador de plataformas IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Pila completa de servidores de red y de aplicación LoRaWAN: implementada en C# puro, conecta puertas de enlace Semtech y realiza el registro OTAA/ABP, la programación de enlaces descendentes Class A/C y la persistencia de datos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Plataforma IoT ligera y puerta de enlace de borde: recoge datos de dispositivos con los controladores de NewLife.IoT, los comunica por HTTP/MQTT y transmite órdenes de control; puede usarse como base para plataformas personalizadas. | — |
| **Telemática vehicular** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Cadena completa de localización y supervisión vehicular JT/T 808: cubre las tres versiones del protocolo (2011, 2013 y 2019) y más de 70 cuerpos de mensaje, e incluye puerta de enlace TCP, gestión web y servicios de consumo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protocolo de interconexión entre plataformas regulatorias JT/T 809: proporciona cliente y servidor para plataformas de supervisión de transporte de nivel superior e inferior, admite cifrado del enlace y cubre las tres versiones 2011/2013/2019 de mensajes de negocio. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protocolo de vídeo a bordo JT/T 1078: analiza RTP y lo remultiplexa a FLV/fMP4; ofrece acceso TCP/UDP, transmisión en directo por HTTP/WebSocket y reproducción de grabaciones. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Componentes de dominio** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Biblioteca de documentos de oficina de código abierto para .NET: lee y escribe Excel, Word, PPT, PDF y otros formatos sin dependencias externas, y ofrece instantáneas estructurales y parches por anclas para la edición asistida por IA. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Biblioteca multiplataforma de procesamiento de audio para .NET: prioriza la implementación totalmente administrada de códecs, DSP, preprocesamiento de voz y lectura y escritura de contenedores, con una cadena de señal que se puede combinar libremente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Biblioteca de vídeo .NET para supervisión IoT y streaming en tiempo real: organiza códecs, contenedores y envío de flujos mediante una API a nivel de fotograma, y cubre escenarios como ONVIF y GB/T 28181. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Unifica los servicios geográficos de Baidu, AMap, Tencent, Tianditu y otros mediante una sola interfaz IMap, con conversión de coordenadas y protección por circuit breaker para varias claves; cambiar de proveedor no requiere modificar el código de negocio. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Biblioteca de geolocalización IPv4 para servidores: sin conexión realiza búsquedas binarias sobre memoria mapeada para evitar cargar toda la tabla, en línea es opcional y usa caché, y los archivos de datos se actualizan automáticamente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Biblioteca sin conexión de festivos chinos para control de asistencia, turnos y facturación: incluye los calendarios de vacaciones y días de ajuste laboral de cada año, puede calcular años futuros y añade el calendario lunar y los veinticuatro términos solares. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Herramientas y productos** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Caja de herramientas sin conexión y multiplataforma para desarrolladores y operaciones: reúne generación de código, depuración de redes y dispositivos industriales, cifrado y descifrado, expresiones regulares y procesamiento de texto, entre otras capacidades habituales. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Biblioteca para controlar el orden de ejecución de pruebas xUnit: permite ejecutarlas en el orden del código fuente o establecer prioridades con el atributo TestOrder, para que las pruebas con dependencias se ejecuten según lo esperado. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Host de servidor proxy: un solo proceso aloja a la vez reenvío de puertos NAT, proxy HTTP directo e inverso; puede instalarse como servicio del sistema y admite recarga en caliente de la configuración y NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Plataforma Git autoalojada lista para usar: admite repositorios públicos y privados, permisos de equipo y personales en dos niveles, y ofrece navegación de código, revisión con Blame y auditoría de operaciones. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Instalador del entorno de ejecución .NET que puede iniciarse desde hosts antiguos: elige automáticamente la versión LTS/STS según el sistema y la instala de forma silenciosa, incluso en Windows y Linux antiguos. | — |

> Las insignias corresponden al paquete NuGet principal de cada proyecto; OPC muestra juntos los dos paquetes UA y DA, y los demás paquetes de temas, extensiones y satélites figuran en su página de NuGet. Los demás componentes no incluidos en la tabla (extensiones de Office, controladores de protocolo, temas de interfaz, etc.) están en la [organización NewLifeX](https://github.com/NewLifeX) y en [newlifex.com](https://newlifex.com).

## Equipo

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

El equipo NewLife se fundó en 2002 y lleva más de veinte años dedicado al ecosistema tecnológico .NET, Internet de las Cosas e IA. Lidera cerca de cien proyectos de código abierto, de los cuales 48 son proyectos principales recogidos en el mapa del ecosistema, y se guía por el lema «en el aprendizaje no hay antigüedad: quien domina es maestro».

Los proyectos de código abierto abarcan sectores como energía eléctrica, logística y paquetería, salud, electrónica automotriz, control industrial, educación, comercio electrónico transfronterizo, gestión empresarial, Internet, big data y tecnología de la información de innovación nacional, y ofrecen a estos sectores soluciones integradas de software y hardware.

Los componentes de código abierto acumulan <!--nuget-total:start-->6.97M<!--nuget-total:end--> descargas en NuGet (cómputo de todo el ecosistema, a fecha de 2026-12).

Sitio web: https://newlifex.com · Organización de código abierto: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>Cuenta oficial de WeChat: 智能大石头 (escanea para seguir)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licencia

MIT, totalmente abierto. Se permite el uso comercial / modificación / redistribución (puedes reemplazar «NewLife» por la marca de tu empresa para despliegues privados). El certificado de nombre seguro `newlife.snk` está integrado.

> Si este proyecto te resulta útil, dale una Star, compártelo con tu equipo o envía sugerencias de mejora mediante Issue/PR.
