# NewLife.XCode - Middleware de dados / Super ORM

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> ⚠️ Esta tradução pode ficar desatualizada, inclusive em sua estrutura; a versão autorizada é o [README em inglês](README.md).

**NewLife.XCode** é um middleware de dados .NET de alto desempenho, focado em "CRUD + desempenho extremo + dados massivos". Inclui cache em múltiplos níveis, modelagem/migração automática, sharding, consultas fortemente tipadas e migração entre bancos de dados. Suporta MySQL / SQLite / SqlServer / Oracle / PostgreSQL / TDengine / InfluxDB / OpenTSDB / IoTDB / Prometheus / DaMeng / KingBase / HighGo / DB2 / ClickHouse / DuckDB / MongoDB / Hana (SAP HANA) / IRIS (InterSystems) / VastBase / Network / NovaDb / SonnetDB / Presto / Trino / Firebird / Snowflake / Vertica / SAP ASE / Teradata / YashanDB / MonetDB / Google Cloud Spanner e muito mais. Implantações em produção alcançam dezenas de bilhões de linhas por tabela, e a taxa de transferência de consultas pode chegar a bilhões de QPS (com estratégias de cache).

Documentação: https://newlifex.com/xcode   Grupos QQ da comunidade: 1600800 / 1600838

**Conteúdo**: [Início rápido](#início-rápido) · [Por que XCode](#por-que-xcode) · [Principais recursos](#principais-recursos) · [Mapa do ecossistema](#mapa-do-ecossistema) · [Documentação](#documentação) · [Como contribuir](#como-contribuir) · [Equipe](#equipe) · [Licença](#licença)

## Bancos de dados suportados

O XCode acessa cada banco de dados por meio de um pacote de driver ADO.NET separado. Instale o pacote correspondente ao seu banco de dados; quando o driver estiver ausente, a mensagem de erro também indica o pacote a adicionar. Atualmente são suportados **33 provedores de protocolo de comunicação** (relacionais, embarcados, séries temporais, colunares, documentais, consulta federada e data warehouses na nuvem), cobrindo **55 bancos de dados** no total: 33 provedores dedicados mais **22 bancos de dados compatíveis com protocolo** que reutilizam o provedor MySQL, PostgreSQL ou Prometheus.

| Banco de dados | Provedor | Pacote NuGet do driver | Tipo |
| --- | --- | --- | --- |
| SQL Server | `SqlServer` | `System.Data.SqlClient` | Relacional |
| MySQL / MariaDB | `MySql` | `NewLife.MySql` | Relacional |
| PostgreSQL | `PostgreSQL` | `Npgsql` | Relacional |
| Oracle | `Oracle` | `Oracle.ManagedDataAccess.Core` | Relacional |
| SQLite | `SQLite` | `Microsoft.Data.Sqlite` | Incorporado |
| Firebird | `Firebird` | `FirebirdSql.Data.FirebirdClient` | Relacional |
| DB2 | `DB2` | `IBM.Data.DB2.Core` | Relacional |
| SAP ASE (Sybase) | `Ase` | `AdoNetCore.AseClient` | Relacional |
| DaMeng | `DaMeng` | `dmdbms.DmProvider` | Relacional |
| Kingbase | `KingBase` | `Kdbndp` | Relacional |
| HighGo | `HighGo` | `Nhgdb` | Relacional |
| VastBase | `VastBase` | `Npgsql` | Relacional |
| YashanDB | `YashanDB` | `Yashandb.Data.YashandbClient` | Relacional |
| Hana | `Hana` | `Sap.Data.Hana` | Em memória |
| IRIS | `IRIS` | `InterSystems.Data.IRISClient` | Multimodelo |
| ClickHouse | `ClickHouse` | `ClickHouse.Client` | Colunar |
| Vertica | `Vertica` | `Vertica.Data` | Colunar |
| MonetDB | `MonetDB` | `MonetDb.Mapi` | Colunar |
| DuckDB | `DuckDB` | `DuckDB.NET.Data` | OLAP incorporado |
| Snowflake | `Snowflake` | `Snowflake.Data` | Data warehouse em nuvem |
| Teradata | `Teradata` | `Teradata.Client.Provider` | Data warehouse em nuvem |
| Google Cloud Spanner | `Spanner` | `Google.Cloud.Spanner.Data` | Nuvem |
| TDengine | `TDengine` | NewLife.TDengine | Séries temporais |
| InfluxDB | `InfluxDB` | Integrado | Séries temporais |
| OpenTSDB | `OpenTSDB` | Integrado | Séries temporais |
| IoTDB | `IoTDB` | Integrado | Séries temporais |
| Prometheus | `Prometheus` | Integrado | Séries temporais |
| MongoDB | `MongoDB` | `MongoDB.Driver` | Documento |
| Presto | `Presto` | `NewLife.Presto` | Federado |
| Trino | `Trino` | `NewLife.Presto` | Federado |
| NovaDb | `NovaDb` | `NewLife.NovaDb` | Incorporado / rede |
| SonnetDB | `SonnetDB` | `SonnetDB` | Incorporado / remoto |
| Network | `Network` | Integrado | Virtual |

Bancos de dados compatíveis com protocolo não precisam de um novo provedor; o nome do provedor na cadeia de conexão seleciona o alias integrado:

| Banco de dados | Provedor reutilizado | Alias do provedor na conexão |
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

O mesmo catálogo está disponível em tempo de execução por meio de `DatabaseProducts.All`; `DatabaseProducts.ProtocolCount` e `DatabaseProducts.Count` retornam os dois totais. Os provedores Access e SqlCe são mantidos, mas estão desabilitados.

## Início rápido

### Instalação

Referência NuGet (qualquer projeto):

```
dotnet add package NewLife.XCode
```

Ou use o modelo de scaffolding:

```
dotnet new install NewLife.Templates
dotnet new xcode --name Demo.Data
cd Demo.Data
dotnet build
```

> O certificado de nome forte é incorporado (newlife.snk); você pode recompilar para um framework corporativo privado.

### Definir o modelo (db.xml)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Tables Version="1.0" Output="MyEntity" NameSpace="Model" BaseClass="Entity" ConnName="DB">
  <Table Name="UserInfo" Description="Informações do usuário">
    <Columns>
      <Column Name="Id" DataType="Int32" Identity="True" PrimaryKey="True" Description="Id do membro" />
      <Column Name="UserName" DataType="String" Nullable="False" Description="Nome do membro" />
      <Column Name="Password" DataType="String" Nullable="False" Description="Senha do membro" />
      <Column Name="Age" DataType="Int32" Description="Idade do membro" />
    </Columns>
  </Table>
</Tables>
```

### Gerar as classes de entidade

- Baixe o xcodetool.exe no diretório e clique duas vezes nele, ou execute: `dotnet tool install xcodetool -g --prerelease` → `xcode db.xml`.
- Gera: 用户信息.cs (classe de dados, sobrescrita) + 用户信息.Biz.cs (classe de negócios, não sobrescrita).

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

> Ao usar caches: menos de 1000 entidades → cache de tabela inteira; caso contrário, use consultas normais / cache de objeto único.

## Por que XCode

- **Original e próprio**: totalmente desenvolvido na China, sem componentes de terceiros, com controle próprio e respaldo de manutenção de longo prazo.
- **Simplicidade**: 90% dos cenários de negócio precisam apenas de operações de entidade de tabela única, sem SQL escrito à mão.
- **Compatível com Dapper**: executa consultas SQL arbitrárias e as mapeia para qualquer modelo de entidade; totalmente compatível com o uso de Dapper, acrescentando cache, separação leitura/escrita e rastreamento.
- **Desempenho extremo**: cache em múltiplos níveis no caminho crítico + otimização em lote + junções em memória; a velocidade de consulta pode ser muito superior ao SQL bruto.
- **Dados massivos**: estratégias nativas de paginação e sharding; projetos em produção alcançam dezenas de bilhões de linhas por tabela; algoritmos de paginação adaptados a vários bancos de dados.
- **Estável e maduro**: mais de 20 anos de evolução e ampla validação em produção; mantém compatibilidade com versões antigas do .NET Framework (a partir de net45).
- **Migração automática**: modelo/entidade é o esquema; novos campos são sincronizados automaticamente na implantação, sem scripts SQL extras.
- **Evolução distribuída**: estratégias nativas de sharding por tabela / tempo / chave primária para divisão e expansão suaves.
- **Plugável**: abstração DAL + provedores separados; adaptadores de banco de dados personalizados são suportados.

## Principais recursos

<details>
<summary><b>Modelagem e geração de código</b> (5)</summary>

| Recurso | Características principais |
| --- | --- |
| Modelo XML (Tables/Columns/Indexes) | O modelo é a única fonte de verdade; os atributos cobrem índices, restrições exclusivas, valores padrão, descrições e propriedades estendidas. |
| Gerador de código | `xcodetool` (ferramenta global / exe) ou o template T4 do VS transforma o modelo XML em classes de entidade. |
| Classe de dados (`.cs`) | Sobrescrita a cada geração; contém os campos e as consultas básicas. |
| Classe de negócios (`.Biz.cs`) | Não é sobrescrita após a primeira geração; coloque a lógica personalizada aqui. |
| Métodos gerados automaticamente | Índices e colunas geram automaticamente métodos auxiliares `FindByXxx` / `Search` e templates. |

</details>

<details>
<summary><b>Runtime de entidades e DAL</b> (7)</summary>

| Componente | Responsabilidade |
| --- | --- |
| `IEntity` / `Entity` | Modelo de domínio rico que encapsula campos, validação e ciclo de vida. |
| `IEntityOperate` | Ponto de entrada estático de operações (Find / FindAll / Query etc.). |
| `EntityFactory` | Fábrica de cache de metadados de entidades. |
| `EntitySession` (`Meta.Session`) | Contexto de uma entidade em uma conexão/tabela específica, com cache/estatísticas no nível da sessão. |
| `Meta` | Contexto estático da entidade (esquema da tabela, campos, caches, política de sharding etc.). |
| `DAL` / `IDatabase` / `IDbSession` | Acesso unificado ao banco de dados e operações de metadados. |
| `CheckTables()` | Verifica e sincroniza o esquema na inicialização/primeiro acesso, de forma assíncrona ou síncrona conforme necessário. |

</details>

<details>
<summary><b>DSL de consulta</b> (8)</summary>

| Capacidade | Características principais |
| --- | --- |
| LINQ `IQueryable<T>` (v12.0) | `Entity<T>.Query` retorna `IQueryable<T>`, com suporte a operações LINQ padrão como `Where/OrderBy/Skip/Take/Count/First/ToList`. |
| Consultas fluentes `DAL.Select<T>()` (v12.1) | `DAL.Select<T>()` retorna `IQueryable<T>` vinculado à conexão atual, com suporte a chamadas fluentes totalmente encadeadas `WhereIf/Where/OrderBy/Skip/Take/Page/Count/FirstOrDefault/ToList`. |
| Propriedades de navegação (v12.1) | A Fluent API `HasOne`/`HasMany` configura relacionamentos de navegação; `Include` constrói caminhos e carrega em lote; `SelectBuilder` suporta JOINs entre relacionamentos de navegação. |
| Condições inline `WhereIf` | `Query.WhereIf(condition, predicate)` e `FindAllWhereIf` permitem filtragem dinâmica. |
| `WhereExpression` | Composição encadeável de expressões com `&` / `\|` / `Contains` / `Between` / `Like`. |
| `Find` / `FindAll` / `Query` / `PageFindAll` | Pontos de entrada de consulta, com paginação integrada em `PageFindAll`. |
| `Pager` / `PageParameter` | Transporta paginação, ordenação, estatísticas de `TotalCount` e extensões de escopo de dados. |
| Funções de janela (v12.0) | `SelectBuilder.Window` + `WindowFunction` com suporte a ROW_NUMBER/RANK/DENSE_RANK e funções de janela agregadas. |

</details>

<details>
<summary><b>Sistema de cache em múltiplos níveis</b> (6)</summary>

Projetado para cargas com muitas leituras e poucas gravações:

| Cache | Características principais |
| --- | --- |
| `Meta.Count` | Cache rápido de contagem de linhas (usa índices do sistema quando >1000; SQLite usa Max(identity) mais compensação assíncrona exata). |
| `EntityCache` (`Meta.Cache.Entities`) | Cache de tabela inteira (recomendado para tabelas pequenas com <1000 linhas; proibido acima de 10000 linhas). |
| `SingleCache` (`Meta.SingleCache[key]`) | Cache de objeto único em nível de dicionário por chave primária/alternativa; adequado para consultas pontuais frequentes, como usuários. |
| Política de expiração | 60s por padrão. Leituras expiradas retornam dados obsoletos imediatamente + atualização assíncrona. Gravações invalidam/atualizam os caches imediatamente. |
| Consciência transacional | Dentro de uma transação, as modificações se acumulam; os caches são limpos ou revertidos uniformemente após commit/rollback. |
| Cache de segundo nível (v12.0) | `CacheInvalidator.Provider` injeta Redis e coordena a invalidação de cache de entidades entre processos por meio de um mecanismo de versão. |

</details>

<details>
<summary><b>Engenharia reversa e migração</b> (3)</summary>

| Capacidade | Características principais |
| --- | --- |
| Engenharia reversa de esquema | Cria/modifica esquemas de tabelas e índices a partir das entidades, em sentido inverso, mantendo-os consistentes automaticamente. |
| Política de migração por entidade | Configuração `Migration` no nível da tabela (atributo `Table` do modelo / `[BindTable]` / substituição na inicialização por `TableItem`) controla a estratégia de engenharia reversa por entidade (Off / ReadOnly / On / Full). |
| Extração de modelo e migração entre bancos | Suporta extração de modelo de qualquer banco de dados + migração de dados entre bancos (com a ferramenta complementar DataMigration). |

</details>

<details>
<summary><b>Sharding (ShardPolicy)</b> (3)</summary>

| Capacidade | Características principais |
| --- | --- |
| Abstração `ShardPolicy` | Exemplo `TimeShardPolicy`: nome de tabela Table_yyyyMMdd por data. |
| Roteamento transparente | O código de negócio continua chamando Find / Insert / Update e não se preocupa com o nome real da tabela. |
| Estratégias personalizadas | Estratégias personalizáveis de hash de chave primária / tempo / intervalo. |

</details>

<details>
<summary><b>Transações e consistência de cache</b> (3)</summary>

| Cenário | Características principais |
| --- | --- |
| Gravações fora de transação | As gravações expiram imediatamente os caches relacionados e os reconstroem de forma assíncrona, enquanto tentam atualizar diretamente os objetos em memória para consistência de leitura/gravação. |
| Commit | Dentro de uma transação, os caches de tabela inteira não são limpos; apenas os objetos atingidos são alterados localmente; após o commit eles são limpos ou atualizados uniformemente. |
| Rollback | No rollback, as alterações feitas dentro da transação são revertidas. |

</details>

<details>
<summary><b>Otimizações de desempenho</b> (6)</summary>

| Técnica | Características principais |
| --- | --- |
| Cache em múltiplos níveis | Mantém consultas quentes fora do banco de dados. |
| Gravações em lote | Mescla operações de vários campos e vários registros (otimização interna). |
| Algoritmos de paginação | Escolhe a estratégia ideal por banco de dados/versão. |
| Preguiçoso/assíncrono | Contagens de linhas, verificações de modelo e atualizações de cache podem rodar de forma assíncrona. |
| Cache de reflexão / aceleração por delegate | Pré-aquece os acessadores de propriedades das entidades. |
| Associação em memória | Armazena primeiro a tabela principal e depois faz "pseudo joins" em memória. |

</details>

<details>
<summary><b>Escopo de dados e multi-inquilino</b> (5)</summary>

| Capacidade | Características principais |
| --- | --- |
| Escopo de dados | Controle de acesso a dados em nível de linha com suporte a cinco escopos: "Todos / Departamento e subdepartamentos / Departamento / Apenas o próprio / Personalizado". |
| Integração do escopo | `DataScopeContext` + `DataScopeInterceptor` aplicam automaticamente filtros de consulta, propriedade padrão na inserção e validação na atualização/exclusão. |
| Adesão por entidade | As entidades implementam `IUserScope` / `IDepartmentScope` / `IDataScope`; gerentes de departamento são incluídos automaticamente no escopo visível, e os próprios dados são sempre acessíveis. |
| Multi-inquilino | Depois que uma entidade implementa `ITenantScope`, o `TenantInterceptor` adiciona automaticamente filtros de inquilino nas consultas e valida/preenche o identificador de inquilino nas gravações; o EntityBuilder implementa automaticamente `ITenantScope` para classes de negócio que contenham uma coluna `TenantId`. |
| Detalhes | Consulte `Doc/数据权限.md` e `Doc/权限管理.md` para detalhes. |

</details>

<details>
<summary><b>Configuração multi-banco de dados</b> (4)</summary>

| Capacidade | Características principais |
| --- | --- |
| SQLite por padrão | SQLite é o padrão para desenvolvimento (configuração zero). |
| Configurações de conexão | Na implantação, configure `XCode_{ConnName}` no arquivo de configuração ou em variáveis de ambiente. |
| Identificador do provedor | A cadeia de conexão deve incluir o identificador do provedor (por exemplo: `provider=MySql;server=...;user=...;******;database=...;`). |
| Múltiplas conexões | Vários nomes de conexão de banco (ConnName) podem ser usados juntos no mesmo processo. |

</details>

### Exemplos de uso

#### Condições dinâmicas e paginação

```csharp
public static IList<UserInfo> Search(String name, Int32 age, Pager p)
{
    var exp = new WhereExpression();
    if (!name.IsNullOrEmpty()) exp &= UserInfo._.UserName == name;
    if (age > 0) exp &= UserInfo._.Age == age;
    return UserInfo.FindAll(exp, p);
}
```

#### Atualização de campos específicos (ignora o cache; não recomendado para uso rotineiro)

```csharp
UserInfo.Update(UserInfo._.UserName == "Li Si" & UserInfo._.Age == 18, UserInfo._.Id == 1);
```

#### Ordenação personalizada e projeção de colunas

```csharp
var list = UserInfo.FindAll(UserInfo._.Age > 10, " Age DESC,Id ASC",
    string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 20);
```

#### Índices e métodos gerados

Adicione índices ao modelo:

```xml
<Indexes>
  <Index Columns="UserName" Unique="True" />
  <Index Columns="UserName,Age" />
</Indexes>
```

Após a regeneração, `FindByUserName`, métodos auxiliares de condição combinada / templates de Search aparecem automaticamente.

Estratégia de cache de entidade: quando `Meta.Session.Count < 1000`, use consultas na coleção em memória; caso contrário, vá ao banco de dados ou ao cache de objeto único.

```csharp
public static UserInfo FindByUserName(String userName)
{
    if (userName.IsNullOrEmpty()) return null;
    if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.UserName.EqualIgnoreCase(userName));
    return Find(_.UserName == userName);
}
```

#### Exemplo de sharding

```csharp
Meta.ShardPolicy = new TimeShardPolicy(nameof(UserInfo.Id), Meta.Factory)
{
    ConnPolicy = "{0}",           // política de nome de banco personalizável
    TablePolicy = "{0}_{1:yyyyMMdd}", // template de nome de tabela
    Step = TimeSpan.FromDays(1)
};
```

Todo o restante do código, como Insert / Query, permanece inalterado e é roteado automaticamente para a tabela da data correspondente.

#### Exemplos originais (mantidos)

<details>
<summary><b>Exemplos originais de CRUD e consultas complexas</b></summary>

##### Criar, ler, atualizar e excluir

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

##### Consulta complexa

```csharp
var list = UserInfo.FindAll(UserInfo._.UserName == "Zhang San" & UserInfo._.Age == 19, UserInfo._.UserName.Desc(), string.Join(",", UserInfo._.UserName, UserInfo._.Age), 0, 0);
```

</details>

### Benchmarks

| Capacidade | Métrica (ambiente típico) | Observações |
| ---- | ---------------- | ---- |
| Inserção em máquina única | até ~890 mil TPS | testes combinados de lote / cache + SQLite / disco RAM |
| Consulta em máquina única | até ~1,8 bilhão de QPS | cenários de tabelas pequenas + cache de entidade / cache de objeto único |
| Volume de dados por tabela | dezenas de bilhões em produção | estratégias de paginação + sharding |

> O desempenho real depende do tipo de banco de dados / hardware / estratégia de sharding / taxa de acerto do cache.

### FAQ

- Por que o primeiro Count é rápido? `Meta.Count` usa índices do sistema; o SQLite pode primeiro obter o máximo do identity e depois refinar de forma assíncrona.
- Quão rápido o cache fica consistente após uma atualização? Gravações no processo atual são refletidas imediatamente; entre processos, aguarde a expiração do cache ou use uma estratégia de invalidação ativa.
- É possível desativar a migração automática? Defina `Migration=Off` (globalmente ou por tabela), ou use ReadOnly/On/Full conforme necessário.
- Consultas complexas com várias tabelas? Recomenda-se várias consultas de tabela única + associação em memória (mais rápido com acertos de cache e estrutura mais clara).

## Documentação

- [Navegação da documentação do XCode](Doc/XCode文档导航.md): índice completo de documentos agrupado por módulo
- [Manual do usuário do XCode](Doc/XCode使用手册.md): passo a passo de uso de ponta a ponta
- [Arquitetura](Doc/架构设计.md): camadas, componentes e decisões de projeto fundamentais
- [Localização multilíngue](Doc/多语言本地化.md): modelo de mensagens, tabelas de idioma e substituições em tempo de execução
- Documentação online: https://newlifex.com/xcode
- [ChangeLog.md](ChangeLog.md): histórico de versões

## Como contribuir

### Compilar e testar

```
dotnet restore
dotnet build -c Release
dotnet test XUnitTest.XCode -c Release
```

- Adicione casos em `XUnitTest.XCode`; sugestões relacionadas a desempenho devem incluir benchmarks ou explicações.
- Siga as convenções do repositório (nome forte, múltiplos TFMs, comentários XML, compilação condicional).
- Alterações na API pública exigem uma estratégia de migração (Obsolete → remoção).

### Release

Envie uma tag com prefixo `v` (por exemplo `v2026.1018`) para acionar `.github/workflows/publish.yml`. O workflow empacota XCode, XCodeTool e os pacotes de provedores (`XCode.MySql`, `XCode.SQLite`, `XCode.SqlServer`, `XCode.Oracle`, `XCode.PostgreSQL`, `XCode.Presto`, `XCode.TDengine`, `XCode.DaMeng`, `XCode.DB2`, `XCode.KingBase`, `XCode.HighGo`) e os envia para NuGet.org e GitHub Packages.

### Feedback

- Issues / PRs são bem-vindos: otimização de desempenho / novos provedores de banco de dados / melhorias na documentação.
- Antes de enviar, certifique-se de que `dotnet build` e os testes unitários relevantes passam; siga as convenções do repositório para estilo de código e mensagens de commit.
- Relate bugs e sugestões via [Issue](https://github.com/NewLifeX/NewLife.XCode/issues); Stars e PRs são bem-vindos.

## Mapa do ecossistema

O ecossistema NewLife organiza-se em camadas por dependências, com versões e lançamentos independentes para cada projeto. O mapa seguinte é idêntico, palavra por palavra, em todos os repositórios NewLife; cada projeto apresenta ligações para o seu repositório de código e para o pacote NuGet correspondente.

| Projeto | O que faz | Transferências |
| --- | --- | --- |
| **Base fundamental** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | A biblioteca central do ecossistema NewLife: reúne, de forma unificada, registo de eventos, configuração, cache, rede, serialização, agendamento e rastreio APM, com elevado desempenho e baixa alocação. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware de dados .NET de elevado desempenho: usa cache multinível, fragmentação automática de tabelas e bases de dados e consultas fortemente tipadas para suportar tabelas individuais de dezenas de mil milhões de linhas, com compatibilidade com dezenas de motores de bases de dados. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Biblioteca de comunicações de rede .NET de elevado desempenho, com suporte para TCP/UDP e SRMP; medições numa única máquina registam 1,77 milhões de pps e 4 milhões de ligações persistentes. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Framework unificado de comunicação remota para .NET: suporta RPC, envio de dados em fluxo, envio de comandos para dispositivos e atualizações automáticas através de SRMP, HTTP e WebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Framework de serviços multiplataforma para aplicações .NET de longa duração: instala o programa como serviço do sistema e gere de forma unificada o arranque, a paragem, a monitorização, o reinício e a autorrecuperação. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Conjunto de modelos `dotnet new` para projetos NewLife: abrange painéis de administração, WebApi, camada de dados, tarefas em segundo plano, daemons do sistema e serviços de rede. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Armazenamento de dados e mensagens** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Cliente Redis para .NET de elevado desempenho: latência na ordem dos microssegundos, pool de ligações e filas de mensagens integrados, com adaptação ao Redis da Alibaba Cloud, Tencent Cloud e Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Cliente RocketMQ .NET totalmente gerido: suporta Remoting e gRPC, não tem dependências de terceiros e é compatível com o Apache RocketMQ e com vários serviços de filas de mensagens na nuvem. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Implementação do protocolo MQTT sem dependências de terceiros: o mesmo pacote fornece cliente e broker, abrange as versões 3.1 a 5.0 e inclui clusters, bridge e motor de regras. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Base de dados híbrida em C# puro: funciona em modo incorporado ou em rede e combina num único motor armazenamento relacional, séries temporais, filas de mensagens e chave-valor; basta copiar a pasta para criar cópias de segurança e migrar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Driver ADO.NET MySQL em C# puro, sem dependências de terceiros: melhora o débito com escritas em lote canalizadas e assincronismo de ponta a ponta, e suporta XCode e EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Driver ADO.NET TDengine em C# puro: seleciona automaticamente REST, WebSocket ou RPC nativo conforme o endereço; os dois primeiros dispensam bibliotecas dinâmicas locais. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Driver ADO.NET em C# puro e sem dependências de terceiros: um único pacote é compatível com PrestoDB e Trino, dá prioridade à adaptação ao XCode e suporta EF Core/EF6 em modo apenas de leitura. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web e distribuído** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Infraestrutura de desenvolvimento rápido de back office para .NET: ao definir uma entidade, obtém-se um painel de administração com permissões de utilizador e API normalizada, com SSO, servidor OAuth e suporte multi-inquilino integrados. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Tema de front-end Vue 3 + Element Plus para o Cube: depois de definir os controladores e os metadados dos campos no back end, obtêm-se páginas CRUD prontas a usar, com suporte para sobreposições parciais e montagem em micro frontends. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Tema de front-end React 19 + Ant Design 6 para o Cube: gera listas e formulários a partir dos metadados dos campos do back end; em conjunto com o NewLife.Cube, basta referenciar o pacote para obter um painel de administração completo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Plataforma única para registo e descoberta de serviços, configuração, monitorização, publicação e gateway de aplicações distribuídas: basta acrescentar duas linhas de código à aplicação e instalar um agente em cada nó para ficar integrada. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Plataforma distribuída de agendamento de tarefas e processamento de dados em tempo real, totalmente em .NET: divide grandes tarefas em partições paralelas e repete automaticamente as tentativas falhadas; do lado do negócio, basta escrever um Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **IA, interfaces e visão** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Biblioteca de base de IA de código aberto para .NET: integra 47 fornecedores de serviços de modelos através da interface unificada IChatClient e oferece chamadas a funções, MCP, multimodalidade e capacidades multiagente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Conjunto de código aberto formado por um sistema padrão de conversação Web e um gateway de IA baseados no NewLife.AI: oferece conversas com vários modelos, gestão de competências e de consumo, e pode ser implementado de forma autónoma ou incorporado no ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Biblioteca de base de imagens para .NET, totalmente gerida: realiza codificação e descodificação de vários formatos, processamento de píxeis e renderização 2D sem necessidade de componentes gráficos do sistema, com suporte para NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Framework de interface multiplataforma para HMI de controlo industrial, painéis de monitorização e aplicações de escritório assentes em tecnologias de informação nacionais: oferece, em modo totalmente gerido, árvore de interface, layout, estilos e encaminhamento de entrada, com pontes nativas como primeira opção e desenho próprio como alternativa. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Biblioteca de compreensão visual para .NET: transforma píxeis em texto, códigos de barras, objetos e rostos pesquisáveis e úteis para a tomada de decisões, com motores de reconhecimento substituíveis. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Biblioteca de aprendizagem automática para .NET dedicada a dados tabulares e em fluxo: em quatro passos — obter os dados, treinar, guardar e prever — transforma tabelas de negócio em modelos prontos a implementar, e reaproveita resultados de treino externos através do ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Indústria e Internet das Coisas** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Biblioteca padrão da Internet das Coisas: define interfaces de driver, modelos de dispositivos (thing models) e contratos de transporte uniformes, desacopla as plataformas IoT dos drivers de hardware e fornece drivers genéricos para porta série, TCP, HTTP e outros meios. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Biblioteca do protocolo industrial Modbus: disponibiliza mestre e escravo, abrange 19 códigos de função e os transportes TCP/UDP/RTU/ASCII e suporta aquisição em lote com agregação de endereços contíguos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Biblioteca do protocolo Siemens S7: acede de forma totalmente gerida às séries S7-200 a S7-1500 e a outras, permite ler e escrever nas áreas DB e de entradas/saídas, inclui um simulador de PLC e pode ser utilizada como driver normalizado de IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Biblioteca de protocolos para PLC Omron: abrange modelos com ligação em rede e por porta série através de FINS/TCP, FINS/UDP e HostLink, e realiza leitura e escrita de áreas de memória e monitorização de dispositivos sem dependências de terceiros. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Biblioteca de comunicação para PLC Mitsubishi: cobre as séries FX, Q, iQ-R e outras através de FxLinks por porta série e de frames Ethernet MC e SLMP, é totalmente gerida e não depende de bibliotecas comerciais licenciadas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Driver de comunicação para PLC Schneider: interpreta endereços nativos como %MW, %M, %I e %QW sobre Modbus TCP e oculta os detalhes do protocolo através de leitura e escrita por etiquetas e de conversão automática de tipos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Drivers dos protocolos OPC UA e OPC DA: unificam os dois tipos de servidores OPC numa interface de leitura e escrita de pontos IoT, devolvem resultados com código de qualidade e marca temporal e destinam-se ao controlo de processos e à aquisição de dados na indústria transformadora. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Pilha do protocolo BACnet/IP para automação de edifícios: implementada de forma totalmente gerida, disponibiliza descoberta de dispositivos, leitura e escrita de propriedades, subscrição de alterações COV e tratamento de alarmes, com cliente e servidor, podendo servir como driver de plataformas IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Pilha completa de servidor de rede e de aplicação LoRaWAN: implementada em C# puro, liga gateways Semtech e realiza a adesão à rede por OTAA/ABP, o agendamento de downlinks em Class A/C e a persistência de dados. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Plataforma de Internet das Coisas e gateway de edge leve: na interface southbound, recolhe dados dos dispositivos com drivers NewLife.IoT; na interface northbound, reporta dados e envia comandos por HTTP/MQTT; pode servir de esqueleto para plataformas personalizadas. | — |
| **Telemática veicular** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Cadeia completa do protocolo JT/T 808 de localização e monitorização de veículos: abrange as três versões de 2011, 2013 e 2019 e mais de 70 corpos de mensagem, com gateway TCP, administração Web e serviços de consumo de dados associados. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protocolo de interligação de plataformas JT/T 809: fornece cliente e servidor para plataformas de supervisão de transportes de nível superior e inferior, suporta cifragem da ligação e abrange as mensagens de serviço das três versões de 2011, 2013 e 2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protocolo de vídeo a bordo JT/T 1078: analisa RTP e reencapsula em FLV/fMP4, oferece acesso TCP/UDP, transmissão em direto por HTTP/WebSocket e reprodução de gravações. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Componentes de domínio** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Biblioteca de documentos de escritório de código aberto para .NET: lê e escreve Excel, Word, PPT, PDF e outros formatos de forma unificada e sem dependências externas, e fornece snapshots estruturais e patches por âncoras para edição com IA. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Biblioteca de processamento de áudio multiplataforma para .NET: prioriza uma implementação totalmente gerida de codificação e descodificação, DSP, pré-processamento de voz e leitura e escrita de contentores, com uma cadeia de sinal livremente combinável. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Biblioteca de vídeo .NET para monitorização IoT e streaming em tempo real: organiza codificação e descodificação, contentores e publicação de fluxos através de uma API ao nível do frame, cobrindo cenários de vídeo como ONVIF e GB/T 28181. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Unifica serviços de mapas como Baidu, AMap, Tencent e Tianditu através de uma única interface IMap, com conversão mútua de coordenadas e proteção por disjuntor para várias chaves integradas; mudar de fornecedor não exige alterar o código de negócio. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Biblioteca de localização geográfica de IPv4 para servidores: em modo offline, usa pesquisa binária em memória mapeada para evitar carregar a tabela inteira; a opção online usa cache e os ficheiros de dados são atualizados automaticamente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Biblioteca offline de feriados chineses para assiduidade, escalas e faturação: integra os feriados e os dias de trabalho compensatório de vários anos, permite calcular anos futuros e inclui ainda o calendário lunar e os 24 termos solares. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Ferramentas e produtos** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Caixa de ferramentas offline multiplataforma para programadores e operações de TI: integra geração de código, depuração de redes e equipamentos industriais, cifragem e decifragem, expressões regulares e processamento de texto, entre outras capacidades de uso corrente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Biblioteca de controlo da ordem de execução de testes xUnit: permite executar segundo a ordem do código-fonte ou definir prioridades com o atributo TestOrder, para que os casos de teste com dependências de ordem sejam executados como esperado. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Host de servidores proxy: aloja simultaneamente no mesmo processo o encaminhamento de portas NAT e os proxies HTTP diretos e reversos, pode ser instalado como serviço do sistema e suporta atualização a quente da configuração e NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Plataforma Git auto-hospedada pronta a usar: suporta repositórios públicos e privados e permissões de dois níveis, de equipa e pessoal, e inclui navegação de código, revisão Blame e auditoria de operações. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Instalador do runtime .NET que pode ser executado a partir de um host mais antigo: seleciona automaticamente a versão LTS/STS adequada ao sistema e instala-a silenciosamente, abrangendo versões antigas do Windows e do Linux. | — |

> Os emblemas correspondem ao pacote NuGet principal de cada projeto; no OPC, são apresentados lado a lado os dois pacotes, UA e DA. Outros pacotes de temas, extensões e satélites encontram-se nas respetivas páginas do NuGet. Os restantes componentes não incluídos na tabela (extensões do Office, vários drivers de protocolo, temas e outros) estão disponíveis na [organização NewLifeX](https://github.com/NewLifeX) e em [newlifex.com](https://newlifex.com).

## Equipe

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

A equipa NewLife foi fundada em 2002 e dedica-se há mais de duas décadas ao ecossistema tecnológico de .NET, Internet das Coisas (IoT) e IA. Lidera perto de uma centena de projetos de código aberto, dos quais 48 são projetos principais incluídos no mapa do ecossistema, e tem como lema «não há primeiro nem último na aprendizagem — o domínio conquista o respeito».

Os projetos de código aberto abrangem energia, logística e entrega de encomendas, saúde, eletrónica automóvel, controlo industrial, educação, comércio eletrónico transfronteiriço, gestão empresarial, Internet, big data e tecnologias de informação de origem nacional, para os quais oferecem soluções integradas de software e hardware.

Os componentes de código aberto já foram descarregados <!--nuget-total:start-->6.97M<!--nuget-total:end--> vezes do NuGet (dados de todo o ecossistema, até dezembro de 2026).

Site oficial: https://newlifex.com · Organização de código aberto: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>Conta oficial no WeChat: 智能大石头 (escaneie para seguir)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licença

MIT, totalmente aberto. Uso comercial / modificação / redistribuição são permitidos (você pode substituir "NewLife" pela marca da sua empresa em implantações privadas). O certificado de nome forte `newlife.snk` é incorporado.

> Se este projeto ajuda você, dê uma Star, compartilhe com sua equipe ou envie sugestões de melhoria via Issue/PR.
