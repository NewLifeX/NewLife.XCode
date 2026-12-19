using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using NewLife;
using NewLife.Log;
using NewLife.Reflection;
using NewLife.Security;
using NewLife.Serialization;
using XCode;
using XCode.DataAccessLayer;
using XCode.Membership;
using Xunit;
using XUnitTest.XCode.TestEntity;

namespace XUnitTest.XCode.DataAccessLayer;

[Collection("Database")]
[TestCaseOrderer("NewLife.UnitTest.DefaultOrderer", "NewLife.UnitTest")]
public class SQLiteTests
{
    [Fact]
    public void InitTest()
    {
        var db = DbFactory.Create(DatabaseType.SQLite);
        Assert.NotNull(db);

        var factory = db.Factory;
        Assert.NotNull(factory);

        var conn = factory.CreateConnection();
        Assert.NotNull(conn);

        var cmd = factory.CreateCommand();
        Assert.NotNull(cmd);

        var adp = factory.CreateDataAdapter();
        // Microsoft.Data.Sqlite 不实现 DataAdapter，DbProviderFactory 基类返回 null
        var provider = factory.GetType().FullName + "";
        if (provider.StartsWithIgnoreCase("Microsoft.Data.Sqlite"))
            Assert.Null(adp);
        else
            Assert.NotNull(adp);

        var dp = factory.CreateParameter();
        Assert.NotNull(dp);
    }

    [Fact]
    public void ConnectTest()
    {
        var db = DbFactory.Create(DatabaseType.SQLite);
        var factory = db.Factory;

        var conn = factory.CreateConnection();
        conn.ConnectionString = "Data Source=Data\\Membership.db";
        conn.Open();
    }

    [Fact]
    public void DALTest()
    {
        var file = "Data\\Membership.db";
        var dbf = file.GetFullPath();

        DAL.AddConnStr("sysSQLite", $"Data Source={file}", null, "SQLite");
        var dal = DAL.Create("sysSQLite");
        Assert.NotNull(dal);
        Assert.Equal("sysSQLite", dal.ConnName);
        Assert.Equal(DatabaseType.SQLite, dal.DbType);

        var db = dal.Db;
        var connstr = db.ConnectionString;
        Assert.Equal(dbf, dal.Db.DatabaseName);

        // 路径分隔符随平台变化
        var sep = Path.DirectorySeparatorChar;
        //Assert.EndsWith("\\Data\\Membership.db;Cache Size=-524288;Synchronous=Off;Journal Mode=WAL", connstr);
        Assert.EndsWith($"{sep}Data{sep}Membership.db", connstr);

        using var conn = db.OpenConnection();
        connstr = conn.ConnectionString;
        // System.Data.SQLite 追加其专用参数；Microsoft.Data.Sqlite 不支持这些参数（arm64/loongarch64 等平台）
        if ((db.Provider + "").StartsWithIgnoreCase("System.Data"))
            Assert.EndsWith($"{sep}Data{sep}Membership.db;Cache Size=-524288;Synchronous=Off;Journal Mode=WAL", connstr);
        else
            Assert.Contains("Membership.db", connstr);

        var ver = dal.Db.ServerVersion;
        Assert.NotEmpty(ver);
    }

    [Fact]
    public void MapToTest()
    {
        var db = "Data\\Membership.db";
        var dbf = db.GetFullPath();

        DAL.AddConnStr("sysSQLite", $"Data Source={db}", null, "SQLite");
        DAL.AddConnStr("mapTest", "MapTo=sysSQLite", null, null);

        var dal1 = DAL.Create("sysSQLite");
        var dal2 = DAL.Create("mapTest");
        Assert.NotNull(dal2);
        Assert.Equal(dal1, dal2);
        Assert.Equal("sysSQLite", dal2.ConnName);
        Assert.Equal(DatabaseType.SQLite, dal2.DbType);
        Assert.Equal($"Data Source={db}", dal2.ConnStr);
    }

