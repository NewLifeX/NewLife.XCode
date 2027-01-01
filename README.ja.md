# NewLife.XCode - データミドルウェア / スーパーORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ この翻訳は構成を含め古くなっている可能性があります。正式な版は[英語版 README](README.md)です。

**NewLife.XCode** は、「CRUD + 極限のパフォーマンス + 大規模データ」に特化した高性能な .NET データミドルウェアです。マルチレベルキャッシュ、自動モデリング/マイグレーション、シャーディング、型付きクエリ、データベース間移行を備えています。MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner などに対応しています。本番環境では 1 テーブルあたり数百億行に達し、クエリのスループットは（キャッシュ戦略により）数十億 QPS に達することがあります。

ドキュメント：https://newlifex.com/xcode   コミュニティ QQ グループ：1600800 / 1600838

**目次**：[クイックスタート](#クイックスタート) · [XCode を選ぶ理由](#xcode-を選ぶ理由) · [主な機能](#主な機能) · [エコシステムマップ](#エコシステムマップ) · [ドキュメント](#ドキュメント) · [コントリビュート](#コントリビュート) · [チーム](#チーム) · [ライセンス](#ライセンス)

## 対応データベース

XCode はデータベースごとに個別の ADO.NET ドライバーパッケージを介して接続します。使用するデータベースのパッケージをインストールしてください。ドライバーが見つからない場合、エラーメッセージに追加すべきパッケージ名も表示されます。現在 **33 の通信プロトコルプロバイダー**（リレーショナル、組み込み、時系列、列指向、ドキュメント、フェデレーテッドクエリ、クラウドデータウェアハウス）を内蔵し、合計 **55 のデータベース**に対応しています。33 の専用プロバイダーに加え、MySQL、PostgreSQL、Prometheus プロバイダーを再利用する **22 のプロトコル互換データベース**です。

| データベース | プロバイダー | NuGet ドライバーパッケージ | 種類 |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | リレーショナル |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | リレーショナル |
| PostgreSQL | `PostgreSQL` | `Npgsql` | リレーショナル |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | リレーショナル |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | 組み込み |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | リレーショナル |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | リレーショナル |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | リレーショナル |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | リレーショナル |
| Kingbase | `KingBase` | `Kdbndp` | リレーショナル |
| HighGo | `HighGo` | `Nhgdb` | リレーショナル |
| VastBase | `VastBase` | `Npgsql` | リレーショナル |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | リレーショナル |
| Hana | `Hana` | `Sap.Data.Hana` | インメモリ |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | マルチモデル |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | 列指向 |
| Vertica | `Vertica` | `Vertica.Data` | 列指向 |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | 列指向 |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | 組み込み OLAP |
| Snowflake | `Snowflake` | `Snowflake.Data` | クラウド DWH |
| Teradata | `Teradata` | `Teradata.Client.Provider` | クラウド DWH |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | クラウド |
| TDengine | `TDengine` | NewLife.TDengine | 時系列 |
| InfluxDB | `InfluxDB` | 内蔵 | 時系列 |
| OpenTSDB | `OpenTSDB` | 内蔵 | 時系列 |
| IoTDB | `IoTDB` | 内蔵 | 時系列 |
| Prometheus | `Prometheus` | 内蔵 | 時系列 |
| MongoDB | `MongoDB` | `MongoDB.Driver` | ドキュメント |
| Presto | `Presto` | `NewLife.Presto` | フェデレーテッド |
| Trino | `Trino` | `NewLife.Presto` | フェデレーテッド |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | 組み込み / ネットワーク |
| SonnetDB | `SonnetDB` | `SonnetDB` | 組み込み / リモート |
| Network | `Network` | 内蔵 | 仮想 |

プロトコル互換データベースは新しいプロバイダーを必要としません。接続文字列のプロバイダー名が組み込み別名を選択します：

| データベース | 再利用プロバイダー | 接続プロバイダーの別名 |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase（MySQL モード） | `MySql` | `oceanbase` |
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

同じカタログは実行時に `DatabaseProducts.All` から取得でき、`DatabaseProducts.ProtocolCount` と `DatabaseProducts.Count` が 2 つの合計を返します。 Access と SqlCe のプロバイダーは残されていますが無効です。

## クイックスタート

### インストール

NuGet 参照（任意のプロジェクト）：

```
dotnet add package NewLife.XCode
```

またはテンプレートのスキャフォールドを使用します：

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> 強名証明書は組み込み済みです（newlife.snk）。企業向けプライベートフレームワーク用に再コンパイルできます。

### モデルの定義（db.xml）

```xml
<?xml version="1.0" encoding="utf-8"?>
<Tables Version="1.0" Output="MyEntity" NameSpace="Model" BaseClass="Entity" ConnName="DB">
  <Table Name="UserInfo" Description="ユーザー情報">
    <Columns>
      <Column Name="Id" DataType="Int32" Identity="True" PrimaryKey="True" Description="会員 ID" />
      <Column Name="UserName" DataType="String" Nullable="False" Description="会員名" />
      <Column Name="Password" DataType="String" Nullable="False" Description="会員パスワード" />
      <Column Name="Age" DataType="Int32" Description="会員年齢" />
    </Columns>
  </Table>
</Tables>
```

### エンティティクラスの生成

- xcodetool.exe をディレクトリにダウンロードしてダブルクリックするか、次を実行します：`dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`。
- 生成されるファイル：用户信息.cs（データクラス、上書きされます）+ 用户信息.Biz.cs（ビジネスクラス、上書きされません）。

### CRUD

```csharp
using XCode;

var user = new UserInfo { UserName = "山田太郎", Password = "123456", Age = 18 };
user.Insert();
Console.WriteLine("新しいレコードを挿入しました。ユーザー ID: " + user.Id);

var u2 = UserInfo.FindById(user.Id);
u2.Age = 19;
u2.Update();

var list = UserInfo.FindAll(UserInfo._.Age > 10 & UserInfo._.UserName == "山田太郎");
UserInfo.FindById(user.Id)?.Delete();
```

> キャッシュを使用する場合：エンティティ数が 1000 未満なら全テーブルキャッシュ、それ以外は通常のクエリ / 単一オブジェクトキャッシュを使用します。

## XCode を選ぶ理由

- **自社開発・独自実装**：中国で完全に開発され、サードパーティ製コンポーネントを一切使用していません。自ら管理でき、長期的な保守体制を備えています。
- **シンプルさ**：ビジネスシナリオの 90% は単一テーブルのエンティティ操作だけで済み、SQL を手書きする必要はありません。
- **Dapper 互換**：任意の SQL クエリを実行し、任意のエンティティモデルにマッピングできます。Dapper の使い方と完全に互換でありながら、キャッシュ、読み書き分離、トレーシングを追加しています。
- **極限のパフォーマンス**：主要パスでのマルチレベルキャッシュ + バッチ最適化 + インメモリ結合により、クエリ速度は生の SQL を大きく上回る可能性があります。
- **大規模データ**：ネイティブのページングとシャーディング戦略。本番プロジェクトでは 1 テーブルあたり数百億行に達し、ページングアルゴリズムは複数のデータベースに適応します。
- **安定性と成熟**：20 年以上の進化と幅広い本番検証を経ており、古い .NET Framework バージョン（net45 以降）との互換性を維持しています。
- **自動マイグレーション**：モデル/エンティティがそのままスキーマとなり、新しいフィールドはデプロイ時に自動同期されます。追加の SQL スクリプトは不要です。
- **分散への進化**：テーブル単位 / 時間 / 主キーによるネイティブなシャーディング戦略を備え、スムーズな分割とスケーリングを実現します。
- **プラグイン可能**：DAL 抽象化 + 分離されたプロバイダーにより、独自のデータベースアダプターをサポートします。

## 主な機能

<details>
<summary><b>モデリング &amp; コード生成</b> (5)</summary>

| 機能 | 主な特徴 |
| --- | --- |
| XML モデル（Tables/Columns/Indexes） | モデルが唯一の情報源であり、属性はインデックス、一意制約、既定値、説明、拡張プロパティをカバーします。 |
| コードジェネレーター | `xcodetool`（グローバルツール / exe）または VS の T4 テンプレートが、XML モデルからエンティティクラスを生成します。 |
| データクラス（`.cs`） | 生成のたびに上書きされます。フィールドと基本クエリを保持します。 |
| ビジネスクラス（`.Biz.cs`） | 初回生成後は上書きされません。カスタムロジックはここに記述します。 |
| 自動生成メソッド | インデックスと列から `FindByXxx` / `Search` ヘルパーメソッドとテンプレートが自動生成されます。 |

</details>

<details>
<summary><b>エンティティランタイム &amp; DAL</b> (7)</summary>

| コンポーネント | 役割 |
| --- | --- |
| `IEntity` / `Entity` | フィールド、検証、ライフサイクルをカプセル化したリッチなドメインモデル。 |
| `IEntityOperate` | 静的操作用のエントリポイント（Find / FindAll / Query など）。 |
| `EntityFactory` | エンティティメタデータキャッシュのファクトリ。 |
| `EntitySession`（`Meta.Session`） | 特定の接続/テーブルにおけるエンティティのコンテキスト。セッションレベルのキャッシュ/統計を持ちます。 |
| `Meta` | エンティティの静的コンテキスト（テーブルスキーマ、フィールド、キャッシュ、シャーディングポリシーなど）。 |
| `DAL` / `IDatabase` / `IDbSession` | 統一されたデータベースアクセスとメタデータ操作。 |
| `CheckTables()` | 起動時/初回アクセス時にスキーマを確認・同期します。必要に応じて非同期または同期で実行できます。 |

</details>

<details>
<summary><b>クエリ DSL</b> (8)</summary>

| 機能 | 主な特徴 |
| --- | --- |
| `IQueryable<T>` LINQ（v12.0） | `Entity<T>.Query` が `IQueryable<T>` を返し、`Where/OrderBy/Skip/Take/Count/First/ToList` などの標準 LINQ 操作をサポートします。 |
| `DAL.Select<T>()` Fluent クエリ（v12.1） | `DAL.Select<T>()` が現在の接続にバインドされた `IQueryable<T>` を返し、`WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList` の完全なチェーン呼び出しをサポートします。 |
| ナビゲーションプロパティ（v12.1） | `HasOne`/`HasMany` Fluent API でナビゲーション関係を構成し、`Include` がパスを構築して一括読み込みし、`SelectBuilder` がナビゲーション関係をまたぐ JOIN をサポートします。 |
| `WhereIf` インライン条件 | `Query.WhereIf(condition, predicate)` と `FindAllWhereIf` により動的フィルタリングが可能です。 |
| `WhereExpression` | `&` / `\|` / `Contains` / `Between` / `Like` を連鎖させた式の合成。 |
| `Find` / `FindAll` / `Query` / `PageFindAll` | クエリのエントリポイント。`PageFindAll` にはページングが組み込まれています。 |
| `Pager` / `PageParameter` | ページング、並べ替え、`TotalCount` 統計、データスコープ拡張を保持します。 |
| ウィンドウ関数（v12.0） | `SelectBuilder.Window` + `WindowFunction` が ROW_NUMBER/RANK/DENSE_RANK および集計ウィンドウ関数をサポートします。 |

</details>

<details>
<summary><b>マルチレベルキャッシュシステム</b> (6)</summary>

読み取りが多く書き込みが少ないワークロード向けに設計されています：

| キャッシュ | 主な特徴 |
| --- | --- |
| `Meta.Count` | 高速な行数キャッシュ（1000 を超える場合はシステムインデックスを使用。SQLite は Max(identity) と非同期の正確な補正を使用）。 |
| `EntityCache`（`Meta.Cache.Entities`） | 全テーブルキャッシュ（1000 行未満の小さなテーブルに推奨。10000 行を超える場合は禁止）。 |
| `SingleCache`（`Meta.SingleCache[key]`） | 主キー/代替キーによる辞書レベルの単一オブジェクトキャッシュ。ユーザーのような頻繁なポイント参照に適しています。 |
| 有効期限ポリシー | 既定では 60 秒。期限切れの読み取りは古いデータを即座に返し、非同期で更新します。書き込みはキャッシュを即座に無効化/更新します。 |
| トランザクション認識 | トランザクション内では変更が蓄積され、コミット/ロールバック後にキャッシュが一律でクリアまたはロールバックされます。 |
| 二次キャッシュ（v12.0） | `CacheInvalidator.Provider` が Redis を注入し、バージョン機構を通じてプロセス間でエンティティキャッシュの無効化を調整します。 |

</details>

<details>
<summary><b>リバースエンジニアリング &amp; 移行</b> (3)</summary>

| 機能 | 主な特徴 |
| --- | --- |
| スキーマのリバースエンジニアリング | エンティティからテーブルスキーマとインデックスを逆生成・変更し、自動的に整合性を保ちます。 |
| エンティティ単位の移行ポリシー | テーブルレベルの `Migration` 設定（モデルの `Table` 属性 / `[BindTable]` / `TableItem` の起動時上書き）により、エンティティごとのリバースエンジニアリング戦略（Off / ReadOnly / On / Full）を制御します。 |
| モデル抽出とデータベース間移行 | 任意のデータベースからのモデル抽出 + データベース間のデータ移行（DataMigration コンパニオンツール）をサポートします。 |

</details>

<details>
<summary><b>シャーディング（ShardPolicy）</b> (3)</summary>

| 機能 | 主な特徴 |
| --- | --- |
| `ShardPolicy` 抽象化 | `TimeShardPolicy` の例：日付ごとにテーブル名 Table_yyyyMMdd。 |
| 透過的なルーティング | ビジネスコードは引き続き Find / Insert / Update を呼び出すだけで、実際のテーブル名を意識しません。 |
| カスタム戦略 | 主キーハッシュ / 時間 / 範囲の戦略をカスタマイズできます。 |

</details>

<details>
<summary><b>トランザクション &amp; キャッシュ整合性</b> (3)</summary>

| シナリオ | 主な特徴 |
| --- | --- |
| 非トランザクション書き込み | 書き込みは関連キャッシュを即座に期限切れにし、非同期で再構築します。同時に読み書きの整合性のため、インメモリオブジェクトの直接更新を試みます。 |
| コミット | トランザクション内では全テーブルキャッシュはクリアされず、ヒットしたオブジェクトのみローカルで変更されます。コミット後に一律でクリアまたは更新されます。 |
| ロールバック | ロールバック時には、トランザクション内で行った変更が元に戻されます。 |

</details>

<details>
<summary><b>パフォーマンス最適化</b> (6)</summary>

| 手法 | 主な特徴 |
| --- | --- |
| マルチレベルキャッシュ | ホットなクエリをデータベースから遠ざけます。 |
| バッチ書き込み | 複数フィールド・複数レコードの操作をマージします（内部最適化）。 |
| ページングアルゴリズム | データベース/バージョンごとに最適な戦略を選択します。 |
| 遅延/非同期 | 行数、モデルチェック、キャッシュ更新はすべて非同期で実行できます。 |
| リフレクションキャッシュ / デリゲート高速化 | エンティティのプロパティアクセサーを事前にウォームアップします。 |
| インメモリ関連付け | まずメインテーブルをキャッシュし、その後メモリ内で「疑似結合」を実行します。 |

</details>

<details>
<summary><b>データスコープ &amp; マルチテナント</b> (5)</summary>

| 機能 | 主な特徴 |
| --- | --- |
| データスコープ | 行レベルのデータアクセス制御。「すべて / 部門とサブ部門 / 部門 / 自分のみ / カスタム」の 5 つのスコープをサポートします。 |
| スコープの組み込み | `DataScopeContext` + `DataScopeInterceptor` が、クエリフィルターの適用、挿入時の既定の所有権設定、更新/削除時の検証を自動で行います。 |
| エンティティのオプトイン | エンティティが `IUserScope` / `IDepartmentScope` / `IDataScope` を実装します。部門管理者は自動的に可視スコープに含まれ、自分のデータには常にアクセスできます。 |
| マルチテナント | エンティティが `ITenantScope` を実装すると、`TenantInterceptor` がクエリにテナントフィルターを自動付加し、書き込み時にテナント識別子を検証/補完します。`TenantId` 列を持つビジネスクラスでは、EntityBuilder が自動的に `ITenantScope` を実装します。 |
| 詳細 | 詳細は `Doc/数据权限.md` と `Doc/权限管理.md` を参照してください。 |

</details>

<details>
<summary><b>マルチデータベース構成</b> (4)</summary>

| 機能 | 主な特徴 |
| --- | --- |
| 既定は SQLite | 開発時は SQLite が既定です（ゼロ構成）。 |
| 接続設定 | デプロイ時は構成ファイルまたは環境変数で `XCode_{ConnName}` を構成します。 |
| プロバイダー識別子 | 接続文字列にはプロバイダー識別子を含める必要があります（例：`provider=MySql;server=...;user=...;******;database=...;`）。 |
| 複数接続 | 同一プロセス内で複数のデータベース接続名（ConnName）を併用できます。 |

</details>

### 使用例

#### 動的な条件とページング

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### 指定フィールドの更新（キャッシュをバイパス。通常の使用には推奨しません）

```csharp
UserInfo.Update(UserInfo._.UserName == "山田太郎" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### カスタム並べ替えと列の射影

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### インデックスと生成メソッド

モデルにインデックスを追加します：

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

再生成後、`FindByUserName`、複合条件のヘルパーメソッド / Search テンプレートが自動的に生成されます。

エンティティキャッシュ戦略：`Meta.Session.Count < 1000` の場合はインメモリコレクションの検索を使用し、それ以外はデータベースまたは単一オブジェクトキャッシュを使用します。

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### シャーディングの例

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // カスタマイズ可能なデータベース名ポリシー
    TablePolicy = "{0}_{1:yyyyMMdd}", // テーブル名テンプレート
    Step = TimeSpan.FromDays(1)
};
```

Insert / Query などの他のコードはすべて変更不要で、自動的に対応する日付テーブルへルーティングされます。

#### 元のサンプル（保持）

<details>
<summary><b>元の CRUD と複雑なクエリのサンプル</b></summary>

##### 作成・読み取り・更新・削除

```csharp
var user = new UserInfo();
user.UserName = "山田太郎";
user.Password = "123456";
user.Age = 18;
user.Insert();
Console.WriteLine("新しいレコードを挿入しました。ユーザー ID: " + user.Id);

var u = UserInfo.FindById(1);
u.UserName = "山田太郎";
u.Password = "123456";
u.Age = 19;
u.Update();

u = UserInfo.FindById(1);
Console.WriteLine($"ユーザー ID={u.Id} 年齢を更新しました: {u.Age}");
```

##### 複雑なクエリ

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "山田太郎" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### ベンチマーク

| 機能 | 指標（一般的な環境） | 備考 |
| ---- | ---------------- | ---- |
| シングルマシン Insert | 最大約 890k TPS | バッチ / キャッシュ + SQLite / RAM ディスクの組み合わせテスト |
| シングルマシン Query | 最大約 18 億 QPS | 小さなテーブル + エンティティキャッシュ / 単一オブジェクトキャッシュのシナリオ |
| テーブルあたりのデータ量 | 本番で数百億行 | ページング + シャーディング戦略 |

> 実際のパフォーマンスは、データベースの種類 / ハードウェア / シャーディング戦略 / キャッシュヒット率に依存します。

### FAQ

- 最初の Count が速いのはなぜですか？ `Meta.Count` はシステムインデックスを使用します。SQLite ではまず identity の最大値を取得し、その後非同期で精緻化する場合があります。
- 更新後、キャッシュはどれくらいで整合しますか？ 現在のプロセス内の書き込みは即座に反映されます。プロセス間ではキャッシュの期限切れを待つか、アクティブな無効化戦略を使用してください。
- 自動マイグレーションを無効にできますか？ `Migration=Off` を設定するか（グローバルまたはテーブル単位）、必要に応じて ReadOnly/On/Full を使用します。
- 複雑な複数テーブルのクエリは？ 複数の単一テーブルクエリ + インメモリ関連付けを推奨します（キャッシュヒット時は高速で、構造も明確です）。

## ドキュメント

- [XCode ドキュメントナビゲーション](Doc/XCode文档导航.md)：モジュール別に整理された完全なドキュメント索引
- [XCode ユーザーマニュアル](Doc/XCode使用手册.md)：エンドツーエンドの利用手順
- [アーキテクチャ設計](Doc/架构设计.md)：レイヤー、コンポーネント、主要な設計判断
- [多言語ローカライズ](Doc/多语言本地化.md)：メッセージモデル、言語テーブル、実行時の上書き
- オンラインドキュメント：https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md)：バージョン履歴

