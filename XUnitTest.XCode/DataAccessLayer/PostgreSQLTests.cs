using System;
using System.Collections.Generic;
using System.IO;
using NewLife;
using NewLife.Log;
using NewLife.Security;
using XCode;
using XCode.DataAccessLayer;
using XCode.Membership;
using Xunit;
using XUnitTest.XCode.TestEntity;

namespace XUnitTest.XCode.DataAccessLayer;

[TestCaseOrderer("NewLife.UnitTest.DefaultOrderer", "NewLife.UnitTest")]
public class PostgreSQLTests
{
    private const String DefaultConnStr = "Server=127.0.0.1;Port=5432;Database=postgres;Uid=postgres;Pwd=postgres";

    private static String _ConnStr = DefaultConnStr;

    /// <summary>解析当前环境的连接字符串。环境变量优先，其次本地配置文件，供真库用例探测服务可用性</summary>
    /// <returns>连接字符串</returns>
    internal static String ResolveConnectionString()
    {
        // 优先使用环境变量（CI环境）
        var envConnStr = Environment.GetEnvironmentVariable("XCode_pgsql");
        if (!envConnStr.IsNullOrEmpty()) return envConnStr;

        // 本地开发使用配置文件
        var f = "Config\\pgsql.config".GetFullPath();
        return File.Exists(f) ? File.ReadAllText(f) : DefaultConnStr;
    }

    public PostgreSQLTests()
    {
        _ConnStr = ResolveConnectionString();

        // 无环境变量时首次落地默认配置，方便本地修改
        if (Environment.GetEnvironmentVariable("XCode_pgsql").IsNullOrEmpty())
        {
            var f = "Config\\pgsql.config".GetFullPath();
            if (!File.Exists(f)) File.WriteAllText(f.EnsureDirectory(true), _ConnStr);
        }
    }

    [Fact]
    public void InitTest()
    {
        var db = DbFactory.Create(DatabaseType.PostgreSQL);
        Assert.NotNull(db);

        var factory = db.Factory;
        Assert.NotNull(factory);

        var conn = factory.CreateConnection();
        Assert.NotNull(conn);

        var cmd = factory.CreateCommand();
        Assert.NotNull(cmd);

        var adp = factory.CreateDataAdapter();
        Assert.NotNull(adp);

        var dp = factory.CreateParameter();
        Assert.NotNull(dp);
    }

    [PostgreSQLFact]
    public void ConnectTest()
    {
        var db = DbFactory.Create(DatabaseType.PostgreSQL);
        var factory = db.Factory;

        var conn = factory.CreateConnection();
        conn.ConnectionString = _ConnStr;
        conn.Open();
    }

    [PostgreSQLFact]
    public void DALTest()
    {
        DAL.AddConnStr("sysPgSql", _ConnStr, null, "PostgreSQL");
        var dal = DAL.Create("sysPgSql");
        Assert.NotNull(dal);
        Assert.Equal("sysPgSql", dal.ConnName);
        Assert.Equal(DatabaseType.PostgreSQL, dal.DbType);

        var db = dal.Db;
        var connstr = db.ConnectionString;
        Assert.Equal("postgres", db.DatabaseName);

        var ver = db.ServerVersion;
        Assert.NotEmpty(ver);
    }

    [PostgreSQLFact]
    public void MetaTest()
    {
        var connStr = _ConnStr.Replace("Database=postgres;", "Database=Membership;");
        DAL.AddConnStr("PgSql_Meta", connStr, null, "PostgreSQL");
        var dal = DAL.Create("PgSql_Meta");

        // 反向工程
        dal.SetTables(User.Meta.Table.DataTable);

        var tables = dal.Tables;
        Assert.NotNull(tables);
        Assert.True(tables.Count > 0);
    }

