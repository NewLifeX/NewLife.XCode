# NewLife.XCode - Intergiciel de données / Super ORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ Cette traduction peut être obsolète, y compris sa structure ; la version de référence est le [README anglais](README.md).

**NewLife.XCode** est un intergiciel de données .NET hautes performances, axé sur « CRUD + performances extrêmes + données massives ». Il comprend le cache multi-niveaux, la modélisation/migration automatique, le partitionnement (sharding), les requêtes fortement typées et la migration inter-bases de données. Il prend en charge MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner et bien d'autres. Les déploiements en production atteignent des dizaines de milliards de lignes par table, et le débit de requêtes peut atteindre des milliards de QPS (avec des stratégies de cache).

Documentation : https://newlifex.com/xcode   Groupes QQ de la communauté : 1600800 / 1600838

**Sommaire** : [Démarrage rapide](#démarrage-rapide) · [Pourquoi XCode](#pourquoi-xcode) · [Fonctionnalités principales](#fonctionnalités-principales) · [Carte de l'écosystème](#carte-de-lécosystème) · [Documentation](#documentation) · [Contribuer](#contribuer) · [Équipe](#équipe) · [Licence](#licence)

## Bases de données prises en charge

XCode accède à chaque base de données via un package de pilote ADO.NET distinct. Installez le package correspondant à votre base de données ; si le pilote est absent, le message d'erreur indique également le package à ajouter. **33 fournisseurs de protocoles de communication** sont intégrés (relationnels, embarqués, séries temporelles, colonnaires, documentaires, requêtes fédérées et entrepôts de données cloud) et couvrent **55 bases de données** au total : 33 fournisseurs dédiés plus **22 bases de données compatibles protocole** qui réutilisent le fournisseur MySQL, PostgreSQL ou Prometheus.

| Base de données | Fournisseur | Package NuGet du pilote | Type |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | Relationnelle |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | Relationnelle |
| PostgreSQL | `PostgreSQL` | `Npgsql` | Relationnelle |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | Relationnelle |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | Intégrée |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | Relationnelle |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | Relationnelle |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | Relationnelle |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | Relationnelle |
| Kingbase | `KingBase` | `Kdbndp` | Relationnelle |
| HighGo | `HighGo` | `Nhgdb` | Relationnelle |
| VastBase | `VastBase` | `Npgsql` | Relationnelle |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | Relationnelle |
| Hana | `Hana` | `Sap.Data.Hana` | En mémoire |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | Multimodèle |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | Colonnaire |
| Vertica | `Vertica` | `Vertica.Data` | Colonnaire |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | Colonnaire |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | OLAP intégré |
| Snowflake | `Snowflake` | `Snowflake.Data` | Entrepôt de données cloud |
| Teradata | `Teradata` | `Teradata.Client.Provider` | Entrepôt de données cloud |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | Cloud |
| TDengine | `TDengine` | NewLife.TDengine | Séries temporelles |
| InfluxDB | `InfluxDB` | Intégré | Séries temporelles |
| OpenTSDB | `OpenTSDB` | Intégré | Séries temporelles |
| IoTDB | `IoTDB` | Intégré | Séries temporelles |
| Prometheus | `Prometheus` | Intégré | Séries temporelles |
| MongoDB | `MongoDB` | `MongoDB.Driver` | Documentaire |
| Presto | `Presto` | `NewLife.Presto` | Fédérée |
| Trino | `Trino` | `NewLife.Presto` | Fédérée |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | Intégrée / réseau |
| SonnetDB | `SonnetDB` | `SonnetDB` | Intégrée / distante |
| Network | `Network` | Intégré | Virtuelle |

Les bases de données compatibles protocole ne nécessitent pas de nouveau fournisseur ; le nom du fournisseur dans la chaîne de connexion sélectionne l'alias intégré :

| Base de données | Fournisseur réutilisé | Alias de fournisseur de connexion |
| --- | --- | --- |
| MariaDB | `MySql` | `mariadb` |
| TiDB | `MySql` | `tidb` |
| StarRocks | `MySql` | `starrocks` |
| Apache Doris | `MySql` | `doris` |
| OceanBase (mode MySQL) | `MySql` | `oceanbase` |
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

Le même catalogue est disponible à l'exécution via `DatabaseProducts.All` ; `DatabaseProducts.ProtocolCount` et `DatabaseProducts.Count` renvoient les deux totaux. Les fournisseurs Access et SqlCe sont conservés mais désactivés.

## Démarrage rapide

### Installation

Référence NuGet (tout projet) :

```
dotnet add package NewLife.XCode
```

Ou utilisez le squelette de modèle :

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> Le certificat de nom fort est intégré (newlife.snk) ; vous pouvez recompiler pour un framework d'entreprise privé.

### Définir le modèle (db.xml)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Tables Version="1.0" Output="MyEntity" NameSpace="Model" BaseClass="Entity" ConnName="DB">
  <Table Name="UserInfo" Description="Informations utilisateur">
    <Columns>
      <Column Name="Id" DataType="Int32" Identity="True" PrimaryKey="True" Description="ID du membre" />
      <Column Name="UserName" DataType="String" Nullable="False" Description="Nom du membre" />
      <Column Name="Password" DataType="String" Nullable="False" Description="Mot de passe du membre" />
      <Column Name="Age" DataType="Int32" Description="Âge du membre" />
    </Columns>
  </Table>
</Tables>
```

### Générer les classes d'entités

- Téléchargez xcodetool.exe dans le répertoire et double-cliquez dessus, ou exécutez : `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- Génère : 用户信息.cs (classe de données, écrasée) + 用户信息.Biz.cs (classe métier, non écrasée).

### CRUD

```csharp
using XCode;

var user = new UserInfo { UserName = "Jean Dupont", Password = "123456", Age = 18 };
user.Insert();
Console.WriteLine("Nouvel enregistrement inséré, ID utilisateur : " + user.Id);

var u2 = UserInfo.FindById(user.Id);
u2.Age = 19;
u2.Update();

var list = UserInfo.FindAll(UserInfo._.Age > 10 & UserInfo._.UserName == "Jean Dupont");
UserInfo.FindById(user.Id)?.Delete();
```

> Lors de l'utilisation des caches : moins de 1000 entités → cache de table complète ; sinon, utilisez des requêtes classiques / le cache d'objets uniques.

## Pourquoi XCode

- **Original et développé en interne** : entièrement développé en Chine, sans composants tiers, maîtrisé et soutenu par une maintenance à long terme.
- **Simplicité** : 90 % des scénarios métier ne nécessitent que des opérations d'entité sur une seule table, sans SQL écrit à la main.
- **Compatible Dapper** : exécute des requêtes SQL arbitraires et les mappe à n'importe quel modèle d'entité ; entièrement compatible avec l'usage de Dapper, avec en plus le cache, la séparation lecture/écriture et le traçage.
- **Performances extrêmes** : cache multi-niveaux sur le chemin critique + optimisation par lots + jointures en mémoire ; la vitesse d'interrogation peut être bien supérieure au SQL brut.
- **Données massives** : stratégies natives de pagination et de partitionnement ; les projets en production atteignent des dizaines de milliards de lignes par table ; les algorithmes de pagination s'adaptent à plusieurs bases de données.
- **Stable et mature** : plus de 20 ans d'évolution et une large validation en production ; conserve la compatibilité avec les anciennes versions de .NET Framework (depuis net45).
- **Migration automatique** : le modèle/entité est le schéma ; les nouveaux champs sont synchronisés automatiquement au déploiement, sans scripts SQL supplémentaires.
- **Évolution distribuée** : stratégies natives de partitionnement par table / temps / clé primaire pour une découpe et une montée en charge fluides.
- **Extensible** : abstraction DAL + fournisseurs séparés ; des adaptateurs de base de données personnalisés sont pris en charge.

## Fonctionnalités principales

<details>
<summary><b>Modélisation &amp; génération de code</b> (5)</summary>

| Fonctionnalité | Caractéristiques clés |
| --- | --- |
| Modèle XML (Tables/Columns/Indexes) | Le modèle est l'unique source de vérité ; les attributs couvrent les index, les contraintes d'unicité, les valeurs par défaut, les descriptions et les propriétés étendues. |
| Générateur de code | `xcodetool` (outil global / exe) ou le modèle T4 de Visual Studio transforme le modèle XML en classes d'entités. |
| Classe de données (`.cs`) | Remplacée à chaque génération ; contient les champs et les requêtes de base. |
| Classe métier (`.Biz.cs`) | Non remplacée après la première génération ; placez-y votre logique personnalisée. |
| Méthodes générées automatiquement | Les index et les colonnes produisent automatiquement des méthodes d'assistance `FindByXxx` / `Search` et des modèles. |

</details>

<details>
<summary><b>Exécution des entités &amp; DAL</b> (7)</summary>

| Composant | Responsabilité |
| --- | --- |
| `IEntity` / `Entity` | Modèle de domaine riche encapsulant les champs, la validation et le cycle de vie. |
| `IEntityOperate` | Point d'entrée statique des opérations (Find / FindAll / Query, etc.). |
| `EntityFactory` | Fabrique de cache des métadonnées d'entités. |
| `EntitySession` (`Meta.Session`) | Contexte d'une entité sur une connexion/table donnée, avec cache/statistiques au niveau de la session. |
| `Meta` | Contexte statique de l'entité (schéma de table, champs, caches, politique de partitionnement, etc.). |
| `DAL` / `IDatabase` / `IDbSession` | Accès unifié à la base de données et opérations sur les métadonnées. |
| `CheckTables()` | Vérifie et synchronise le schéma au démarrage/premier accès, de manière asynchrone ou synchrone selon les besoins. |

</details>

<details>
<summary><b>DSL de requête</b> (8)</summary>

| Capacité | Caractéristiques clés |
| --- | --- |
| `IQueryable<T>` LINQ (v12.0) | `Entity<T>.Query` renvoie `IQueryable<T>` et prend en charge les opérations LINQ standard telles que `Where/OrderBy/Skip/Take/Count/First/ToList`. |
| Requêtes fluides `DAL.Select<T>()` (v12.1) | `DAL.Select<T>()` renvoie un `IQueryable<T>` lié à la connexion courante et prend en charge les appels fluides entièrement chaînés `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| Propriétés de navigation (v12.1) | L'API Fluent `HasOne`/`HasMany` configure les relations de navigation ; `Include` construit les chemins et effectue un chargement par lots ; `SelectBuilder` prend en charge les JOIN sur les relations de navigation. |
| Conditions en ligne `WhereIf` | `Query.WhereIf(condition, predicate)` et `FindAllWhereIf` permettent un filtrage dynamique. |
| `WhereExpression` | Composition d'expressions chaînables avec `&` / `\|` / `Contains` / `Between` / `Like`. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | Points d'entrée des requêtes, avec pagination intégrée à `PageFindAll`. |
| `Pager` / `PageParameter` | Transporte la pagination, le tri, les statistiques `TotalCount` et les extensions de portée des données. |
| Fonctions de fenêtrage (v12.0) | `SelectBuilder.Window` + `WindowFunction` prennent en charge ROW_NUMBER/RANK/DENSE_RANK et les fonctions de fenêtrage d'agrégation. |

</details>

<details>
<summary><b>Système de cache multi-niveaux</b> (6)</summary>

Conçu pour les charges de travail à forte lecture et faible écriture :

| Cache | Caractéristiques clés |
| --- | --- |
| `Meta.Count` | Cache rapide du nombre de lignes (utilise les index système au-delà de 1000 ; SQLite utilise Max(identity) plus une compensation exacte asynchrone). |
| `EntityCache` (`Meta.Cache.Entities`) | Cache de table complète (recommandé pour les petites tables <1000 lignes ; interdit au-delà de 10000 lignes). |
| `SingleCache` (`Meta.SingleCache[key]`) | Cache d'objet unique au niveau dictionnaire par clé primaire/alternative ; adapté aux recherches ponctuelles fréquentes telles que les utilisateurs. |
| Politique d'expiration | 60 s par défaut. Les lectures expirées renvoient immédiatement des données périmées + rafraîchissent en asynchrone. Les écritures invalident/mettent à jour les caches immédiatement. |
| Prise en compte des transactions | Dans une transaction, les modifications s'accumulent ; les caches sont vidés ou restaurés uniformément après validation/annulation. |
| Cache de second niveau (v12.0) | `CacheInvalidator.Provider` injecte Redis et coordonne l'invalidation des caches d'entités entre processus via un mécanisme de version. |

</details>

<details>
<summary><b>Ingénierie inverse &amp; migration</b> (3)</summary>

| Capacité | Caractéristiques clés |
| --- | --- |
| Ingénierie inverse du schéma | Crée/modifie les schémas de table et les index à partir des entités, en les maintenant automatiquement cohérents. |
| Politique de migration par entité | La configuration `Migration` au niveau de la table (attribut `Table` du modèle / `[BindTable]` / surcharge au démarrage via `TableItem`) contrôle la stratégie d'ingénierie inverse par entité (Off / ReadOnly / On / Full). |
| Extraction de modèle & migration inter-bases | Prend en charge l'extraction de modèle depuis n'importe quelle base de données + la migration de données inter-bases (avec l'outil compagnon DataMigration). |

</details>

<details>
<summary><b>Partitionnement (ShardPolicy)</b> (3)</summary>

| Capacité | Caractéristiques clés |
| --- | --- |
| Abstraction `ShardPolicy` | Exemple `TimeShardPolicy` : nom de table Table_yyyyMMdd par date. |
| Routage transparent | Le code métier appelle toujours Find / Insert / Update et ne se soucie pas du nom réel de la table. |
| Stratégies personnalisées | Stratégies personnalisables par hachage de clé primaire / temps / plage. |

</details>

<details>
<summary><b>Transactions &amp; cohérence du cache</b> (3)</summary>

| Scénario | Caractéristiques clés |
| --- | --- |
| Écritures non transactionnelles | Les écritures expirent immédiatement les caches associés et les reconstruisent en asynchrone, tout en tentant de mettre à jour directement les objets en mémoire pour assurer la cohérence lecture/écriture. |
| Validation | Dans une transaction, les caches de table complète ne sont pas vidés ; seuls les objets touchés sont modifiés localement ; après validation, ils sont vidés ou rafraîchis uniformément. |
| Annulation | Lors d'une annulation, les modifications effectuées dans la transaction sont annulées. |

</details>

<details>
<summary><b>Optimisations de performances</b> (6)</summary>

| Technique | Caractéristiques clés |
| --- | --- |
| Cache multi-niveaux | Garde les requêtes fréquentes hors de la base de données. |
| Écritures par lots | Fusionne les opérations multi-champs et multi-enregistrements (optimisation interne). |
| Algorithmes de pagination | Choisit la stratégie optimale selon la base de données/version. |
| Différé/asynchrone | Les comptages de lignes, les vérifications de modèle et les rafraîchissements de cache peuvent tous s'exécuter en asynchrone. |
| Cache de réflexion / accélération par délégués | Pré-chauffe les accesseurs de propriétés des entités. |
| Association en mémoire | Met d'abord la table principale en cache, puis effectue des « pseudo-jointures » en mémoire. |

</details>

<details>
<summary><b>Portée des données &amp; multi-locataires</b> (5)</summary>

| Capacité | Caractéristiques clés |
| --- | --- |
| Portée des données | Contrôle d'accès aux données au niveau des lignes selon cinq portées : « Toutes / Département et sous-départements / Département / Uniquement soi-même / Personnalisée ». |
| Câblage des portées | `DataScopeContext` + `DataScopeInterceptor` appliquent automatiquement les filtres de requête, définissent la propriété par défaut à l'insertion et valident lors des mises à jour/suppressions. |
| Activation par entité | Les entités implémentent `IUserScope` / `IDepartmentScope` / `IDataScope` ; les responsables de département sont automatiquement inclus dans la portée visible, et ses propres données restent toujours accessibles. |
| Multi-locataires | Une fois qu'une entité implémente `ITenantScope`, `TenantInterceptor` ajoute automatiquement les filtres de locataire aux requêtes et valide/renseigne l'identifiant de locataire lors des écritures ; EntityBuilder implémente automatiquement `ITenantScope` pour les classes métier contenant une colonne `TenantId`. |
| Détails | Voir `Doc/数据权限.md` et `Doc/权限管理.md` pour plus de détails. |

</details>

<details>
<summary><b>Configuration multi-bases de données</b> (4)</summary>

| Capacité | Caractéristiques clés |
| --- | --- |
| SQLite par défaut | SQLite est la base par défaut pour le développement (zéro configuration). |
| Paramètres de connexion | Au déploiement, configurez `XCode_{ConnName}` dans le fichier de configuration ou les variables d'environnement. |
| Identifiant de fournisseur | La chaîne de connexion doit inclure l'identifiant du fournisseur (par exemple : `provider=MySql;server=...;user=...;******;database=...;`). |
| Connexions multiples | Plusieurs noms de connexion (ConnName) peuvent coexister dans le même processus. |

</details>

### Exemples d'utilisation

#### Conditions dynamiques et pagination

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### Mise à jour de champs spécifiés (contourne le cache ; non recommandé en usage courant)

```csharp
UserInfo.Update(UserInfo._.UserName == "Marie Durand" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### Tri personnalisé et projection de colonnes

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### Index et méthodes générées

Ajoutez des index au modèle :

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

Après régénération, `FindByUserName`, les méthodes d'assistance pour conditions combinées / modèles Search apparaissent automatiquement.

Stratégie de cache d'entités : lorsque `Meta.Session.Count < 1000`, utilisez les recherches dans la collection en mémoire ; sinon, passez par la base de données ou le cache d'objets uniques.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### Exemple de partitionnement (sharding)

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // politique de nom de base de données personnalisable
    TablePolicy = "{0}_{1:yyyyMMdd}", // modèle de nom de table
    Step = TimeSpan.FromDays(1)
};
```

Tout le reste du code, comme Insert / Query, reste inchangé et est routé automatiquement vers la table de la date correspondante.

#### Exemples d'origine (conservés)

<details>
<summary><b>Exemples CRUD et requêtes complexes d'origine</b></summary>

##### Créer, lire, mettre à jour, supprimer

```csharp
var user = new UserInfo();
user.UserName = "Jean Dupont";
user.Password = "123456";
user.Age = 18;
user.Insert();
Console.WriteLine("Nouvel enregistrement inséré, ID utilisateur : " + user.Id);

var u = UserInfo.FindById(1);
u.UserName = "Jean Dupont";
u.Password = "123456";
u.Age = 19;
u.Update();

u = UserInfo.FindById(1);
Console.WriteLine($"ID utilisateur={u.Id}, âge mis à jour : {u.Age}");
```

##### Requête complexe

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Jean Dupont" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### Benchmarks

| Capacité | Métrique (environnement typique) | Remarques |
| ---- | ---------------- | ---- |
| Insertion sur une seule machine | jusqu'à ~890k TPS | tests combinés batch / cache + SQLite / disque RAM |
| Requêtes sur une seule machine | jusqu'à ~1,8 milliard de QPS | scénarios petites tables + cache d'entités / cache d'objets uniques |
| Volume de données par table | dizaines de milliards en production | stratégies de pagination + partitionnement |

> Les performances réelles dépendent du type de base de données / du matériel / de la stratégie de partitionnement / du taux de succès du cache.

### FAQ

- Pourquoi le premier Count est-il rapide ? `Meta.Count` utilise les index système ; SQLite peut d'abord prendre le maximum d'identité puis affiner en asynchrone.
- Au bout de combien de temps le cache est-il cohérent après une mise à jour ? Les écritures du processus courant sont reflétées immédiatement ; entre processus, attendez l'expiration du cache ou utilisez une stratégie d'invalidation active.
- Peut-on désactiver la migration automatique ? Définissez `Migration=Off` (globalement ou par table), ou utilisez ReadOnly/On/Full selon vos besoins.
- Requêtes complexes multi-tables ? Les requêtes multiples sur une seule table + l'association en mémoire sont recommandées (plus rapides avec des cache hits et une structure plus claire).

## Documentation

- [Navigation de la documentation XCode](Doc/XCode文档导航.md) : index complet des documents, regroupés par module
- [Manuel d'utilisation XCode](Doc/XCode使用手册.md) : parcours d'utilisation de bout en bout
- [Conception de l'architecture](Doc/架构设计.md) : couches, composants et décisions de conception clés
- [Localisation multilingue](Doc/多语言本地化.md) : modèle de messages, tables de langues et substitutions à l'exécution
- Documentation en ligne : https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md) : historique des versions

## Contribuer

### Compilation et tests

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- Ajoutez des cas de test sous `XUnitTest.XCode` ; les suggestions liées aux performances doivent inclure des benchmarks ou des explications.
- Respectez les conventions du dépôt (nommage fort, multi-TFM, commentaires XML, compilation conditionnelle).
- Toute modification de l'API publique nécessite une stratégie de migration (Obsolete → suppression).

### Publication

Poussez un tag préfixé par `v` (par exemple `v2026.1018`) pour déclencher `.github/workflows/publish.yml`. Le workflow empaquette XCode, XCodeTool et les paquets de fournisseurs (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`) et les pousse vers NuGet.org et GitHub Packages.

