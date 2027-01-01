# NewLife.XCode - 데이터 미들웨어 / 슈퍼 ORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ 이 번역은 구조를 포함하여 오래되었을 수 있으며, 기준 문서는 [영어 README](README.md)입니다.

**NewLife.XCode**는 "CRUD + 극한 성능 + 대규모 데이터"에 집중한 고성능 .NET 데이터 미들웨어입니다. 다중 레벨 캐싱, 자동 모델링/마이그레이션, 샤딩, 강타입 쿼리 및 데이터베이스 간 마이그레이션을 포함합니다. MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner 등을 지원합니다. 운영 환경에서는 테이블당 수백억 행에 이르며, 쿼리 처리량은 (캐시 전략에 따라) 수십억 QPS에 달할 수 있습니다.

문서: https://newlifex.com/xcode   커뮤니티 QQ 그룹: 1600800 / 1600838

**목차**: [빠른 시작](#빠른-시작) · [XCode를 선택하는 이유](#xcode를-선택하는-이유) · [주요 기능](#주요-기능) · [생태계 지도](#생태계-지도) · [문서](#문서) · [기여](#기여) · [팀](#팀) · [라이선스](#라이선스)

## 지원 데이터베이스

XCode는 데이터베이스마다 별도의 ADO.NET 드라이버 패키지로 접속합니다. 사용하는 데이터베이스에 맞는 패키지를 설치하세요. 드라이버가 없으면 오류 메시지에 추가해야 할 패키지 이름도 표시됩니다. 현재 **33개의 통신 프로토콜 공급자**(관계형, 임베디드, 시계열, 컬럼형, 문서형, 페더레이션 쿼리, 클라우드 데이터 웨어하우스)를 내장하고 있으며, 총 **55개의 데이터베이스**를 지원합니다. 33개의 전용 공급자와 MySQL, PostgreSQL 또는 Prometheus 공급자를 재사용하는 **22개의 프로토콜 호환 데이터베이스**입니다.

| 데이터베이스 | 공급자 | NuGet 드라이버 패키지 | 유형 |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | 관계형 |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | 관계형 |
| PostgreSQL | `PostgreSQL` | `Npgsql` | 관계형 |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | 관계형 |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | 임베디드 |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | 관계형 |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | 관계형 |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | 관계형 |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | 관계형 |
| Kingbase | `KingBase` | `Kdbndp` | 관계형 |
| HighGo | `HighGo` | `Nhgdb` | 관계형 |
| VastBase | `VastBase` | `Npgsql` | 관계형 |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | 관계형 |
| Hana | `Hana` | `Sap.Data.Hana` | 인메모리 |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | 멀티 모델 |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | 컬럼형 |
| Vertica | `Vertica` | `Vertica.Data` | 컬럼형 |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | 컬럼형 |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | 임베디드 OLAP |
| Snowflake | `Snowflake` | `Snowflake.Data` | 클라우드 데이터 웨어하우스 |
| Teradata | `Teradata` | `Teradata.Client.Provider` | 클라우드 데이터 웨어하우스 |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | 클라우드 |
| TDengine | `TDengine` | NewLife.TDengine | 시계열 |
| InfluxDB | `InfluxDB` | 내장 | 시계열 |
| OpenTSDB | `OpenTSDB` | 내장 | 시계열 |
| IoTDB | `IoTDB` | 내장 | 시계열 |
| Prometheus | `Prometheus` | 내장 | 시계열 |
| MongoDB | `MongoDB` | `MongoDB.Driver` | 문서형 |
| Presto | `Presto` | `NewLife.Presto` | 페더레이션 |
| Trino | `Trino` | `NewLife.Presto` | 페더레이션 |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | 임베디드 / 네트워크 |
| SonnetDB | `SonnetDB` | `SonnetDB` | 임베디드 / 원격 |
| Network | `Network` | 내장 | 가상 |

프로토콜 호환 데이터베이스는 새 공급자가 필요하지 않습니다. 연결 문자열의 공급자 이름이 내장 별칭을 선택합니다:

| 데이터베이스 | 재사용 공급자 | 연결 공급자 별칭 |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase(MySQL 모드) | `MySql` | `oceanbase` |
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

동일한 카탈로그는 런타임에 `DatabaseProducts.All`로 확인할 수 있으며, `DatabaseProducts.ProtocolCount`와 `DatabaseProducts.Count`가 두 합계를 반환합니다. Access와 SqlCe 공급자는 유지되지만 비활성화되어 있습니다.

## 빠른 시작

### 설치

NuGet 참조(모든 프로젝트):

```
dotnet add package NewLife.XCode
```

또는 템플릿 스캐폴드 사용:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> 강력한 이름(strong-name) 인증서가 내장되어 있습니다(newlife.snk). 기업 전용 프레임워크로 재컴파일할 수 있습니다.

### 모델 정의(db.xml)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Tables Version="1.0" Output="MyEntity" NameSpace="Model" BaseClass="Entity" ConnName="DB">
  <Table Name="UserInfo" Description="사용자 정보">
    <Columns>
      <Column Name="Id" DataType="Int32" Identity="True" PrimaryKey="True" Description="회원 ID" />
      <Column Name="UserName" DataType="String" Nullable="False" Description="회원 이름" />
      <Column Name="Password" DataType="String" Nullable="False" Description="회원 비밀번호" />
      <Column Name="Age" DataType="Int32" Description="회원 나이" />
    </Columns>
  </Table>
</Tables>
```

### 엔티티 클래스 생성

- xcodetool.exe를 해당 디렉터리에 내려받아 더블 클릭하거나, 다음을 실행합니다: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- 생성 파일: 用户信息.cs(데이터 클래스, 덮어쓰기됨) + 用户信息.Biz.cs(비즈니스 클래스, 덮어쓰지 않음).

### CRUD

```csharp
using XCode;

var user = new UserInfo { UserName = "홍길동", Password = "123456", Age = 18 };
user.Insert();
Console.WriteLine("새 레코드가 삽입되었습니다. 사용자 ID: " + user.Id);

var u2 = UserInfo.FindById(user.Id);
u2.Age = 19;
u2.Update();

var list = UserInfo.FindAll(UserInfo._.Age > 10 & UserInfo._.UserName == "홍길동");
UserInfo.FindById(user.Id)?.Delete();
```

> 캐시를 사용할 때: 엔티티가 1000개 미만이면 전체 테이블 캐시, 그보다 많으면 일반 쿼리 / 단일 객체 캐시를 사용합니다.

## XCode를 선택하는 이유

- **자체 개발 및 독창성**: 서드파티 컴포넌트 없이 중국에서 완전히 자체 개발했으며, 직접 통제하고 장기 유지보수가 보장됩니다.
- **단순성**: 비즈니스 시나리오의 90%는 수작업 SQL 없이 단일 테이블 엔티티 작업만으로 충분합니다.
- **Dapper 호환**: 임의의 SQL 쿼리를 실행해 어떤 엔티티 모델에도 매핑할 수 있습니다. Dapper 사용 방식과 완전히 호환되면서 캐싱, 읽기/쓰기 분리 및 추적이 추가됩니다.
- **극한 성능**: 핵심 경로의 다중 레벨 캐시 + 배치 최적화 + 인메모리 조인으로, 쿼리 속도가 원시 SQL보다 훨씬 빠를 수 있습니다.
- **대규모 데이터**: 네이티브 페이징 및 샤딩 전략을 제공하며, 운영 프로젝트에서 테이블당 수백억 행에 도달합니다. 페이징 알고리즘은 여러 데이터베이스에 맞게 적응합니다.
- **안정성과 성숙도**: 20여 년의 발전과 폭넓은 운영 검증을 거쳤으며, 오래된 .NET Framework 버전(net45부터)과의 호환성을 유지합니다.
- **자동 마이그레이션**: 모델/엔티티가 곧 스키마이며, 배포 시 새 필드가 자동으로 동기화되어 별도의 SQL 스크립트가 필요 없습니다.
- **분산 진화**: 테이블 수준 / 시간 / 기본 키 샤딩 전략을 기본 제공하여 원활하게 분할하고 확장할 수 있습니다.
- **플러그형**: DAL 추상화 + 분리된 프로바이더 구조이며, 사용자 정의 데이터베이스 어댑터를 지원합니다.

## 주요 기능

<details>
<summary><b>모델링 및 코드 생성</b> (5)</summary>

| 기능 | 주요 특징 |
| --- | --- |
| XML 모델(Tables/Columns/Indexes) | 모델이 유일한 진실의 원천이며, 속성은 인덱스, 고유 제약, 기본값, 설명 및 확장 속성을 포괄합니다. |
| 코드 생성기 | `xcodetool`(전역 도구 / exe) 또는 VS T4 템플릿이 XML 모델을 엔티티 클래스로 변환합니다. |
| 데이터 클래스(`.cs`) | 생성할 때마다 덮어써지며, 필드와 기본 쿼리를 담습니다. |
| 비즈니스 클래스(`.Biz.cs`) | 최초 생성 후에는 덮어쓰지 않으며, 사용자 정의 로직을 여기에 둡니다. |
| 자동 생성 메서드 | 인덱스와 컬럼에서 `FindByXxx` / `Search` 헬퍼 메서드와 템플릿이 자동으로 생성됩니다. |

</details>

<details>
<summary><b>엔티티 런타임 및 DAL</b> (7)</summary>

| 구성 요소 | 역할 |
| --- | --- |
| `IEntity` / `Entity` | 필드, 유효성 검사, 수명 주기를 캡슐화한 풍부한 도메인 모델입니다. |
| `IEntityOperate` | 정적 작업 진입점(Find / FindAll / Query 등)입니다. |
| `EntityFactory` | 엔티티 메타데이터 캐시 팩토리입니다. |
| `EntitySession` (`Meta.Session`) | 특정 연결/테이블에서 엔티티의 컨텍스트로, 세션 수준 캐시/통계를 제공합니다. |
| `Meta` | 엔티티 정적 컨텍스트(테이블 스키마, 필드, 캐시, 샤딩 정책 등)입니다. |
| `DAL` / `IDatabase` / `IDbSession` | 통합 데이터베이스 액세스 및 메타데이터 작업입니다. |
| `CheckTables()` | 시작 시/최초 액세스 시 스키마를 검사하고 동기화하며, 필요에 따라 비동기 또는 동기로 실행합니다. |

</details>

<details>
<summary><b>쿼리 DSL</b> (8)</summary>

| 기능 | 주요 특징 |
| --- | --- |
| `IQueryable<T>` LINQ(v12.0) | `Entity<T>.Query`가 `IQueryable<T>`를 반환하여 `Where/OrderBy/Skip/Take/Count/First/ToList` 등 표준 LINQ 작업을 지원합니다. |
| `DAL.Select<T>()` 플루언트 쿼리(v12.1) | `DAL.Select<T>()`가 현재 연결에 바인딩된 `IQueryable<T>`를 반환하며, `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList` 전체 체인 호출을 지원합니다. |
| 탐색 속성(v12.1) | `HasOne`/`HasMany` Fluent API로 탐색 관계를 구성하고, `Include`로 경로를 구성해 일괄 로드하며, `SelectBuilder`는 탐색 관계를 통한 JOIN을 지원합니다. |
| `WhereIf` 인라인 조건 | `Query.WhereIf(condition, predicate)`와 `FindAllWhereIf`로 동적 필터링을 구현합니다. |
| `WhereExpression` | 체이닝 가능한 `&` / `\|` / `Contains` / `Between` / `Like` 표현식 조합입니다. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | 쿼리 진입점이며, `PageFindAll`에는 페이징이 내장되어 있습니다. |
| `Pager` / `PageParameter` | 페이징, 정렬, `TotalCount` 통계 및 데이터 범위 확장을 담당합니다. |
| 윈도우 함수(v12.0) | `SelectBuilder.Window` + `WindowFunction`이 ROW_NUMBER/RANK/DENSE_RANK 및 집계 윈도우 함수를 지원합니다. |

</details>

<details>
<summary><b>다중 레벨 캐시 시스템</b> (6)</summary>

읽기가 많고 쓰기가 적은 워크로드를 위해 설계되었습니다:

| 캐시 | 주요 특징 |
| --- | --- |
| `Meta.Count` | 빠른 행 수 캐시입니다(1000 이상이면 시스템 인덱스를 사용하고, SQLite는 Max(identity)와 비동기 정밀 보정을 사용). |
| `EntityCache` (`Meta.Cache.Entities`) | 전체 테이블 캐시입니다(1000행 미만의 작은 테이블에 권장하며, 10000행 초과 시 금지). |
| `SingleCache` (`Meta.SingleCache[key]`) | 기본 키/대체 키 기준의 사전 수준 단일 객체 캐시로, 사용자처럼 빈번한 포인트 조회에 적합합니다. |
| 만료 정책 | 기본 60초입니다. 만료된 읽기는 오래된 데이터를 즉시 반환하고 비동기로 새로 고칩니다. 쓰기는 캐시를 즉시 무효화/갱신합니다. |
| 트랜잭션 인식 | 트랜잭션 내부에서는 수정이 누적되며, 커밋/롤백 후 캐시가 일괄적으로 지워지거나 되돌려집니다. |
| 2차 캐시(v12.0) | `CacheInvalidator.Provider`로 Redis를 주입하고, 버전 메커니즘을 통해 프로세스 간 엔티티 캐시 무효화를 조정합니다. |

</details>

<details>
<summary><b>리버스 엔지니어링 및 마이그레이션</b> (3)</summary>

| 기능 | 주요 특징 |
| --- | --- |
| 스키마 리버스 엔지니어링 | 엔티티에서 테이블 스키마와 인덱스를 역으로 생성/수정하며, 자동으로 일관성을 유지합니다. |
| 엔티티별 마이그레이션 정책 | 테이블 수준 `Migration` 구성(모델 `Table` 속성 / `[BindTable]` / `TableItem` 시작 시 재정의)으로 엔티티별 리버스 엔지니어링 전략(Off / ReadOnly / On / Full)을 제어합니다. |
| 모델 추출 및 데이터베이스 간 마이그레이션 | 모든 데이터베이스에서 모델 추출 + 데이터베이스 간 데이터 마이그레이션(DataMigration 동반 도구 사용)을 지원합니다. |

</details>

<details>
<summary><b>샤딩(ShardPolicy)</b> (3)</summary>

| 기능 | 주요 특징 |
| --- | --- |
| `ShardPolicy` 추상화 | `TimeShardPolicy` 예: 날짜별 테이블 이름 Table_yyyyMMdd. |
| 투명한 라우팅 | 비즈니스 코드는 여전히 Find / Insert / Update를 호출하며 실제 테이블 이름은 신경 쓰지 않습니다. |
| 사용자 정의 전략 | 기본 키 해시 / 시간 / 범위 전략을 사용자 정의할 수 있습니다. |

</details>

<details>
<summary><b>트랜잭션 및 캐시 일관성</b> (3)</summary>

| 시나리오 | 주요 특징 |
| --- | --- |
| 비트랜잭션 쓰기 | 쓰기 시 관련 캐시가 즉시 만료되고 비동기로 재구축되며, 읽기/쓰기 일관성을 위해 인메모리 객체를 직접 갱신하려고 시도합니다. |
| 커밋 | 트랜잭션 내부에서는 전체 테이블 캐시를 지우지 않고 적중된 객체만 로컬에서 변경하며, 커밋 후 일괄적으로 지우거나 새로 고칩니다. |
| 롤백 | 롤백 시 트랜잭션 내부의 변경 사항이 되돌려집니다. |

</details>

<details>
<summary><b>성능 최적화</b> (6)</summary>

| 기법 | 주요 특징 |
| --- | --- |
| 다중 레벨 캐싱 | 핫 쿼리가 데이터베이스에 도달하지 않도록 유지합니다. |
| 배치 쓰기 | 다중 필드 및 다중 레코드 작업을 병합합니다(내부 최적화). |
| 페이징 알고리즘 | 데이터베이스/버전별로 최적의 전략을 선택합니다. |
| 지연/비동기 | 행 수, 모델 검사 및 캐시 새로 고침을 모두 비동기로 실행할 수 있습니다. |
| 리플렉션 캐시 / 델리게이트 가속 | 엔티티 속성 접근자를 미리 준비합니다. |
| 인메모리 연관 | 메인 테이블을 먼저 캐시한 뒤 메모리에서 "의사 조인"을 수행합니다. |

</details>

<details>
<summary><b>데이터 범위 및 멀티테넌시</b> (5)</summary>

| 기능 | 주요 특징 |
| --- | --- |
| 데이터 범위 | "전체 / 부서 및 하위 부서 / 부서 / 본인만 / 사용자 정의"의 다섯 범위를 지원하는 행 수준 데이터 액세스 제어입니다. |
| 범위 연결 | `DataScopeContext` + `DataScopeInterceptor`가 쿼리 필터 적용, 삽입 시 기본 소유자 설정, 수정/삭제 시 검증을 자동으로 수행합니다. |
| 엔티티 옵트인 | 엔티티가 `IUserScope` / `IDepartmentScope` / `IDataScope`를 구현하며, 부서 관리자는 자동으로 표시 범위에 포함되고 자신의 데이터는 항상 액세스할 수 있습니다. |
| 멀티테넌시 | 엔티티가 `ITenantScope`를 구현하면 `TenantInterceptor`가 쿼리에 테넌트 필터를 자동 추가하고 쓰기 시 테넌트 식별자를 검증/채우며, EntityBuilder는 `TenantId` 컬럼이 있는 비즈니스 클래스에 `ITenantScope`를 자동으로 구현합니다. |
| 세부 정보 | 자세한 내용은 `Doc/数据权限.md` 및 `Doc/权限管理.md`를 참조하세요. |

</details>

<details>
<summary><b>다중 데이터베이스 구성</b> (4)</summary>

| 기능 | 주요 특징 |
| --- | --- |
| 기본 SQLite | 개발 환경에서는 SQLite가 기본입니다(무설정). |
| 연결 설정 | 배포 시 구성 파일 또는 환경 변수에서 `XCode_{ConnName}`을 설정합니다. |
| 프로바이더 식별자 | 연결 문자열에 프로바이더 식별자가 포함되어야 합니다(예: `provider=MySql;server=...;user=...;******;database=...;`). |
| 다중 연결 | 동일 프로세스에서 여러 데이터베이스 연결 이름(ConnName)을 함께 사용할 수 있습니다. |

</details>

### 사용 예제

#### 동적 조건과 페이징

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### 지정 필드 업데이트(캐시 우회, 일반적인 사용에는 권장하지 않음)

```csharp
UserInfo.Update(UserInfo._.UserName == "김철수" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### 사용자 정의 정렬과 컬럼 프로젝션

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### 인덱스와 생성 메서드

모델에 인덱스 추가:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

다시 생성하면 `FindByUserName`, 조합 조건 헬퍼 메서드 / Search 템플릿이 자동으로 나타납니다.

엔티티 캐시 전략: `Meta.Session.Count < 1000`이면 인메모리 컬렉션 조회를 사용하고, 그렇지 않으면 데이터베이스 또는 단일 객체 캐시로 이동합니다.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### 샤딩 예제

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // 사용자 정의 가능한 데이터베이스 이름 정책
    TablePolicy = "{0}_{1:yyyyMMdd}", // 테이블 이름 템플릿
    Step = TimeSpan.FromDays(1)
};
```

Insert / Query 등 나머지 코드는 그대로 유지되며 해당 날짜 테이블로 자동 라우팅됩니다.

#### 원본 예제(유지)

<details>
<summary><b>원본 CRUD 및 복잡한 쿼리 예제</b></summary>

##### 생성, 읽기, 수정, 삭제

```csharp
var user = new UserInfo();
user.UserName = "홍길동";
user.Password = "123456";
user.Age = 18;
user.Insert();
Console.WriteLine("새 레코드가 삽입되었습니다. 사용자 ID: " + user.Id);

var u = UserInfo.FindById(1);
u.UserName = "홍길동";
u.Password = "123456";
u.Age = 19;
u.Update();

u = UserInfo.FindById(1);
Console.WriteLine($"사용자 ID={u.Id} 나이가 다음과 같이 업데이트되었습니다: {u.Age}");
```

##### 복잡한 쿼리

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "홍길동" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### 벤치마크

| 기능 | 지표(일반적인 환경) | 비고 |
| ---- | ---------------- | ---- |
| 단일 머신 Insert | 최대 약 890k TPS | 배치 / 캐시 + SQLite / RAM 디스크 조합 테스트 |
| 단일 머신 Query | 최대 약 18억 QPS | 작은 테이블 + 엔티티 캐시 / 단일 객체 캐시 시나리오 |
| 테이블당 데이터량 | 운영 환경에서 수백억 건 | 페이징 + 샤딩 전략 |

> 실제 성능은 데이터베이스 종류 / 하드웨어 / 샤딩 전략 / 캐시 적중률에 따라 달라집니다.

### FAQ

- 첫 번째 Count는 왜 빠른가요? `Meta.Count`는 시스템 인덱스를 사용하며, SQLite는 먼저 identity 최댓값을 취한 뒤 비동기로 정밀화할 수 있습니다.
- 업데이트 후 캐시는 얼마나 빨리 일관성을 갖나요? 현재 프로세스의 쓰기는 즉시 반영되며, 프로세스 간에는 캐시 만료를 기다리거나 능동적 무효화 전략을 사용하세요.
- 자동 마이그레이션을 비활성화할 수 있나요? `Migration=Off`(전역 또는 테이블별)로 설정하거나, 필요에 따라 ReadOnly/On/Full을 사용하세요.
- 복잡한 다중 테이블 쿼리는요? 여러 단일 테이블 쿼리 + 인메모리 연관을 권장합니다(캐시 적중 시 더 빠르고 구조도 명확합니다).

## 문서

- [XCode 문서 내비게이션](Doc/XCode文档导航.md): 모듈별로 정리된 전체 문서 색인
- [XCode 사용 매뉴얼](Doc/XCode使用手册.md): 엔드투엔드 사용 안내
- [아키텍처 설계](Doc/架构设计.md): 계층, 구성 요소 및 핵심 설계 결정
- [다국어 지역화](Doc/多语言本地化.md): 메시지 모델, 언어 테이블 및 런타임 재정의
- 온라인 문서: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): 버전 이력

## 기여

### 빌드 및 테스트

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- `XUnitTest.XCode` 아래에 케이스를 추가하세요. 성능 관련 제안에는 벤치마크나 설명을 포함해야 합니다.
- 리포지토리 규칙(강력한 이름, 다중 TFM, XML 주석, 조건부 컴파일)을 따르세요.
- 공개 API 변경에는 마이그레이션 전략(Obsolete → 제거)이 필요합니다.

### 릴리스

`v` 접두사 태그(예: `v2026.1018`)를 푸시하면 `.github/workflows/publish.yml`이 트리거됩니다. 워크플로는 XCode, XCodeTool 및 프로바이더 패키지(`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`)를 패키징하여 NuGet.org와 GitHub Packages에 푸시합니다.

### 피드백

- 이슈 / PR을 환영합니다: 성능 최적화 / 새로운 데이터베이스 프로바이더 / 문서 개선.
- 제출 전에 `dotnet build`와 관련 단위 테스트가 통과하는지 확인하고, 코드 스타일과 커밋 메시지는 리포지토리 규칙을 따르세요.
- 버그와 제안은 [Issue](https://github.com/NewLifeX/NewLife.XCode/issues)로 보고해 주세요. Star와 PR을 환영합니다.

## 생태계 지도

NewLife 생태계는 의존 관계에 따라 계층이 나뉘며, 각 프로젝트는 버전과 릴리스를 독립적으로 관리합니다. 아래 지도는 모든 NewLife 저장소에서 글자까지 동일하게 유지되며, 각 프로젝트는 코드 저장소와 해당 NuGet 패키지로 연결됩니다.

| 프로젝트 | 한 줄 소개 | 다운로드 |
| --- | --- | --- |
| **기반 계층** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | NewLife 생태계의 기반 핵심 라이브러리: 로깅, 구성, 캐시, 네트워크, 직렬화, 예약 스케줄링과 APM 추적을 한데 모아 제공하며, 높은 성능과 적은 메모리 할당을 함께 지향합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | 고성능 .NET 데이터 미들웨어: 다단계 캐시, 자동 테이블·데이터베이스 분할과 강력한 형식의 쿼리로 수백억 건 규모의 단일 테이블을 뒷받침하며 수십 종의 데이터베이스와 호환됩니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | 고성능 .NET 네트워크 통신 라이브러리로 TCP/UDP와 SRMP 프로토콜을 지원하며, 단일 장비에서 177만 pps와 400만 개의 장기 연결을 실측했습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | 통합 .NET 원격 통신 프레임워크: SRMP, HTTP와 WebSocket을 기반으로 RPC, 스트리밍 푸시, 장치 명령 전달과 자동 업데이트를 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | 장시간 실행되는 .NET 애플리케이션을 위한 크로스 플랫폼 서비스 프레임워크: 프로그램을 시스템 서비스로 설치하고 시작·중지, 모니터링, 재시작과 자가 복구를 통합적으로 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | NewLife 프로젝트용 dotnet new 템플릿 모음: 관리 백오피스, WebApi, 데이터 계층, 백그라운드 작업, 시스템 데몬과 네트워크 서비스를 아우릅니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **데이터 저장 및 메시징** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | 고성능 .NET Redis 클라이언트: 마이크로초 수준의 지연 시간이 특징이며, 연결 풀과 메시지 큐를 내장하고 알리바바 클라우드, 텐센트 클라우드와 화웨이 클라우드 Redis에 맞춰 동작합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | 순수 관리형 .NET RocketMQ 클라이언트: Remoting과 gRPC 두 프로토콜을 모두 지원하며 서드파티 의존성이 없고, Apache RocketMQ와 여러 클라우드 메시지 큐에 맞춰 동작합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | 서드파티 의존성이 없는 MQTT 프로토콜 구현: 하나의 패키지에서 클라이언트와 브로커를 모두 제공하고 3.1부터 5.0까지 지원하며, 클러스터링, 브리징과 규칙 엔진을 내장했습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | 순수 C# 하이브리드 데이터베이스: 임베디드와 네트워크 두 모드로 실행되며, 하나의 엔진이 관계형, 시계열, 메시지 큐와 키-값 저장소를 아우릅니다. 폴더만 복사하면 백업과 마이그레이션이 끝납니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | 순수 C#으로 구현한 서드파티 의존성 없는 MySQL ADO.NET 드라이버: 파이프라인 방식의 일괄 쓰기와 전 구간 비동기 처리로 처리량을 높이며 XCode와 EF를 지원합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | 순수 C# TDengine ADO.NET 드라이버: 주소에 따라 REST, WebSocket 또는 네이티브 RPC를 자동으로 선택하며, 앞의 두 방식은 로컬 동적 라이브러리가 필요 없습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | 순수 C#으로 구현한 서드파티 의존성 없는 ADO.NET 드라이버: 하나의 패키지로 PrestoDB와 Trino를 모두 지원하고 XCode 호환을 우선하며, 읽기 전용 EF Core/EF6도 지원합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web 및 분산** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | .NET 백오피스를 빠르게 구축하기 위한 인프라: 엔터티를 정의하면 사용자 권한과 표준 API를 갖춘 관리 백오피스가 완성되며, SSO, OAuth 서버와 멀티테넌트 기능을 내장했습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Cube용 Vue 3 + Element Plus 프런트엔드 스킨: 백엔드에서 컨트롤러와 필드 메타데이터를 정의하면 바로 사용할 수 있는 CRUD 페이지가 완성되며, 부분 재정의와 마이크로 프런트엔드 조립을 지원합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Cube용 React 19 + Ant Design 6 프런트엔드 스킨: 백엔드 필드 메타데이터에 따라 목록과 폼을 생성하며, NewLife.Cube와 함께 패키지를 추가하기만 하면 완전한 관리 백오피스를 사용할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | 분산 애플리케이션의 서비스 등록·검색, 구성, 모니터링, 배포와 게이트웨이를 하나의 플랫폼에 모았습니다. 애플리케이션에는 코드 두 줄만 추가하고 노드에는 에이전트 하나만 설치하면 바로 연동됩니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | 순수 .NET 기반 분산 작업 스케줄링 및 실시간 데이터 컴퓨팅 플랫폼: 큰 작업을 병렬 샤드로 나누고 실패 시 자동으로 재시도하며, 비즈니스 로직은 핸들러 하나만 작성하면 됩니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI, UI 및 비전** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | .NET용 오픈소스 AI 기반 라이브러리: 통합 IChatClient 인터페이스로 47개 모델 서비스 제공업체에 연결하며, 함수 호출, MCP, 멀티모달과 멀티 에이전트 기능을 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | NewLife.AI 기반의 오픈소스 표준 웹 대화 시스템과 AI 게이트웨이: 멀티모델 대화, 스킬과 사용량 관리를 제공하며, 독립적으로 배포하거나 ASP.NET Core에 포함할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | 순수 관리형 .NET 이미징 기반 라이브러리: 시스템 그래픽 구성 요소 없이도 여러 형식의 인코딩·디코딩, 픽셀 처리와 2D 렌더링을 수행하며 NativeAOT를 지원합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | 산업 제어 HMI, 모니터링 대시보드와 중국 정보기술 자립화 사무 환경을 위한 크로스 플랫폼 UI 프레임워크: 순수 관리형으로 UI 트리, 레이아웃, 스타일과 입력 라우팅을 제공하며, 네이티브 브리지를 우선하고 자체 렌더링을 대안으로 사용합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | .NET용 시각 이해 라이브러리: 픽셀을 검색과 의사 결정에 활용할 수 있는 텍스트, 바코드, 객체와 얼굴 결과로 변환하며, 인식 엔진을 교체할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | 테이블과 스트리밍 데이터를 위한 .NET 머신러닝 라이브러리: 데이터 가져오기, 학습, 저장, 예측의 네 단계로 업무 테이블을 배포 가능한 모델로 바꾸며, ONNX를 통해 외부에서 학습한 결과를 재사용할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **산업 및 IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | 사물인터넷 표준 라이브러리: 통합 드라이버 인터페이스, 사물 모델과 전송 계약을 정의하여 IoT 플랫폼과 하드웨어 드라이버를 분리하고, 시리얼 포트, TCP, HTTP 등 범용 드라이버를 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | 산업 현장용 Modbus 프로토콜 라이브러리: 마스터와 슬레이브를 모두 지원하고 19개 기능 코드와 TCP/UDP/RTU/ASCII 전송을 아우르며, 연속 주소를 묶어 일괄 수집할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | 지멘스 S7 프로토콜 라이브러리: 순수 관리형으로 S7-200부터 S7-1500까지의 시리즈에 접속하고 DB와 입출력 영역 읽기·쓰기를 지원하며, PLC 시뮬레이터를 내장하고 IoT 표준 드라이버로도 사용할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | 오므론 PLC 프로토콜 라이브러리: FINS/TCP, FINS/UDP와 HostLink로 이더넷 및 시리얼 포트 모델을 지원하며, 서드파티 의존성 없이 메모리 영역 읽기·쓰기와 장치 모니터링을 구현합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | 미쓰비시 PLC 통신 라이브러리: 시리얼 FxLinks와 MC, SLMP 이더넷 프레임으로 FX, Q, iQ-R 등 시리즈를 지원하며, 순수 관리형으로 상용 라이선스 라이브러리 없이 동작합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | 슈나이더 PLC 통신 드라이버: Modbus TCP를 기반으로 %MW, %M, %I, %QW 같은 네이티브 주소를 해석하며, 태그 기반 읽기·쓰기와 자동 형 변환으로 프로토콜 세부 사항을 숨깁니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | OPC UA와 OPC DA 프로토콜 드라이버: 두 종류의 OPC 서버를 IoT 포인트 읽기·쓰기 인터페이스로 통일하고 품질 코드와 타임스탬프가 담긴 결과를 반환하여, 공정 제어와 제조업 데이터 수집에 활용됩니다. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet/IP 빌딩 자동화 프로토콜 스택: 순수 관리형으로 장치 검색, 속성 읽기·쓰기, COV 변경 구독과 알람 처리를 구현하며, 클라이언트와 서버를 모두 갖추고 IoT 플랫폼 드라이버로 사용할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | LoRaWAN 네트워크 및 애플리케이션 서버 풀스택: 순수 C#으로 구현하여 Semtech 게이트웨이에 연결하고 OTAA/ABP 네트워크 가입, Class A/C 다운링크 스케줄링과 데이터 영속화를 처리합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | 경량 IoT 플랫폼과 에지 게이트웨이: 사우스바운드는 NewLife.IoT 드라이버로 장치 데이터를 수집하고, 노스바운드는 HTTP/MQTT로 데이터를 보고하고 제어 명령을 내려보냅니다. 사용자 지정 플랫폼의 스캐폴드로 활용할 수 있습니다. | — |
| **차량 텔레매틱스** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | JT/T 808 차량 위치 추적과 모니터링 전 과정: 2011/2013/2019 세 버전 프로토콜과 70개 이상의 메시지 본문을 지원하며, TCP 게이트웨이, 웹 관리와 데이터 소비 서비스를 함께 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | JT/T 809 교통부 표준 플랫폼 간 연동 프로토콜: 상위·하위 운송 감독 플랫폼을 위한 클라이언트와 서버를 제공하고 링크 암호화를 지원하며, 2011/2013/2019 세 버전의 업무 메시지를 모두 지원합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078 차량용 비디오 프로토콜: RTP를 파싱해 FLV/fMP4로 리먹싱하며, TCP/UDP 접속, HTTP/WebSocket 라이브 스트리밍과 녹화 영상 재생을 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **도메인 컴포넌트** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | .NET용 오픈소스 오피스 문서 라이브러리: 외부 의존성 없이 Excel, Word, PPT, PDF 등 여러 형식을 통합적으로 읽고 쓰며, AI 편집을 위한 구조 스냅샷과 앵커 패치를 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | .NET용 크로스 플랫폼 오디오 처리 라이브러리: 순수 관리형 구현을 우선해 인코딩·디코딩, DSP, 음성 전처리와 컨테이너 읽기·쓰기를 제공하며, 신호 체인을 자유롭게 조합할 수 있습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | IoT 모니터링과 실시간 스트리밍을 위한 .NET 비디오 라이브러리: 프레임 단위 API로 인코딩·디코딩, 컨테이너와 스트림 송출을 구성하며 ONVIF, GB/T 28181 등의 영상 환경을 지원합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | 하나의 IMap 인터페이스로 바이두, 고덕, 텐센트, 톈디투 등 지도 서비스를 통합하며, 좌표 상호 변환과 다중 키 서킷 브레이커를 내장해 서비스 공급자를 바꿔도 업무 코드를 수정할 필요가 없습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | 서버용 IPv4 위치 정보 라이브러리: 오프라인에서는 메모리 매핑과 이진 검색으로 전체 테이블을 메모리에 올리지 않으며, 온라인 조회는 선택적으로 사용할 수 있고 캐시를 제공합니다. 데이터 파일은 자동으로 업데이트됩니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | 근태, 근무 편성과 요금 계산을 위한 오프라인 중국 공휴일 라이브러리: 과거 연도의 공휴일과 대체 근무일을 내장하고 미래 연도도 계산할 수 있으며, 음력과 24절기도 제공합니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **도구 및 제품** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | 개발자와 운영 담당자를 위한 크로스 플랫폼 오프라인 툴박스: 코드 생성, 네트워크 및 산업 장치 디버깅, 암호화·복호화, 정규식과 텍스트 처리 등 자주 쓰는 기능을 통합했습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | xUnit 테스트 실행 순서 제어 라이브러리: 소스 코드 순서대로 실행할 수 있고 TestOrder 특성으로 우선순위를 지정할 수도 있어, 순서 의존성이 있는 테스트 케이스가 예상대로 실행됩니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | 프록시 서버 호스트: 하나의 프로세스에서 NAT 포트 포워딩, HTTP 정방향·역방향 프록시를 함께 호스팅하며, 시스템 서비스로 설치할 수 있고 구성 핫 리로드와 NativeAOT를 지원합니다. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | 바로 사용할 수 있는 자체 호스팅 Git 플랫폼: 공개·비공개 저장소와 팀·개인 두 수준의 권한을 지원하며, 코드 탐색, Blame 검토와 작업 감사를 내장했습니다. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | 구버전 호스트에서 실행할 수 있는 .NET 런타임 설치 프로그램: 운영체제에 맞는 LTS/STS 버전을 자동으로 선택해 사용자 개입 없이 설치하며, 오래된 Windows와 Linux 환경을 지원합니다. | — |

> 배지는 각 프로젝트의 주요 NuGet 패키지를 기준으로 합니다. OPC는 UA와 DA 두 패키지를 나란히 표시하며, 그 밖의 테마 패키지, 확장 패키지와 위성 패키지는 해당 NuGet 페이지에서 확인하세요. 표에 나열되지 않은 다른 구성 요소(Office 확장, 각종 프로토콜 드라이버와 스킨 등)는 [NewLifeX 조직](https://github.com/NewLifeX)과 [newlifex.com](https://newlifex.com)에서 확인하세요.

## 뉴라이프 개발팀

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

뉴라이프 팀(NewLife)은 2002년에 설립되어 20여 년간 .NET, IoT, AI 기술 생태계에 집중하며 100개에 가까운 오픈소스 프로젝트를 주도해 왔습니다(생태계 지도에는 48개 핵심 프로젝트가 수록). "학문에는 선후가 없으며, 이룬 사람이 스승이다"라는 신조를 따릅니다.

오픈소스 프로젝트는 전력, 물류·택배, 의료·건강, 자동차 전자, 산업 제어, 교육, 크로스보더 전자상거래, 기업 관리, 인터넷, 빅데이터와 중국 정보기술 자립화 등 산업 분야에 활용되며, 이들 산업에 소프트웨어와 하드웨어가 결합된 통합 솔루션을 제공합니다.

오픈소스 컴포넌트는 NuGet에서 누적 <!--nuget-total:start-->6.97M<!--nuget-total:end-->회 다운로드되었습니다(생태계 전체 기준, 2026년 12월).

웹사이트: https://newlifex.com · 오픈소스 조직: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>위챗 공식 계정: 智能大石头(스캔하여 팔로우)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## 라이선스

MIT, 완전 오픈소스입니다. 상업적 사용 / 수정 / 재배포가 허용됩니다(비공개 배포를 위해 "NewLife"를 기업 브랜드로 교체 가능). 강력한 이름 인증서 `newlife.snk`가 내장되어 있습니다.

> 이 프로젝트가 도움이 되었다면 Star를 눌러 주시고, 팀에 공유하거나 Issue/PR로 개선 제안을 보내 주세요.
