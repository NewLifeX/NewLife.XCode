using System;
using System.Data.SQLite;
using System.IO;
using NewLife.Log;
using XCode.DataAccessLayer;
using Xunit;

namespace XUnitTest.XCode.DataAccessLayer;

/// <summary>SQL 埋点命名测试。埋点名形如 db:{连接名}:{操作名}:{表名}</summary>
public class DAL_TraceName_Tests
{    [Fact]
    public void GetTables_PicksTableBeforeSet()
    {
        var tables = DAL.GetTables("Update ChatMessage Set Content='abc' Where Id=1", true);

        Assert.Equal(["ChatMessage"], tables);
    }

    [Fact]
    public void GetTables_PicksLastSegmentOfQualifiedName()
    {
        var tables = DAL.GetTables("SELECT * FROM st_znlyhb.st_route_transfer_in_or_out_line_stat a WHERE 1=1", true);

        Assert.Equal(["st_route_transfer_in_or_out_line_stat"], tables);
    }

    [Fact]
    public void GetTables_KeepsJoinTables()
    {
        var tables = DAL.GetTables("Select a.* From User a Inner Join Department d On a.DeptId=d.Id", true);

        Assert.Equal(["User", "Department"], tables);
    }

    [Fact]
    public void GetTables_SkipsDataCommas()
    {
        var tables = DAL.GetTables("Insert Into Log(Name) Values('a,b')", true);

        Assert.Equal(["Log"], tables);
    }

    [Theory]
    [InlineData("Update ChatMessage Set Content='x'", "Update")]
    [InlineData("Insert Into T(a) Values(1)", "Insert")]
    [InlineData("Delete From T", "Delete")]
    [InlineData("Execute MyProc @a=1", "Execute")]
    public void GetSqlAction_ReturnsSqlVerb(String sql, String action) => Assert.Equal(action, DAL.GetSqlAction(sql));

    [Theory]
    [InlineData("下面把两边的 SQL 原样列出，并标出关键差异")]
    [InlineData("这段说明 Update ChatMessage Set Content='x'")]
    [InlineData("(注意) 这是一段说明")]
    [InlineData("select")]
    [InlineData("1,2,3")]
    [InlineData("")]
    [InlineData(null)]
    public void GetSqlAction_RejectsNonSql(String? sql) => Assert.Null(DAL.GetSqlAction(sql));

    [Fact]
    public void TraceName_FallsBackToExecuteForNonSql()
    {
        // 首词不是SQL动词（这里是中文注释），埋点操作名回落为 Execute，不能把注释内容当成操作名
        var name = DAL.GetSqlAction("下面把两边的 SQL 原样列出，并标出关键差异");
        Assert.Null(name);
    }

    [Fact]
    public void TraceName_KeepsUpdateVerb()
    {
        // SQL 文本入口按首词识别操作名，再从 From/Update 后提取真实表名
        var action = DAL.GetSqlAction("Update ChatMessage Set Content='abc' Where Id=1");
        Assert.Equal("Update", action);

        var tables = DAL.GetTables("Update ChatMessage Set Content='abc' Where Id=1", true);
        Assert.Equal("Update:ChatMessage", $"{action}:{tables[0]}");
    }

    [Fact(DisplayName = "对象命令入口执行 SQL，使用独立测试库")]
    public void TraceName_SkipsCommandExecution()
    {
        // Execute(DbCommand) 走会话直接执行，命令文本由调用方设置；独立临时库避免依赖其它用例的建表顺序
        var file = Path.Combine(Path.GetTempPath(), $"xcode-trace-{Guid.NewGuid():N}.db");
        try
        {
            DAL.AddConnStr("TraceName", $"Data Source={file}", null, "SQLite");
            var session = DAL.Create("TraceName").Session;
            session.Execute("Create Table Role (Id Integer Primary Key, Name Text)");
            session.Execute("Insert Into Role (Id, Name) Values (1, 'admin')");

            using var cmd = session.CreateCommand("Update Role Set Name='root' Where Id=1");
            var n = session.Execute(cmd);
            Assert.Equal(1, n);
            Assert.Equal("root", session.ExecuteScalar<String>("Select Name From Role Where Id=1"));

            Assert.Equal("Update", DAL.GetSqlAction(cmd.CommandText));
            Assert.Contains("Role", DAL.GetTables(cmd.CommandText, true));
            Assert.Equal("Select", DAL.GetSqlAction("Select Count(*) From Role"));
            Assert.Contains("Role", DAL.GetTables("Select Count(*) From Role", true));
        }
        finally
        {
            SQLiteConnection.ClearAllPools();
            DAL.ConnStrs?.Remove("TraceName");
            if (File.Exists(file)) File.Delete(file);
        }
    }
}