### Retour d'information

- Les Issues / PR sont les bienvenues : optimisation des performances / nouveaux fournisseurs de bases de données / améliorations de la documentation.
- Avant de soumettre, assurez-vous que `dotnet build` et les tests unitaires concernés passent ; respectez les conventions du dépôt pour le style de code et les messages de commit.
- Signalez les bogues et suggestions via une [Issue](https://github.com/NewLifeX/NewLife.XCode/issues) ; les Stars et PR sont les bienvenues.

## Carte de l'écosystème

L'écosystème NewLife est organisé en couches selon les dépendances ; chaque projet est versionné et publié indépendamment. La carte ci-dessous est reprise à l'identique dans tous les dépôts NewLife ; chaque projet renvoie à son dépôt de code et au paquet NuGet correspondant.

| Projet | Rôle | Téléchargements |
| --- | --- | --- |
| **Fondation** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Bibliothèque centrale de l'écosystème NewLife : fournit de manière unifiée journalisation, configuration, cache, réseau, sérialisation, ordonnancement et traçage APM, avec de hautes performances et des allocations réduites. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Intergiciel de données .NET hautes performances : compatible avec des dizaines de bases de données, il gère des tables uniques de dizaines de milliards de lignes grâce à ses caches multiniveaux, à son partitionnement automatique des tables et des bases et à ses requêtes fortement typées. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Bibliothèque de communication réseau .NET hautes performances : prend en charge les protocoles TCP/UDP et SRMP, avec des mesures sur une seule machine de 1,77 million de paquets par seconde (pps) et de 4 millions de connexions persistantes. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Framework unifié de communication à distance pour .NET : transporte RPC, diffusion en flux continu, transmission de commandes aux appareils et mises à jour automatiques via SRMP, HTTP et WebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Framework de services multiplateforme pour applications .NET de longue durée : installe un programme comme service système et gère de manière unifiée son démarrage, son arrêt, sa supervision, son redémarrage et sa récupération automatique. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Collection de modèles dotnet new pour les projets NewLife : couvre les back-offices d'administration, WebApi, la couche de données, les tâches en arrière-plan, les démons système et les services réseau. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Stockage de données et messagerie** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Client Redis .NET hautes performances : latence de l'ordre de la microseconde, pool de connexions et files de messages intégrés ; compatible avec les services Redis d'Alibaba Cloud, de Tencent Cloud et de Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Client RocketMQ .NET entièrement managé : prend en charge les protocoles Remoting et gRPC, sans aucune dépendance tierce, et est compatible avec Apache RocketMQ ainsi qu'avec plusieurs services de messagerie cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Implémentation du protocole MQTT sans dépendance tierce : le même paquet fournit client et broker, couvre les versions 3.1 à 5.0 et intègre clustering, pontage et moteur de règles. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Base de données hybride en C# pur : fonctionne en mode embarqué ou en réseau ; un même moteur réunit données relationnelles, séries temporelles, files de messages et stockage clé-valeur, et la copie du dossier suffit pour la sauvegarde et la migration. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Pilote ADO.NET MySQL en C# pur et sans dépendance tierce : les écritures groupées en pipeline et l'asynchronisme de bout en bout améliorent le débit ; compatible avec XCode et EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Pilote ADO.NET TDengine en C# pur : choisit automatiquement REST, WebSocket ou RPC natif selon l'adresse ; les deux premiers ne nécessitent aucune bibliothèque native locale. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Pilote ADO.NET en C# pur et sans dépendance tierce : un seul paquet compatible avec PrestoDB et Trino, adapté en priorité à XCode et prenant en charge EF Core/EF6 en lecture seule. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web et systèmes distribués** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Infrastructure de développement rapide de back-offices pour .NET : il suffit de définir une entité pour obtenir un back-office doté de permissions utilisateurs et d'une API standard, avec SSO, serveur OAuth et gestion multi-locataires intégrés. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Habillage front-end Vue 3 + Element Plus pour Cube : une fois les contrôleurs et les métadonnées de champs définis côté backend, les pages CRUD sont directement utilisables ; prend en charge les surcharges locales et l'assemblage en micro-frontends. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Habillage front-end React 19 + Ant Design 6 pour Cube : génère listes et formulaires à partir des métadonnées de champs du backend ; associé à NewLife.Cube, il suffit d'ajouter les paquets pour obtenir un back-office complet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Réunit en une seule plateforme l'enregistrement et la découverte de services, la configuration, la supervision, la publication et la passerelle pour applications distribuées ; deux lignes de code dans l'application et un agent installé sur chaque nœud suffisent pour l'intégrer. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Plateforme de planification de tâches distribuées et de calcul de données en temps réel, 100 % .NET : découpe les tâches volumineuses en partitions parallèles et réessaie automatiquement en cas d'échec ; côté métier, il suffit d'écrire un seul Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **IA, interfaces et vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Bibliothèque de base d'IA open source pour .NET : l'interface unifiée IChatClient connecte 47 fournisseurs de modèles et fournit appels de fonctions, MCP, multimodalité et capacités multi-agents. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Système de chat Web standard open source et passerelle d'IA basés sur NewLife.AI : ils gèrent les dialogues multi-modèles ainsi que les compétences et la consommation, et peuvent être déployés de façon autonome ou intégrés à ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Bibliothèque fondamentale d'imagerie .NET entièrement managée : encodage et décodage de nombreux formats, traitement des pixels et rendu 2D sans composants graphiques système ; prend en charge NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Framework d'interface multiplateforme pour les HMI industriels, les tableaux de bord de supervision et la bureautique souveraine : entièrement managé, il fournit un arbre d'interface, la disposition, les styles et le routage des entrées, en privilégiant les ponts natifs et en se rabattant sur son propre rendu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Bibliothèque de compréhension visuelle pour .NET : convertit les pixels en résultats de texte, de codes-barres, d'objets et de visages, consultables et exploitables pour la décision, avec des moteurs de reconnaissance interchangeables. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Bibliothèque d'apprentissage automatique pour .NET dédiée aux données tabulaires et aux flux : transforme une table métier en modèle déployable en quatre étapes (extraction, entraînement, sauvegarde et prédiction) et réutilise des modèles entraînés ailleurs grâce à ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Industrie et IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Bibliothèque standard pour l'IoT : définit des interfaces de pilotes, un modèle d'appareils et des contrats de transport unifiés, découple les plateformes IoT des pilotes matériels et fournit des pilotes génériques pour le port série, TCP, HTTP, etc. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Bibliothèque du protocole Modbus pour les environnements industriels : rôles maître et esclave, 19 codes de fonction et transports TCP/UDP/RTU/ASCII pris en charge, avec fusion des adresses contiguës pour des acquisitions par lots. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Bibliothèque du protocole Siemens S7 : accès entièrement managé aux séries S7-200 à S7-1500, lecture et écriture des blocs DB et des zones d'entrées/sorties, simulateur d'automate programmable (PLC) intégré et utilisation possible comme pilote IoT standard. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Bibliothèque de protocoles pour les automates programmables Omron : FINS/TCP, FINS/UDP et HostLink couvrent les modèles Ethernet et série ; lecture et écriture des zones mémoire et supervision des équipements sans aucune dépendance tierce. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Bibliothèque de communication pour les automates programmables Mitsubishi : FxLinks en série et trames Ethernet MC et SLMP couvrent les séries FX, Q, iQ-R, etc. ; entièrement managée et sans dépendance à une bibliothèque à licence commerciale. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Pilote de communication pour automates programmables Schneider : s'appuie sur Modbus TCP pour interpréter les adresses natives %MW, %M, %I, %QW, etc. ; la lecture et l'écriture par tags ainsi que la conversion automatique des types masquent les détails du protocole. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Pilotes pour les protocoles OPC UA et OPC DA : unifient les deux types de serveurs OPC derrière une interface de lecture et d'écriture de points IoT, avec un code de qualité et un horodatage dans les résultats ; destinés au contrôle des procédés et à la collecte dans l'industrie manufacturière. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Pile de protocoles BACnet/IP pour l'automatisation des bâtiments : implémentation entièrement managée de la découverte d'équipements, de la lecture et de l'écriture de propriétés, de l'abonnement aux changements de valeur (COV) et du traitement des alarmes ; rôles client et serveur disponibles, utilisable comme pilote de plateforme IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Pile LoRaWAN complète, du serveur réseau au serveur applicatif : implémentée en C# pur, elle se connecte aux passerelles Semtech et assure l'activation OTAA/ABP, l'ordonnancement descendant de classe A/C et la persistance des données. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Plateforme IoT légère et passerelle de périphérie : collecte les données des équipements côté sud via les pilotes NewLife.IoT, les remonte et envoie les commandes côté nord via HTTP/MQTT ; peut servir de base à une plateforme personnalisée. | — |
| **Télématique embarquée** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Chaîne complète de localisation et de supervision de véhicules JT/T 808 : couvre les trois versions 2011/2013/2019 du protocole et plus de 70 corps de messages, avec passerelle TCP, administration Web et services de consommation des messages. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protocole d'interconnexion des plateformes JT/T 809 : fournit les rôles client et serveur pour les plateformes de supervision des transports de niveaux supérieur et inférieur, avec chiffrement des liaisons et prise en charge des messages métier des versions 2011, 2013 et 2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protocole de vidéo embarquée JT/T 1078 : analyse les flux RTP et les réencapsule en FLV/fMP4 ; fournit l'accès TCP/UDP, la diffusion en direct via HTTP/WebSocket et la lecture des enregistrements vidéo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Composants métier** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Bibliothèque open source de documents bureautiques pour .NET : lit et écrit de manière unifiée les formats Excel, Word, PPT, PDF, etc., sans aucune dépendance externe ; fournit à l'édition assistée par IA des instantanés de structure et des correctifs par points d'ancrage. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Bibliothèque de traitement audio multiplateforme pour .NET : privilégie une implémentation entièrement managée pour l'encodage et le décodage, le DSP, le prétraitement vocal, ainsi que la lecture et l'écriture de conteneurs ; la chaîne de signal est librement composable. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Bibliothèque vidéo .NET pour la surveillance IoT et la diffusion multimédia en temps réel : organise l'encodage et le décodage, les conteneurs et la diffusion de flux via une API au niveau des images ; couvre des scénarios vidéo comme ONVIF, GB/T 28181, etc. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | L'interface IMap unifie les services géographiques Baidu, AMap, Tencent, Tianditu, etc., avec conversion des coordonnées et disjoncteur multi-clés intégrés ; changer de fournisseur ne nécessite aucune modification du code métier. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Base de localisation d'adresses IPv4 côté serveur : la recherche dichotomique hors ligne sur un fichier mappé en mémoire évite de charger toute la table ; recherche en ligne optionnelle avec cache et mise à jour automatique du fichier de données. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Bibliothèque hors ligne des jours fériés chinois pour le suivi des présences, la planification des équipes et la facturation : intègre les congés et les jours de compensation des années écoulées, peut calculer les années futures et inclut le calendrier lunaire ainsi que les vingt-quatre termes solaires. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Outils et produits** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Boîte à outils hors ligne multiplateforme pour les développeurs et les équipes d'exploitation : génération de code, débogage des réseaux et des équipements industriels, chiffrement et déchiffrement, expressions régulières et traitement de texte, entre autres. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Bibliothèque de contrôle de l'ordre d'exécution des tests xUnit : permet de suivre l'ordre du code source ou de définir une priorité avec l'attribut TestOrder, afin que les tests qui dépendent les uns des autres s'exécutent dans l'ordre prévu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Hôte de serveurs proxy : héberge dans un seul processus la redirection de ports NAT ainsi que les proxies HTTP direct et inverse ; installable comme service système, avec rechargement à chaud de la configuration et prise en charge de NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Plateforme Git auto-hébergée prête à l'emploi : dépôts publics et privés, permissions à deux niveaux (équipe et individu), navigation dans le code, revue Blame et audit des opérations intégrés. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Programme d'installation du runtime .NET capable de démarrer depuis un hôte plus ancien : choisit automatiquement la version LTS ou STS adaptée au système et l'installe en mode silencieux, y compris sur les anciennes versions de Windows et sous Linux. | — |

> Les badges correspondent au paquet NuGet principal de chaque projet ; pour OPC, les deux paquets UA et DA sont affichés côte à côte. Les autres paquets de thèmes, d'extensions et satellites sont répertoriés sur leurs pages NuGet. Les autres composants absents du tableau (extensions Office, pilotes de protocoles, habillages, etc.) sont disponibles dans l'[organisation NewLifeX](https://github.com/NewLifeX) et sur [newlifex.com](https://newlifex.com).

## Équipe

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

NewLife a été fondée en 2002. Depuis plus de vingt ans, l'équipe se consacre à l'écosystème technologique .NET, à l'IoT et à l'IA, et pilote près d'une centaine de projets open source, dont 48 projets principaux recensés dans la carte de l'écosystème. Sa devise : « l'apprentissage ne connaît pas l'ancienneté ; celui qui maîtrise devient maître ».

Les projets open source couvrent l'énergie, la logistique et la livraison express, la santé, l'électronique automobile, le contrôle industriel, l'éducation, le commerce électronique transfrontalier, la gestion d'entreprise, l'Internet, le big data et l'informatique souveraine, entre autres secteurs. Ils fournissent à ces industries des solutions matérielles et logicielles intégrées.

Les composants open source cumulent <!--nuget-total:start-->6.97M<!--nuget-total:end--> téléchargements sur NuGet (ensemble de l'écosystème, chiffres arrêtés en 2026-12).

Site web : https://newlifex.com · Organisation open source : https://github.com/NewLifeX · NuGet : https://www.nuget.org/profiles/newlife

<details>
<summary>Compte officiel WeChat : 智能大石头 (scannez pour suivre)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licence

MIT, entièrement ouvert. L'utilisation commerciale / la modification / la redistribution sont autorisées (vous pouvez remplacer « NewLife » par la marque de votre entreprise pour des déploiements privés). Le certificat de nom fort `newlife.snk` est intégré.

> Si ce projet vous aide, merci de lui donner une Star, de le partager avec votre équipe ou d'envoyer des suggestions d'amélioration via Issue/PR.