    [PostgreSQLFact]
    public void SelectTest()
    {
        DAL.AddConnStr("sysPgSql", _ConnStr, null, "PostgreSQL");
        var dal = DAL.Create("sysPgSql");
        try
        {
            dal.Execute("drop database \"Membership_Test\"");
        }
        catch (Exception ex) { XTrace.WriteException(ex); }

        dal.Db.CreateMetaData().CreateDatabase("Membership_Test");
        Scope.AssertTrue(dal.Db.CreateMetaData().DatabaseExist("Membership_Test"), $"CreateDatabase failed; server={dal.Db.ServerVersion}");
        var connStr = _ConnStr.Replace("Database=postgres;", "Database=Membership_Test;");
        var connName = $"PgSql_Select_{Guid.NewGuid():N}";
        DAL.AddConnStr(connName, connStr, null, "PostgreSQL");

        Role.Meta.ConnName = connName;
        Area.Meta.ConnName = connName;
        Scope.AssertTrue(Role.Meta.Session.Dal.Db.CreateMetaData().CreateTable(Role.Meta.Table.DataTable), $"Role table missing; database={Role.Meta.Session.Dal.Db.DatabaseName}");
        // 对比直接初始化：Role.Meta 的全局连接别名在本进程可能已被其它测试使用
        Role.Meta.Session.InitData();

        var count = Role.Meta.Count;
        var roles = Role.FindCount();
        Scope.AssertTrue(roles > 0 && count > 0, $"FindCount={roles}; Meta.Count={count}");

        var list = Role.FindAll();
        Scope.AssertEqual(4, list.Count);

        var list2 = Role.FindAll(Role._.Name == "管理员");
        Scope.AssertSingle(list2);

        var list3 = Role.Search("用户", null);
        Scope.AssertEqual(2, list3.Count);

        // 来个耗时操作，把前面堵住
        Area.FetchAndSave();

        // 清理现场
        try
        {
            dal.Execute("drop database \"Membership_Test\"");
        }
        catch (Exception ex) { XTrace.WriteException(ex); }
    }