    [Fact]
    public void MapToTest2()
    {
        var db = "Data\\Membership.db";
        var dbf = db.GetFullPath();

        DAL.AddConnStr("sysSQLite", $"Data Source={db}", null, "SQLite");
        DAL.AddConnStr("mapTest", "MapTo=sysSQLite;TablePrefix=xcwl_", null, null);

        var dal1 = DAL.Create("sysSQLite");
        var dal2 = DAL.Create("mapTest");
        Assert.NotNull(dal2);
        Assert.NotEqual(dal1, dal2);
        Assert.Equal("mapTest", dal2.ConnName);
        Assert.Equal(DatabaseType.SQLite, dal2.DbType);
        Assert.NotEqual($"Data Source={db};TablePrefix=xcwl_", dal2.ConnStr);
        //Assert.EndsWith(";TablePrefix=xcwl_", dal2.Db.ConnectionString);
        Assert.Equal(dbf, (dal2.Db as FileDbBase).DatabaseName);
    }

    [Fact]
    public void MetaTest()
    {
        DAL.AddConnStr("SQLite_Meta", "Data Source=Data\\Membership.db", null, "SQLite");
        var dal = DAL.Create("SQLite_Meta");

        var tables = dal.Tables;
        Assert.NotNull(tables);
        Assert.True(tables.Count > 0);
    }

    [Fact]
    public void SelectTest()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        // 其它用例可能仍把 Role/Area 指向它们的库（同集合串行，但用例异常退出时会残留），先复位到临时库
        Role.Meta.ConnName = null;
        Area.Meta.ConnName = null;

        // Meta.ConnName 是线程上下文；连接名本身也须唯一，避免上一轮同名池或异步初始化跨轮复用
        var connName = $"SQLite_Select_{Guid.NewGuid():N}";
        ClearSqlitePools();
        var db = $"Data\\Membership_Test_{Rand.NextString(6)}.db";
        var dbf = db.GetFullPath();
        if (File.Exists(dbf)) File.Delete(dbf);

        DAL.AddConnStr(connName, $"Data Source={db}", null, "SQLite");

        Role.Meta.ConnName = connName;
        Area.Meta.ConnName = connName;
        ClearSqlitePools();

