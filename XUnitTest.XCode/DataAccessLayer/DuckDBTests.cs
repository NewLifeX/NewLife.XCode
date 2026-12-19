using System;
using System.IO;
using System.Linq;
using System.Reflection;
using NewLife;
using NewLife.Log;
using NewLife.UnitTest;
using XCode;
using XCode.DataAccessLayer;
using Xunit;

namespace XUnitTest.XCode.DataAccessLayer;

/// <summary>DuckDB 数据库测试。DuckDB 是嵌入式 OLAP 数据库，类似 SQLite 的文件架构</summary>
[TestCaseOrderer("NewLife.UnitTest.PriorityOrderer", "NewLife.UnitTest")]
public class DuckDBTests
{
    private static String _ConnStr = "Data Source=Data/duckdb_test.duckdb";
    private static readonly Lazy<Boolean> _nativeAvailable = new(ProbeNative);

    // 缺少原生驱动时只跳过嵌入式数据库用例；方言与格式检查仍须执行
    private static void EnsureNative(String name)
    {
        if (_nativeAvailable.Value) return;

        // xUnit v2 不识别运行期 SkipException，测试必须在 CI 的 DuckDB 分组过滤器中显式跳过
        var entry = typeof(DuckDBTests).GetField(name)!;
        var skip = entry.GetCustomAttributes().OfType<FactAttribute>().FirstOrDefault()?.Skip;
        if (!skip.IsNullOrEmpty())
        {
            XTrace.WriteLine("DuckDB 原生驱动不可用，跳过 {0}：{1}", name, skip);
            return;
        }

        // 非 CI 直接过滤单个方法时，驱动缺失不再误报为 SQL 解析或数据库异常
        Assert.Fail($"缺少 DuckDB 原生驱动；请排除 DuckDBTests.{name} 或安装对应平台的驱动");
    }

    private static Boolean ProbeNative()
    {
        try
        {
            var db = DbFactory.Create(DatabaseType.DuckDB);
            using var conn = db.Factory.CreateConnection();
            if (conn == null) return false;
            conn.ConnectionString = "Data Source=:memory:";
            conn.Open();
            conn.Close();
            return true;
        }
        catch (DllNotFoundException) { return false; }
        catch (TypeInitializationException ex) when (ex.InnerException is DllNotFoundException) { return false; }
        catch (BadImageFormatException) { return false; }
    }

    public DuckDBTests()
    {
        var f = "Config\\duckdb.config".GetFullPath();
        if (File.Exists(f))
            _ConnStr = File.ReadAllText(f);
        else
            File.WriteAllText(f.EnsureDirectory(true), _ConnStr);
    }

    [TestOrder(0)]
    [Fact]
    public void InitTest()
    {
        var db = DbFactory.Create(DatabaseType.DuckDB);
        Assert.NotNull(db);
        Assert.Equal(DatabaseType.DuckDB, db.Type);

        XTrace.WriteLine("DuckDB Provider Type: {0}", db.GetType().FullName);
    }

    [TestOrder(10)]
    [Fact(Skip = "缺少 DuckDB 原生驱动时由 CI 分组跳过；有驱动时运行真实连接")]
    public void ConnectTest()
    {
        EnsureNative(nameof(ConnectTest));
        var db = DbFactory.Create(DatabaseType.DuckDB);
        var factory = db.Factory;
        Assert.NotNull(factory);

        var conn = factory.CreateConnection();
        conn.ConnectionString = "Data Source=:memory:";
        conn.Open();

        XTrace.WriteLine("DuckDB connected, version={0}", conn.ServerVersion);
        conn.Close();
    }