    private static class Scope
    {
        public static void AssertTrue(Boolean condition, String? message = null, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(condition))] String? expression = null)
        {
            if (!condition) Xunit.Assert.Fail($"{expression}; {message}; scope={Describe()}");
        }

        public static void AssertEqual<T>(T expected, T actual, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(actual))] String? expression = null)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                Xunit.Assert.Fail($"Expected={expected}; {expression}={actual}; scope={Describe()}");
        }

        public static void AssertSingle<T>(IEnumerable<T> items, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(items))] String? expression = null)
        {
            var count = 0;
            using var iterator = items.GetEnumerator();
            while (count < 2 && iterator.MoveNext()) count++;
            if (count != 1) Xunit.Assert.Fail($"Expected=1; {expression}.Count={count}; scope={Describe()}");
        }

        private static String Describe() => $"Role={Role.Meta.ConnName}/{Role.Meta.Count}; Area={Area.Meta.ConnName}/{Area.Meta.Count}; tables={Role.Meta.Session.Dal.Tables.Count}";
    }

    [PostgreSQLFact]
    public void TablePrefixTest()
    {
        DAL.AddConnStr("sysPgSql", _ConnStr, null, "PostgreSQL");
        var dal = DAL.Create("sysPgSql");
        try
        {
            dal.Execute("drop database \"Membership_Table_Prefix\"");
        }
        catch (Exception ex) { XTrace.WriteException(ex); }

        dal.Db.CreateMetaData().CreateDatabase("Membership_Table_Prefix");
        Scope.AssertTrue(dal.Db.CreateMetaData().DatabaseExist("Membership_Table_Prefix"), $"CreateDatabase failed; server={dal.Db.ServerVersion}; name={dal.Db.DatabaseName}");

        var connStr = _ConnStr.Replace("Database=postgres;", "Database=Membership_Table_Prefix;");
        connStr += ";TablePrefix=member_";
        var connName = $"PgSql_Table_Prefix_{Guid.NewGuid():N}";
        DAL.AddConnStr(connName, connStr, null, "PostgreSQL");

        Role.Meta.ConnName = connName;
        //Area.Meta.ConnName = "PgSql_Table_Prefix";
        Scope.AssertTrue(Role.Meta.Session.Dal.Db.CreateMetaData().CreateTable(Role.Meta.Table.DataTable), $"Role table missing; database={Role.Meta.Session.Dal.Db.DatabaseName}");
        Role.Meta.Session.InitData();

        var count = Role.Meta.Count;
        var roles = Role.FindCount();
        Scope.AssertTrue(roles > 0 && count > 0, $"FindCount={roles}; Meta.Count={count}");

        var list = Role.FindAll();
        Scope.AssertEqual(4, list.Count);

        var list2 = Role.FindAll(Role._.Name == "管理员");
        Scope.AssertSingle(list2);

        var list3 = Role.Search("用户", null);
        Scope.AssertEqual(2, list3.Count);

        // 清理现场
        try
        {
            dal.Execute("drop database \"Membership_Table_Prefix\"");
        }
        catch (Exception ex) { XTrace.WriteException(ex); }
    }

    private IDisposable CreateForBatch(String action)
    {
        var connStr = _ConnStr.Replace("Database=postgres;", "Database=Membership_Batch;");
        DAL.AddConnStr("Membership_Batch_PostgreSQL", connStr, null, "PostgreSQL");

        var dt = Role2.Meta.Table.DataTable.Clone() as IDataTable;
        dt.TableName = $"Role2_{action}";

        // 分表
        var split = Role2.Meta.CreateSplit("Membership_Batch_PostgreSQL", dt.TableName);

        var session = Role2.Meta.Session;
        session.Dal.SetTables(dt);

        // 清空数据
        session.Truncate();

        return split;
    }

    [PostgreSQLFact]
    public void BatchInsert()
    {
        using var split = CreateForBatch("BatchInsert");

        var list = new List<Role2>
        {
            new Role2 { Name = "管理员" },
            new Role2 { Name = "高级用户" },
            new Role2 { Name = "普通用户" }
        };
        var rs = list.BatchInsert();
        Assert.Equal(list.Count, rs);

        var list2 = Role2.FindAll();
        Assert.Equal(list.Count, list2.Count);
        Assert.Contains(list2, e => e.Name == "管理员");
        Assert.Contains(list2, e => e.Name == "高级用户");
        Assert.Contains(list2, e => e.Name == "普通用户");
    }

    [PostgreSQLFact]
    public void PositiveAndNegative()
    {
        var connName = GetType().Name;
        DAL.AddConnStr(connName, _ConnStr, null, "PostgreSQL");
        var dal = DAL.Create(connName);

        var table = User.Meta.Table.DataTable.Clone() as IDataTable;
        table.TableName = $"user_{Rand.Next(1000, 10000)}";

        dal.SetTables(table);

        var tableNames = dal.GetTableNames();
        XTrace.WriteLine("tableNames: {0}", tableNames.Join());
        Assert.Contains(table.TableName, tableNames);

        var tables = dal.Tables;
        XTrace.WriteLine("tables: {0}", tables.Join());
        Assert.Contains(tables, t => t.TableName == table.TableName);

        dal.Db.CreateMetaData().DropTable(table);

        tableNames = dal.GetTableNames();
        XTrace.WriteLine("tableNames: {0}", tableNames.Join());
        Assert.DoesNotContain(table.TableName, tableNames);
    }

    [PostgreSQLFact(DisplayName = "读取 PostgreSQL 表时保留唯一索引和主键标记")]
    public void IndexMetadataPreservesUniqueness()
    {
        var tableName = $"index_metadata_{Guid.NewGuid():N}";
        var uniqueName = $"iu_{tableName}";
        var ordinaryName = $"ix_{tableName}";
        DAL.AddConnStr(tableName, _ConnStr, null, "PostgreSQL");
        var db = DAL.Create(tableName).Db;
        var session = db.CreateSession();
        var meta = db.CreateMetaData();

        session.Execute($"Create Table public.{tableName} (id integer primary key, code integer, value integer)");
        try
        {
            session.Execute($"Create Unique Index {uniqueName} On public.{tableName} (code)");
            session.Execute($"Create Index {ordinaryName} On public.{tableName} (value)");

            var table = Assert.Single(meta.GetTables(), e => e.TableName == tableName);
            var unique = Assert.Single(table.Indexes, e => e.Name == uniqueName);
            Assert.True(unique.Unique);
            Assert.Same(unique, table.GetIndex(true, "code"));
            Assert.False(unique.PrimaryKey);
            Assert.True(Assert.Single(table.Indexes, e => e.PrimaryKey).Unique);

            var ordinary = Assert.Single(table.Indexes, e => e.Name == ordinaryName);
            Assert.False(ordinary.Unique);
            session.Execute(meta.GetCommandSql(DDLCommand.DropIndex(ordinary))!);
            table = Assert.Single(meta.GetTables(), e => e.TableName == tableName);
            Assert.DoesNotContain(table.Indexes, e => e.Name == ordinaryName);
        }
        finally
        {
            session.Execute($"Drop Table public.{tableName}");
        }
    }

    [PostgreSQLFact(DisplayName = "批量建表并按 pg_catalog 回读注释、字段精度与复合索引顺序")]
    public void SetTablesBatchCreateAndCatalogRoundTrip()
    {
        var tableName = $"pg_batch_{Guid.NewGuid():N}";
        DAL.AddConnStr(tableName, _ConnStr, null, "PostgreSQL");
        var dal = DAL.Create(tableName);
        var meta = dal.Db.CreateMetaData();

        var table = DAL.CreateTable();
        table.Name = tableName;
        table.TableName = tableName;
        table.Description = "Batch create table test";

        var id = table.CreateColumn();
        id.Name = "Id";
        id.ColumnName = "id";
        id.DataType = typeof(Int32);
        id.Identity = true;
        id.PrimaryKey = true;
        id.Nullable = false;
        id.Description = "Primary id";
        table.Columns.Add(id);

        var code = table.CreateColumn();
        code.Name = "Code";
        code.ColumnName = "code";
        code.DataType = typeof(String);
        code.Length = 64;
        code.Nullable = false;
        code.Description = "Unique code";
        table.Columns.Add(code);

        var category = table.CreateColumn();
        category.Name = "Category";
        category.ColumnName = "category";
        category.DataType = typeof(String);
        category.Length = 32;
        category.Nullable = true;
        category.Description = "Category label";
        table.Columns.Add(category);

        var uniqueIdx = table.CreateIndex();
        uniqueIdx.Name = $"iu_{tableName}_code";
        uniqueIdx.Columns = ["code"];
        uniqueIdx.Unique = true;
        table.Indexes.Add(uniqueIdx);

        // 复合索引列顺序刻意与表字段顺序相反，验证 unnest WITH ORDINALITY 保留索引列顺序
        var compositeIdx = table.CreateIndex();
        compositeIdx.Name = $"ix_{tableName}_cat_code";
        compositeIdx.Columns = ["category", "code"];
        compositeIdx.Unique = false;
        table.Indexes.Add(compositeIdx);

        try
        {
            dal.SetTables(table);

            var actual = Assert.Single(meta.GetTables(), e => e.TableName == tableName);
            Assert.Equal("Batch create table test", actual.Description);

            var idCol = actual.GetColumn("id");
            Assert.NotNull(idCol);
            Assert.True(idCol.PrimaryKey);
            Assert.True(idCol.Identity);
            Assert.Equal("Primary id", idCol.Description);

            var codeCol = actual.GetColumn("code");
            Assert.NotNull(codeCol);
            Assert.Equal(typeof(String), codeCol.DataType);
            Assert.Equal(64, codeCol.Length);
            Assert.False(codeCol.Nullable);
            Assert.Equal("Unique code", codeCol.Description);

            var catCol = actual.GetColumn("category");
            Assert.NotNull(catCol);
            Assert.Equal(32, catCol.Length);
            Assert.True(catCol.Nullable);
            Assert.Equal("Category label", catCol.Description);

            var actualUnique = Assert.Single(actual.Indexes, e => e.Name == uniqueIdx.Name);
            Assert.True(actualUnique.Unique);
            Assert.Equal(["code"], actualUnique.Columns);

            var actualComposite = Assert.Single(actual.Indexes, e => e.Name == compositeIdx.Name);
            Assert.False(actualComposite.Unique);
            Assert.Equal(["category", "code"], actualComposite.Columns);

            // 二次反向工程不应触发重复建索引错误
            dal.SetTables(table);
        }
        finally
        {
            dal.Db.CreateSession().Execute($"Drop Table If Exists public.{tableName}");
        }
    }

    [Fact(DisplayName = "BuildDatabaseExistQuery应直接查pg_database并转义单引号")]
    public void DatabaseExistQuery_ShouldQueryPgDatabase()
    {
        var sql = PostgreSQLMetaData.BuildDatabaseExistQuery("ZId'Test");

        Assert.Equal("Select Count(*) From pg_catalog.pg_database Where datname='ZId''Test'", sql);
    }

    [Fact(DisplayName = "pg_catalog查询应过滤系统Schema并下推表名与OID条件")]
    public void CatalogQueries_ShouldFilterSystemSchemasAndPushDownTableNames()
    {
        var allTablesSql = PostgreSQLMetaData.BuildTablesQuery(null, includeComment: true);
        Assert.Contains("pg_catalog.pg_class", allTablesSql);
        Assert.Contains("pg_catalog.pg_description", allTablesSql);
        Assert.Contains("'pg_catalog', 'pg_toast', 'information_schema'", allTablesSql);
        Assert.DoesNotContain("lower(c.relname) in", allTablesSql);

        var filteredTablesSql = PostgreSQLMetaData.BuildTablesQuery(["public.Users", "\"Order's\"", "users", " "], includeComment: true);
        Assert.Contains("lower(c.relname) in ('users','order''s')", filteredTablesSql);

        var columnsSql = PostgreSQLMetaData.BuildColumnsQuery([1001, 1002]);
        Assert.Contains("pg_catalog.pg_attribute", columnsSql);
        Assert.Contains("where a.attrelid in (1001,1002)", columnsSql);
        Assert.DoesNotContain("information_schema", columnsSql);

        var indexesSql = PostgreSQLMetaData.BuildIndexesQuery([1001, 1002]);
        Assert.Contains("pg_catalog.pg_index", indexesSql);
        Assert.Contains("unnest(i.indkey) with ordinality", indexesSql);
        Assert.Contains("where i.indrelid in (1001,1002)", indexesSql);
    }

    [Fact(DisplayName = "CreateColumnFromCatalog应还原长度、精度、数组、自增与注释")]
    public void CreateColumnFromCatalog_ShouldDecodeTypesLengthPrecisionArrayAndIdentity()
    {
        var db = DbFactory.Create(DatabaseType.PostgreSQL)!;
        using var meta = (PostgreSQLMetaData)db.CreateMetaData();
        var table = DAL.CreateTable();
        table.TableName = "sample";

        var idCol = meta.CreateColumnFromCatalog(table, "id", "integer", "int4", -1, true, "nextval('sample_id_seq'::regclass)", "PK");
        Assert.Equal(typeof(Int32), idCol.DataType);
        Assert.True(idCol.Identity);
        Assert.False(idCol.Nullable);
        Assert.Equal("PK", idCol.Description);

        var varcharCol = meta.CreateColumnFromCatalog(table, "name", "character varying", "varchar", 154, true, null, "Name");
        Assert.Equal(typeof(String), varcharCol.DataType);
        Assert.Equal(150, varcharCol.Length);
        Assert.False(varcharCol.Nullable);

        var numericTypmod = (10 << 16) + 2 + 4;
        var decimalCol = meta.CreateColumnFromCatalog(table, "amount", "numeric", "numeric", numericTypmod, false, null, null);
        Assert.Equal(typeof(Decimal), decimalCol.DataType);
        Assert.Equal(10, decimalCol.Precision);
        Assert.Equal(2, decimalCol.Scale);
        Assert.True(decimalCol.Nullable);

        var arrayCol = meta.CreateColumnFromCatalog(table, "tags", "character varying[]", "_varchar", 54, false, null, null);
        Assert.Equal(typeof(String[]), arrayCol.DataType);
        Assert.Equal("varchar(50)[]", arrayCol.RawType);
        Assert.Equal(50, arrayCol.Length);

        var jsonCol = meta.CreateColumnFromCatalog(table, "payload", "jsonb", "jsonb", -1, false, null, "JSON");
        Assert.Equal(typeof(String), jsonCol.DataType);
        Assert.Equal("jsonb", jsonCol.RawType);
        Assert.Equal("JSON", jsonCol.Description);
    }

    [Fact(DisplayName = "BuildCreateTableStatements应合并建表、注释与去重索引且不破坏只读SQL输出")]
    public void BuildCreateTableStatements_ShouldBatchTableCommentsAndIndexes()
    {
        var db = DbFactory.Create(DatabaseType.PostgreSQL)!;
        using var meta = (PostgreSQLMetaData)db.CreateMetaData();
        var table = DAL.CreateTable();
        table.Name = "BatchDemo";
        table.TableName = "batch_demo";
        table.Description = "Demo table";

        var id = table.CreateColumn();
        id.Name = "Id";
        id.ColumnName = "id";
        id.DataType = typeof(Int64);
        id.Identity = true;
        id.PrimaryKey = true;
        id.Nullable = false;
        id.Description = "Row id";
        table.Columns.Add(id);

        var code = table.CreateColumn();
        code.Name = "Code";
        code.ColumnName = "code";
        code.DataType = typeof(String);
        code.Length = 64;
        code.Nullable = false;
        code.Description = "Unique code";
        table.Columns.Add(code);

        var pkIdx = table.CreateIndex();
        pkIdx.Name = "pk_batch_demo";
        pkIdx.Columns = ["id"];
        pkIdx.PrimaryKey = true;
        table.Indexes.Add(pkIdx);

        var uniqueIdx = table.CreateIndex();
        uniqueIdx.Name = "iu_batch_demo_code";
        uniqueIdx.Columns = ["code"];
        uniqueIdx.Unique = true;
        table.Indexes.Add(uniqueIdx);

        var dupIdx = table.CreateIndex();
        dupIdx.Name = "ix_batch_demo_code_dup";
        dupIdx.Columns = ["code"];
        dupIdx.Unique = false;
        table.Indexes.Add(dupIdx);

        var statements = meta.BuildCreateTableStatements(table);
        Assert.Equal(5, statements.Count);
        Assert.StartsWith("Create Table batch_demo(", statements[0]);
        Assert.Equal("Comment On Table batch_demo is 'Demo table'", statements[1]);
        Assert.Equal("Comment On Column batch_demo.id is 'Row id'", statements[2]);
        Assert.Equal("Comment On Column batch_demo.code is 'Unique code'", statements[3]);
        Assert.Equal("Create Unique Index iu_batch_demo_code On batch_demo (code)", statements[4]);

        var sb = new System.Text.StringBuilder();
        meta.CreateTable(sb, table, onlySql: true);
        var onlySqlText = sb.ToString();
        Assert.Contains("Create Table batch_demo(", onlySqlText);
        Assert.Contains("Comment On Table batch_demo is 'Demo table'", onlySqlText);
        Assert.Contains("Create Unique Index iu_batch_demo_code On batch_demo (code)", onlySqlText);
    }

    /// <summary>验证 CreateDatabaseSQL 生成正确的建库SQL（PostgreSQL不支持IF NOT EXISTS，幂等性由存在性检查保障）</summary>
    [Fact(DisplayName = "CreateDatabaseSQL应生成正确的PostgreSQL建库SQL")]
    public void CreateDatabaseSQL_ShouldBeValid()
    {
        var db = DbFactory.Create(DatabaseType.PostgreSQL);
        var meta = db.CreateMetaData();

        var sql = meta.GetSchemaSQL(DDLSchema.CreateDatabase, "test_db", null);
        Assert.NotNull(sql);
        Assert.Equal("Create Database \"test_db\" ENCODING \"UTF8\"", sql);
    }
}