## コントリビュート

### ビルドとテスト

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- テストケースは `XUnitTest.XCode` に追加してください。パフォーマンスに関わる提案には、ベンチマークまたは説明を添えてください。
- リポジトリの規約に従ってください（強名、マルチ TFM、XML コメント、条件付きコンパイル）。
- 公開 API の変更には移行戦略（Obsolete → 削除）が必要です。

### リリース

`v` プレフィックスのタグ（例：`v2026.1018`）をプッシュすると `.github/workflows/publish.yml` がトリガーされます。ワークフローは XCode、XCodeTool、およびプロバイダーパッケージ（`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`）をパックし、NuGet.org と GitHub Packages にプッシュします。

### フィードバック

- Issue / PR を歓迎します：パフォーマンス最適化 / 新しいデータベースプロバイダー / ドキュメントの改善。
- 提出前に `dotnet build` と関連するユニットテストが通ることを確認し、コードスタイルとコミットメッセージに関するリポジトリの規約に従ってください。
- バグや提案は [Issue](https://github.com/NewLifeX/NewLife.XCode/issues) で報告してください。Star と PR を歓迎します。

## エコシステムマップ

NewLife エコシステムは依存関係に基づいて階層化され、各プロジェクトは独立したバージョン管理とリリースを行います。以下のマップはすべての NewLife リポジトリで逐語的に同一であり、各プロジェクトはコードリポジトリと対応する NuGet パッケージにリンクしています。

| プロジェクト | 概要 | ダウンロード数 |
| --- | --- | --- |
| **基盤** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | NewLife エコシステムの基盤となるコアライブラリ：ログ、構成、キャッシュ、ネットワーク、シリアライズ、スケジューリング、APM トレーシングを統一的に提供し、高性能と低アロケーションを両立します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | 高性能 .NET データミドルウェア：多層キャッシュ、自動シャーディング、型付きクエリにより単一テーブルで数百億件級のデータを支え、数十種類のデータベースに対応します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | 高性能 .NET ネットワーク通信ライブラリ：TCP/UDP と SRMP プロトコルに対応し、単一マシンで 177 万 pps、400 万の長接続を実測しました。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | 統一された .NET リモート通信フレームワーク：SRMP、HTTP、WebSocket 上で RPC、ストリーミング配信、デバイスへのコマンド送信、自動更新を提供します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | 長時間稼働する .NET アプリケーション向けのクロスプラットフォームサービスフレームワーク：プログラムをシステムサービスとしてインストールし、起動・停止、監視、再起動、自動復旧を統一的に提供します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | NewLife プロジェクト向けの dotnet new テンプレート集：管理画面、Web API、データレイヤー、バックグラウンドタスク、システムデーモン、ネットワークサービスを網羅します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **データとメッセージング** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | 高性能 .NET Redis クライアント：マイクロ秒級の遅延を実現し、接続プールとメッセージキューを内蔵。Alibaba Cloud、Tencent Cloud、Huawei Cloud の Redis にも対応します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | 純マネージド .NET RocketMQ クライアント：Remoting と gRPC の両プロトコルに対応し、サードパーティ依存はゼロ。Apache RocketMQ と複数のクラウドメッセージキューに適合します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | サードパーティ依存ゼロの MQTT プロトコル実装：1 つのパッケージでクライアントと Broker を提供し、3.1 から 5.0 までをカバー。クラスタリング、ブリッジ、ルールエンジンを内蔵します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | 純 C# 製ハイブリッドデータベース：組み込みとネットワークの 2 モードで動作し、1 つのエンジンに関係型、時系列、メッセージキュー、キーバリューストアを統合。フォルダーをコピーするだけでバックアップと移行ができます。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | 純 C# かつサードパーティ依存ゼロの MySQL ADO.NET ドライバー：パイプライン化された一括書き込みとエンドツーエンドの非同期処理でスループットを高め、XCode と EF に対応します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | 純 C# 製 TDengine ADO.NET ドライバー：アドレスに応じて REST、WebSocket、ネイティブ RPC を自動選択し、前の 2 つはローカルの動的ライブラリが不要です。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | 純 C# かつサードパーティ依存ゼロの ADO.NET ドライバー：1 つのパッケージで PrestoDB と Trino に対応し、XCode を優先的にサポート。読み取り専用の EF Core/EF6 も利用できます。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web と分散** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | .NET 向けの管理画面を高速開発するための基盤：エンティティを定義するだけで、ユーザー権限と標準 API を備えた管理画面が得られます。SSO、OAuth サーバー、マルチテナント機能を内蔵します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Cube の Vue 3 + Element Plus フロントエンドスキン：バックエンドでコントローラーとフィールドのメタデータを定義すると、すぐに使える CRUD 画面が得られ、部分的な上書きとマイクロフロントエンドへの組み込みに対応します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Cube の React 19 + Ant Design 6 フロントエンドスキン：バックエンドのフィールドメタデータに従って一覧とフォームを生成し、NewLife.Cube と組み合わせてパッケージを参照するだけで完全な管理画面が得られます。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | 分散アプリケーションの登録・検出、構成、監視、リリース、ゲートウェイを 1 つのプラットフォームに集約。アプリケーションは 2 行のコードを追加し、ノードにはエージェントを 1 つインストールするだけで接続できます。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | 純 .NET 製の分散タスクスケジューリングとリアルタイムデータ計算プラットフォーム：大きなタスクを並列シャードに分割し、失敗時は自動リトライ。ビジネス側は Handler を 1 つ書くだけです。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI・UI・ビジョン** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | .NET 向けのオープンソース AI 基盤ライブラリ：統一された IChatClient インターフェイスで 47 社のモデルサービスプロバイダーに接続し、関数呼び出し、MCP、マルチモーダル、マルチエージェント機能を提供します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | NewLife.AI をベースにしたオープンソースの標準 Web チャットシステム兼 AI ゲートウェイ：マルチモデル対話、スキル、使用量管理を提供し、単独でデプロイするか ASP.NET Core に組み込めます。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | 純マネージド .NET 画像基盤ライブラリ：OS のグラフィックスコンポーネントなしで多形式のエンコード・デコード、ピクセル処理、2D レンダリングを実行でき、NativeAOT にも対応します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | 産業用 HMI、監視パネル、中国の国産 IT 環境でのオフィス業務向けのクロスプラットフォーム UI フレームワーク：純マネージドで UI ツリー、レイアウト、スタイル、入力ルーティングを提供し、ネイティブブリッジを優先して自前描画をフォールバックとします。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | .NET 向けの画像理解ライブラリ：ピクセルを、検索・判断に使えるテキスト、バーコード、検出対象、顔の結果に変換し、認識エンジンは差し替え可能です。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | .NET 向けの表形式・ストリームデータ機械学習ライブラリ：データ取得、学習、保存、推論の 4 ステップで業務テーブルをデプロイ可能なモデルに変え、ONNX を通じて外部の学習成果を再利用できます。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **産業と IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | IoT 標準ライブラリ：統一されたドライバーインターフェイス、物モデル、トランスポート契約を定義し、IoT プラットフォームとハードウェアドライバーを分離。シリアルポート、TCP、HTTP などの汎用ドライバーも提供します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | 産業現場向けの Modbus プロトコルライブラリ：マスターとスレーブの両方を備え、19 個のファンクションコードと TCP/UDP/RTU/ASCII 伝送をカバー。連続アドレスをまとめて一括収集できます。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | シーメンス S7 プロトコルライブラリ：S7-200 から S7-1500 などのシリーズに純マネージドでアクセスし、DB と入出力エリアの読み書き、PLC シミュレーターの内蔵に対応。IoT 標準ドライバーとしても利用できます。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | オムロン PLC プロトコルライブラリ：FINS/TCP、FINS/UDP、HostLink で Ethernet 接続機種とシリアル接続機種をカバーし、サードパーティ依存ゼロでメモリエリアの読み書きとデバイス監視を実現します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | 三菱 PLC 通信ライブラリ：シリアル FxLinks と MC、SLMP の Ethernet フレームで FX、Q、iQ-R などのシリーズをカバーし、純マネージドで商用ライセンスライブラリに依存しません。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | シュナイダー PLC 通信ドライバー：Modbus TCP をベースに %MW、%M、%I、%QW などのネイティブアドレスを解釈し、タグベースの読み書きと自動型変換でプロトコルの詳細を隠蔽します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | OPC UA と OPC DA のプロトコルドライバー：2 種類の OPC サーバーを IoT ポイントの読み書きインターフェイスに統一し、品質コードとタイムスタンプ付きの結果を返します。プロセス制御と製造業のデータ収集向けです。 | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet/IP ビルディングオートメーションプロトコルスタック：純マネージドでデバイス検出、プロパティの読み書き、COV 変更購読、アラーム処理を実装し、クライアントとサーバーの両方を備え、IoT プラットフォームのドライバーとして利用できます。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | LoRaWAN のネットワークサーバーとアプリケーションサーバーのフルスタック：純 C# 実装で、Semtech ゲートウェイに接続し、OTAA/ABP によるネットワーク参加、Class A/C のダウンリンクスケジューリング、データの永続化を行います。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | 軽量な IoT プラットフォーム兼エッジゲートウェイ：サウスバウンドでは NewLife.IoT ドライバーでデバイスデータを収集し、ノースバウンドでは HTTP/MQTT で報告と制御コマンドの送信を行います。独自プラットフォームのスキャフォールドとしても使えます。 | — |
| **車載テレマティクス** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | JT/T 808 の車両位置情報と監視をエンドツーエンドで扱うライブラリ：2011/2013/2019 の 3 バージョンと 70 以上のメッセージボディに対応し、TCP ゲートウェイ、Web 管理、メッセージ消費サービスを付属します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | JT/T 809 プラットフォーム間相互接続プロトコル：上位・下位の運輸监管部门プラットフォーム向けのクライアントとサーバーを提供し、リンク暗号化に対応。2011/2013/2019 の 3 バージョンの業務メッセージをカバーします。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078 車載ビデオプロトコル：RTP を解析して FLV/fMP4 にリマックスし、TCP/UDP 接続、HTTP/WebSocket ライブ配信、録画再生を提供します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **ドメインコンポーネント** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | .NET 向けのオープンソースオフィス文書ライブラリ：外部依存ゼロで Excel、Word、PPT、PDF などの形式を統一的に読み書きし、AI 編集向けに構造スナップショットとアンカーパッチを提供します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | .NET 向けのクロスプラットフォーム音声処理ライブラリ：純マネージド実装を優先してコーデック、DSP、音声前処理、コンテナの読み書きを実現し、信号チェーンを自由に組み合わせられます。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | IoT 監視とリアルタイムストリーミング向けの .NET ビデオライブラリ：フレーム単位の API でコーデック、コンテナ、ストリーム配信を構成し、ONVIF や GB/T 28181 などの映像シーンをカバーします。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | 1 つの IMap インターフェイスで百度地図、高徳地図、テンセント地図、天地図などの地理サービスを統合。座標相互変換とマルチ Key のサーキットブレーカーを内蔵し、ベンダーを切り替えてもコードを変更する必要はありません。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | サーバー向けの IPv4 ジオロケーションデータベース：オフラインではメモリマップ上の二分検索でテーブル全体の読み込みを回避し、オンライン検索は任意でキャッシュ付き。データファイルは自動更新されます。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | 勤怠、シフト管理、課金向けのオフライン中国祝日ライブラリ：例年の休日と振替休日を内蔵し、将来の年も算出可能。旧暦と二十四節気も付属します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **ツールと製品** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | 開発者と運用担当者向けのクロスプラットフォーム・オフラインツールボックス：コード生成、ネットワークと産業機器のデバッグ、暗号化・復号、正規表現、テキスト処理などの一般的な機能を統合します。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | xUnit テストの実行順序を制御するライブラリ：ソースの順序での実行に対応し、TestOrder 属性で優先度を指定して、依存関係のあるテストケースを意図どおりに実行できます。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | プロキシサーバーホスト：1 つのプロセスで NAT ポート転送、HTTP フォワードプロキシとリバースプロキシを同時にホストし、システムサービスとしてインストール可能。構成のホットリロードと NativeAOT に対応します。 | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | すぐに使えるセルフホスト型 Git プラットフォーム：パブリックとプライベートのリポジトリ、チームと個人の 2 段階の権限に対応し、コード閲覧、Blame レビュー、操作監査を内蔵します。 | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | 低バージョンのホストから起動できる .NET ランタイムインストーラー：OS に応じて LTS/STS バージョンを自動選択してサイレントインストールし、古い Windows と Linux にも対応します。 | — |

> バッジは各プロジェクトの主要な NuGet パッケージを示します。OPC は UA と DA の 2 パッケージを並べて表示しています。その他のテーマパッケージ、拡張パッケージ、サテライトパッケージは各 NuGet ページを参照してください。表に掲載していないその他のコンポーネント（Office 拡張、各種プロトコルドライバー、スキンなど）は [NewLifeX 組織](https://github.com/NewLifeX) と [newlifex.com](https://newlifex.com) をご覧ください。

## 新生命開発チーム

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

新生命チーム（NewLife）は 2002 年に設立され、20 年以上にわたり .NET、IoT、AI の技術エコシステムに注力してきました。100 近いオープンソースプロジェクトを主導し（エコシステムマップには 48 の主要プロジェクトを収録）、「学問に先後なし、達する者が師である」を信条としています。

オープンソースプロジェクトは、電力、物流・宅配、医療・健康、自動車エレクトロニクス、産業制御、教育、越境 EC、企業管理、インターネット、ビッグデータ、中国の IT 国産化（信創）などの業界に広がり、これらの業界にソフトウェアとハードウェアを一体化したソリューションを提供しています。

オープンソースコンポーネントは NuGet で累計 <!--nuget-total:start-->6.97M<!--nuget-total:end--> 回ダウンロードされています（エコシステム全体、2026-12 時点）。

ウェブサイト：https://newlifex.com · オープンソース組織：https://github.com/NewLifeX · NuGet：https://www.nuget.org/profiles/newlife

<details>
<summary>WeChat 公式アカウント：智能大石头（スキャンしてフォロー）</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## ライセンス

MIT、完全オープン。商用利用 / 改変 / 再配布が可能です（プライベートデプロイでは「NewLife」を自社ブランドに置き換えられます）。強名証明書 `newlife.snk` は組み込み済みです。

> このプロジェクトが役に立ったら、Star を付けるか、チームで共有するか、Issue/PR で改善提案をお送りください。