    [TestOrder(20)]
    [Fact(Skip = "缺少 DuckDB 原生驱动时由 CI 分组跳过；有驱动时运行真实会话")]
    public void DALTest()
    {
        EnsureNative(nameof(DALTest));
        DAL.AddConnStr("sysDuckDB", _ConnStr, null, "DuckDB");
        var dal = DAL.Create("sysDuckDB");
        Assert.NotNull(dal);
        Assert.Equal("sysDuckDB", dal.ConnName);
        Assert.Equal(DatabaseType.DuckDB, dal.DbType);

        var db = dal.Db;
        var connstr = db.ConnectionString;
        XTrace.WriteLine("ConnectionString: {0}", connstr);
    }

    [TestOrder(30)]
    [Fact(Skip = "缺少 DuckDB 原生驱动时由 CI 分组跳过；有驱动时运行真实元数据")]
    public void MetaTest()
    {
        EnsureNative(nameof(MetaTest));
        DAL.AddConnStr("sysDuckDB", _ConnStr, null, "DuckDB");
        var dal = DAL.Create("sysDuckDB");

        // 每次运行使用干净的库文件，避免上次遗留
        dal.Execute("DROP TABLE IF EXISTS test_table");
        dal.Execute("CREATE TABLE test_table (id INTEGER PRIMARY KEY, name VARCHAR)");
        dal.Execute("INSERT INTO test_table VALUES (1, 'hello')");

        var tables = dal.Tables;
        Assert.NotNull(tables);
        Assert.True(tables.Count > 0);

        var table = dal.Tables.FirstOrDefault(t => t.TableName.EqualIgnoreCase("test_table"));
        Assert.NotNull(table);

        dal.Execute("DROP TABLE test_table");
    }

    [Fact]
    public void SupportTest()
    {
        var db = DbFactory.Create(DatabaseType.DuckDB);
        Assert.True(db.Support("DuckDB"));
        Assert.True(db.Support("duckdb.net.data"));
        Assert.False(db.Support("SqlServer"));
    }

    [Fact]
    public void FormatKeyWordTest()
    {
        var db = DbFactory.Create(DatabaseType.DuckDB) as DbBase;
        Assert.NotNull(db);

        var result = db.FormatKeyWord("TableName");
        Assert.Equal("\"TableName\"", result);

        var result2 = db.FormatKeyWord("\"AlreadyQuoted\"");
        Assert.Equal("\"AlreadyQuoted\"", result2);
    }

    [Fact]
    public void FormatValueTest()
    {
        var db = DbFactory.Create(DatabaseType.DuckDB) as DbBase;
        Assert.NotNull(db);

        var table = DAL.CreateTable();
        var col = table.CreateColumn();
        col.DataType = typeof(Boolean);

        var trueVal = db.FormatValue(col, true);
        Assert.Equal("true", trueVal);

        var falseVal = db.FormatValue(col, false);
        Assert.Equal("false", falseVal);
    }

    [Fact]
    public void FormatDateTimeTest()
    {
        var db = DbFactory.Create(DatabaseType.DuckDB) as DbBase;
        Assert.NotNull(db);

        var table = DAL.CreateTable();
        var col = table.CreateColumn();
        col.DataType = typeof(DateTime);

        var dt = new DateTime(2026, 7, 1, 12, 0, 0);
        var result = db.FormatDateTime(col, dt);
        Assert.Contains("TIMESTAMP", result);
        Assert.Contains("2026-07-01 12:00:00", result);
    }

    [Fact]
    public void PageSplitTest()
    {
        var db = DbFactory.Create(DatabaseType.DuckDB);

        var sql = db.PageSplit("SELECT * FROM test", 0, 10, null);
        Assert.Contains("limit 10", sql);

        var sql2 = db.PageSplit("SELECT * FROM test", 10, 10, null);
        Assert.Contains("offset 10 limit 10", sql2);
    }

    [Fact]
    public void StringConcatTest()
    {
        var db = DbFactory.Create(DatabaseType.DuckDB) as DbBase;
        Assert.NotNull(db);

        var result = db.StringConcat("a", "b");
        Assert.Equal("a||b", result);
    }
}