        try
        {
            EnsureRoleTable(Role.Meta.Session.Dal);
            Role.Meta.Session.InitData();

            Assert.True(Role.FindCount() > 0);
            var count = Role.Meta.Count;
            Assert.True(count > 0);

            var list = Role.FindAll();
            Assert.Equal(4, list.Count);

            var list2 = Role.FindAll(Role._.Name == "管理员");
            Assert.Single(list2);

            var list3 = Role.Search("用户", null);
            Assert.Equal(2, list3.Count);

            // 来个耗时操作，把前面堵住
            Area.FetchAndSave();
        }
        finally
        {
            // 清理现场。Windows 下连接池可能仍持有文件句柄，删除失败不影响用例结论
            Role.Meta.ConnName = null;
            Area.Meta.ConnName = null;
            ClearSqlitePools();
            TryDelete(dbf);
        }
    }

    [Fact]
    public void TablePrefixTest()
    {
        // 其它用例可能仍把 Role/User/Department 指向它们的库（同集合串行，但用例异常退出时会残留），先复位
        Role.Meta.ConnName = null;
        User.Meta.ConnName = null;
        Department.Meta.ConnName = null;

        // 不用固定连接名，避免与其它测试或上一轮的会话和异步初始化状态复用
        var connName = $"SQLite_Table_Prefix_{Guid.NewGuid():N}";
        var db = $"Data\\Membership_Table_Prefix_{Rand.NextString(6)}.db";
        var dbf = db.GetFullPath();
        ClearSqlitePools();
        TryDelete(dbf);

        DAL.AddConnStr(connName, $"Data Source={db};TablePrefix=member_", null, "SQLite");

        Role.Meta.ConnName = connName;
        User.Meta.ConnName = connName;
        Department.Meta.ConnName = connName;
        ClearSqlitePools();

        try
        {
            EnsureRoleTable(Role.Meta.Session.Dal);
            Role.Meta.Session.InitData();

            Assert.True(Role.FindCount() > 0);
            var count = Role.Meta.Count;
            Assert.True(count > 0);

            var list = Role.FindAll();
            Assert.Equal(4, list.Count);

            var list2 = Role.FindAll(Role._.Name == "管理员");
            Assert.Single(list2);

            var list3 = Role.Search("用户", null);
            Assert.Equal(2, list3.Count);

            count = User.Meta.Count;
            Assert.True(count > 0);

            count = Department.Meta.Count;
            Assert.True(count > 0);
        }
        finally
        {
            // 清理现场。恢复实体连接名并清空连接池，删除失败不影响用例结论
            Role.Meta.ConnName = null;
            User.Meta.ConnName = null;
            Department.Meta.ConnName = null;
            ClearSqlitePools();
            TryDelete(dbf);
        }
    }

    private static void EnsureRoleTable(DAL dal) => Assert.True(dal.Db.CreateMetaData().CreateTable(Role.Meta.Table.DataTable));

    /// <summary>清空两种SQLite驱动的连接池，释放Windows下的文件句柄</summary>
    private static void ClearSqlitePools()
    {
        try { System.Data.SQLite.SQLiteConnection.ClearAllPools(); } catch { }
        try { Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools(); } catch { }
    }

    private static void TryDelete(String file)
    {
        try { if (File.Exists(file)) File.Delete(file); } catch { }
    }

    private IDisposable CreateForBatch(String action)
    {
        var db = $"Data\\Membership_Batch_{Rand.NextString(6)}.db";
        var dbf = db.GetFullPath();
        var connName = $"Membership_Batch_SQLite_{Guid.NewGuid():N}";
        DAL.AddConnStr(connName, $"Data Source={db}", null, "SQLite");

        var dt = Role2.Meta.Table.DataTable.Clone() as IDataTable;
        dt.TableName = $"Role2_{action}";

        // 分表
        var split = Role2.Meta.CreateSplit(connName, dt.TableName);
        var session = EntitySession<Role2>.Create(connName, dt.TableName);
        Assert.True(session.Dal.Db.CreateMetaData().CreateTable(dt));
        session.Dal.SetTables(dt);

        // 清空数据
        session.Truncate();

        return new BatchCleanup(split, () =>
        {
            ClearSqlitePools();
            TryDelete(dbf);
        });
    }

    private sealed class BatchCleanup(IDisposable split, Action cleanup) : IDisposable
    {
        public void Dispose()
        {
            split.Dispose();
            cleanup();
        }
    }

    [Fact]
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

    [Fact]
    public void BatchInsertIgnore()
    {
        using var split = CreateForBatch("InsertIgnore");

        var list = new List<Role2>
        {
            new Role2 { Name = "管理员" },
            new Role2 { Name = "高级用户" },
            new Role2 { Name = "普通用户" }
        };
        var rs = list.BatchInsert();
        Assert.Equal(list.Count, rs);

        list = new List<Role2>
        {
            new Role2 { Name = "管理员" },
            new Role2 { Name = "游客" },
        };
        rs = list.BatchInsertIgnore();
        Assert.Equal(1, rs);

        var list2 = Role2.FindAll();
        Assert.Equal(4, list2.Count);
        Assert.Contains(list2, e => e.Name == "管理员");
        Assert.Contains(list2, e => e.Name == "高级用户");
        Assert.Contains(list2, e => e.Name == "普通用户");
        Assert.Contains(list2, e => e.Name == "游客");
    }

    [Fact]
    public void BatchReplace()
    {
        using var split = CreateForBatch("Replace");

        var list = new List<Role2>
        {
            new Role2 { Name = "管理员", Remark="guanliyuan" },
            new Role2 { Name = "高级用户", Remark="gaoji" },
            new Role2 { Name = "普通用户", Remark="putong" }
        };
        var rs = list.BatchInsert();
        Assert.Equal(list.Count, rs);

        var gly = list.FirstOrDefault(e => e.Name == "管理员");
        Assert.NotNull(gly);
        Assert.Equal("guanliyuan", gly.Remark);

        XTrace.WriteLine(Role2.FindAll().ToJson());

        list = new List<Role2>
        {
            new Role2 { Name = "管理员" },
            new Role2 { Name = "游客", Remark="guest" },
        };
        rs = list.BatchReplace();
        // 删除一行，插入2行，但是影响行为2，这一点跟MySql不同
        Assert.Equal(2, rs);

        var list2 = Role2.FindAll();
        XTrace.WriteLine(list2.ToJson());
        Assert.Equal(4, list2.Count);
        Assert.Contains(list2, e => e.Name == "管理员");
        Assert.Contains(list2, e => e.Name == "高级用户");
        Assert.Contains(list2, e => e.Name == "普通用户");
        Assert.Contains(list2, e => e.Name == "游客");

        var gly2 = list2.FirstOrDefault(e => e.Name == "管理员");
        Assert.NotNull(gly2);
        Assert.Null(gly2.Remark);
        // 管理员被删除后重新插入，自增Id改变
        Assert.NotEqual(gly.Id, gly2.Id);
    }

    [Fact]
    public void PositiveAndNegative()
    {
        DAL.AddConnStr("positiveSQLite", "Data Source=Data\\Membership.db", null, "SQLite");
        var dal = DAL.Create("positiveSQLite");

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

        //Thread.Sleep(10000);

        tableNames = dal.GetTableNames();
        XTrace.WriteLine("tableNames: {0}", tableNames.Join());
        Assert.DoesNotContain(table.TableName, tableNames);
    }

    [Fact]
    public void Backup()
    {
        // 独占临时库：默认备份文件名为 {数据库名}_{时间戳}.db，多个用例共用 Membership.db 时会在同一秒内撞名
        var dbFile = Path.Combine(Path.GetTempPath(), $"bakSQLite_{Guid.NewGuid():n}.db");
        var connName = "bakSQLite_" + Rand.NextString(8);
        DAL.AddConnStr(connName, $"Data Source={dbFile}", null, "SQLite");
        var dal = DAL.Create(connName);

        // 其它用例（如实体操作）连接池里残留的文件句柄会让默认备份文件按 Membership 命名并锁住目标文件
        ClearSqlitePools();

        var meta = dal.Db.CreateMetaData();

        var file = meta.BackupDatabase();
        Assert.NotEmpty(file);
        Assert.True(File.Exists(file));

        var name2 = $"bak_{Rand.NextString(8)}.db";
        var file2 = meta.BackupDatabase(backupFile: name2);
        Assert.Equal(name2, Path.GetFileName(file2));
        Assert.True(File.Exists(file2));

        // Windows 下备份连接可能仍持有目标文件句柄，清空连接池后再删除
        ClearSqlitePools();
        TryDelete(file);
        TryDelete(file2);
        TryDelete(dbFile);
    }

    [Fact]
    public void CompactDatabase()
    {
        DAL.AddConnStr("compactSQLite", "Data Source=Data\\Membership.db", null, "SQLite");
        var dal = DAL.Create("compactSQLite");

        var meta = dal.Db.CreateMetaData();

        var rs = meta.CompactDatabase();
        Assert.True(rs);
    }

    [Fact]
    public void ParseColumns()
    {
        var dal = DAL.Create("Membership");
        var md = dal.Db.CreateMetaData();

        var table = new XTable();
        var sql = """
            [Id] integer NOT NULL PRIMARY KEY AUTOINCREMENT, TenantId int NOT NULL DEFAULT 0, [PurchasingAgent] nvarchar(50), [VendorId] int NOT NULL DEFAULT 0, [SettlementMethod] int NOT NULL DEFAULT 0, [PaymentClause] int NOT NULL DEFAULT 0, [PurchaseType] int NOT NULL DEFAULT 0, [UserId] nvarchar(50) NOT NULL DEFAULT '0', [AuditTime] datetime, [OrderNumber] nvarchar(50), [OrderType] int NOT NULL DEFAULT 0, [OrderStatus] int NOT NULL DEFAULT 0, [OrderDate] datetime, [DeliveryDate] datetime, [ReplyDeliveryDate] datetime, [OrderQuantity] int NOT NULL DEFAULT 0, [UnitPriceExcludingTax] decimal(53, 0) NOT NULL DEFAULT 0, [UnitPrice] decimal(53, 0) NOT NULL DEFAULT 0, [TaxIncludedMoney] decimal(53, 0) NOT NULL DEFAULT 0, [TaxRate] decimal(53, 0) NOT NULL DEFAULT 0, [CreateUserId] int NOT NULL DEFAULT 0, [CreateTime] datetime, [CreateIP] nvarchar(50), [UpdateUserId] int NOT NULL DEFAULT 0, [UpdateTime] datetime, [UpdateIP] nvarchar(50), [Remark] nvarchar(1000), [PurchaseOrderNo] nvarchar(50), [VendorCode] nvarchar(50), [SettlementRemark] nvarchar(50), [AttachmentUrl] nvarchar(50), [OrderQty] int, [ContactPerson] nvarchar(50), [ContactNumber] nvarchar(50), [AuditStatus] int, [OrderSource] int, [TaxIncludedMoneyTotal] decimal(53, 0), [AuditUserId] int, [ConsigneeUser] nvarchar(50), [ConsigneeUserTel] nvarchar(50), [ConsigneeUserAddress] nvarchar(50)
            """;

        md.Invoke("ParseColumns", table, sql);

        Assert.Equal(41, table.Columns.Count);

        Assert.Equal("Id", table.Columns[0].Name);
        Assert.Equal("integer", table.Columns[0].RawType);

        Assert.Equal("TenantId", table.Columns[1].Name);
        Assert.Equal("int", table.Columns[1].RawType);

        Assert.Equal("ConsigneeUserAddress", table.Columns[^1].Name);
        Assert.Equal("nvarchar(50)", table.Columns[^1].RawType);
    }

    [Fact]
    public void ParseColumns2()
    {
        var dal = DAL.Create("Membership");
        var md = dal.Db.CreateMetaData();

        var table = new XTable();
        var sql = """
            CREATE TABLE [PurchaseOrder] (
                [Id] integer NOT NULL PRIMARY KEY AUTOINCREMENT,
                [TenantId] int NOT NULL DEFAULT 0,
                [PurchasingAgent] nvarchar(50),
                [VendorId] int NOT NULL DEFAULT 0,
                [SettlementMethod] int NOT NULL DEFAULT 0,
                [PaymentClause] int NOT NULL DEFAULT 0,
                [PurchaseType] int NOT NULL DEFAULT 0,
                [UserId] nvarchar(50) NOT NULL DEFAULT '0',
                [AuditTime] datetime,
                [OrderNumber] nvarchar(50),
                [OrderType] int NOT NULL DEFAULT 0,
                [OrderStatus] int NOT NULL DEFAULT 0,
                [OrderDate] datetime,
                [DeliveryDate] datetime,
                [ReplyDeliveryDate] datetime,
                [OrderQuantity] int NOT NULL DEFAULT 0,
                [UnitPriceExcludingTax] decimal(53, 0) NOT NULL DEFAULT 0,
                [UnitPrice] decimal(53, 0) NOT NULL DEFAULT 0,
                [TaxIncludedMoney] decimal(53, 0) NOT NULL DEFAULT 0,
                [TaxRate] decimal(53, 0) NOT NULL DEFAULT 0,
                [CreateUserId] int NOT NULL DEFAULT 0,
                [CreateTime] datetime,
                [CreateIP] nvarchar(50),
                [UpdateUserId] int NOT NULL DEFAULT 0,
                [UpdateTime] datetime,
                [UpdateIP] nvarchar(50),
                [Remark] nvarchar(1000),
                [PurchaseOrderNo] nvarchar(50),
                [VendorCode] nvarchar(50),
                [SettlementRemark] nvarchar(50),
                [AttachmentUrl] nvarchar(50),
                [OrderQty] int,
                [ContactPerson] nvarchar(50),
                [ContactNumber] nvarchar(50),
                [AuditStatus] int,
                [OrderSource] int,
                [TaxIncludedMoneyTotal] decimal(53, 0),
                [AuditUserId] int,
                [ConsigneeUser] nvarchar(50),
                [ConsigneeUserTel] nvarchar(50),
                [ConsigneeUserAddress] nvarchar(50)
            )
            """;

        md.Invoke("ParseColumns", table, sql);

        Assert.Equal(41, table.Columns.Count);

        Assert.Equal("Id", table.Columns[0].Name);
        Assert.Equal("integer", table.Columns[0].RawType);

        Assert.Equal("TenantId", table.Columns[1].Name);
        Assert.Equal("int", table.Columns[1].RawType);

        Assert.Equal("ConsigneeUserAddress", table.Columns[^1].Name);
        Assert.Equal("nvarchar(50)", table.Columns[^1].RawType);
    }

    /// <summary>验证 CreateDatabaseSQL 生成的 SQL 包含 IF NOT EXISTS</summary>
    [Fact(DisplayName = "CreateDatabaseSQL应包含IF NOT EXISTS确保幂等")]
    public void CreateDatabaseSQL_ShouldContain_IfNotExists()
    {
        var db = DbFactory.Create(DatabaseType.SQLite);
        var meta = db.CreateMetaData();

        var sql = meta.GetSchemaSQL(DDLSchema.CreateDatabase, "test_db", null);
        Assert.NotNull(sql);
        Assert.Contains("IF NOT EXISTS", sql, StringComparison.OrdinalIgnoreCase);
    }
}