using System;
using System.Collections.Generic;
using System.IO;
using NewLife;
using XCode.DataAccessLayer;
using XCode.Membership;
using Xunit;

namespace XUnitTest.XCode.DataAccessLayer;

/// <summary>SQLite 按上限分批删除测试</summary>
[Collection("Database")]
public class SQLiteDeleteTests : IDisposable
{
    private readonly List<String> _files = [];

    [Fact(DisplayName = "SQLite分批删除SQL按rowid限量并原样保留条件")]
    public void BuildDeleteSql_UsesRowIdSubquery()
    {
        var db = DbFactory.Create(DatabaseType.SQLite)!;

        Assert.Equal("Delete From Role", db.BuildDeleteSql("Role", String.Empty, 0));
        Assert.Equal(
            "Delete From Role Where rowid In (Select rowid From Role Where Name='a' Or Id>3 Limit 2)",
            db.BuildDeleteSql("Role", "Name='a' Or Id>3", 2));

        // 已按方言格式化的表名不重复加引号
        db.NameFormat = NameFormats.Exact;
        Assert.Equal(
            "Delete From [Role] Where rowid In (Select rowid From [Role] Where Id>0 Limit 5)",
            db.BuildDeleteSql("[Role]", "Id>0", 5));

        // 关键字自动格式化，外层删除与子查询使用同一表名
        db.NameFormat = NameFormats.None;
        Assert.Equal(
            "Delete From [Order] Where rowid In (Select rowid From [Order] Where Id>0 Limit 5)",
            db.BuildDeleteSql("Order", "Id>0", 5));
    }

    [Fact(DisplayName = "SQLite受限删除只删上限行并可继续删完")]
    public void BuildDeleteSql_DeletesOnlyLimitedRows()
    {
        var dal = CreateDal("Limit");
        var ss = dal.Session;

        ss.Execute("Create Table [DeleteRows] ([Id] integer Primary Key AutoIncrement, [GroupId] int Not Null, [Name] nvarchar(50) Not Null)");
        for (var i = 0; i < 5; i++) ss.Execute("Insert Into [DeleteRows] ([GroupId], [Name]) Values (1, 'a')");
        for (var i = 0; i < 3; i++) ss.Execute("Insert Into [DeleteRows] ([GroupId], [Name]) Values (2, 'b')");

        var sql = dal.Db.BuildDeleteSql("DeleteRows", "GroupId=1", 2);
        Assert.NotNull(sql);
        Assert.Equal(2, ss.Execute(sql!));
        Assert.Equal(3L, ss.ExecuteScalar<Int64>("Select Count(*) From [DeleteRows] Where GroupId=1"));
        Assert.Equal(3L, ss.ExecuteScalar<Int64>("Select Count(*) From [DeleteRows] Where GroupId=2"));

        // 继续受限删除可删完
        Assert.Equal(2, ss.Execute(dal.Db.BuildDeleteSql("DeleteRows", "GroupId=1", 2)!));
        Assert.Equal(1L, ss.ExecuteScalar<Int64>("Select Count(*) From [DeleteRows] Where GroupId=1"));
        Assert.Equal(1, ss.Execute(dal.Db.BuildDeleteSql("DeleteRows", "GroupId=1", 2)!));
        Assert.Equal(0L, ss.ExecuteScalar<Int64>("Select Count(*) From [DeleteRows] Where GroupId=1"));
        Assert.Equal(3L, ss.ExecuteScalar<Int64>("Select Count(*) From [DeleteRows] Where GroupId=2"));

        // batchSize=0 退回整批删除
        Assert.Equal(3, ss.Execute(dal.Db.BuildDeleteSql("DeleteRows", "GroupId=2", 0)!));
        Assert.Equal(0L, ss.ExecuteScalar<Int64>("Select Count(*) From [DeleteRows]"));

        // 无条件整批删除
        ss.Execute("Insert Into [DeleteRows] ([GroupId], [Name]) Values (3, 'c')");
        ss.Execute("Insert Into [DeleteRows] ([GroupId], [Name]) Values (3, 'c')");
        Assert.Equal(2, ss.Execute(dal.Db.BuildDeleteSql("DeleteRows", String.Empty, 0)!));
        Assert.Equal(0L, ss.ExecuteScalar<Int64>("Select Count(*) From [DeleteRows]"));
    }

    [Fact(DisplayName = "SQLite持久化删除分批累计并在达到上限后停止")]
    public void PersistenceDelete_BatchesAndStopsAtMaximumRows()
    {
        var dal = CreateDal("Batches", 3);
        UseLogDatabase(dal, ss =>
        {
            var cutoff = DateTime.Today.AddDays(-10);
            var oldTime = cutoff.AddDays(-2);
            var newTime = cutoff.AddDays(2);
            var snow = Log.Meta.Factory.Snow;

            for (var i = 0; i < 9; i++) InsertLog(ss, snow.NewId(oldTime.AddMilliseconds(i)), 0, oldTime);
            InsertLog(ss, snow.NewId(oldTime), 10, oldTime);
            InsertLog(ss, snow.NewId(newTime), 0, newTime);

            var persistence = Log.Meta.Factory.Persistence;
            var session = Log.Meta.Session;

            // batchSize=3，maximumRows=4，跨两批删除后必须停止
            Assert.Equal(4, persistence.Delete(session, "CreateUserId=0", 4));
            Assert.Equal(6L, ss.ExecuteScalar<Int64>("Select Count(*) From [Log] Where CreateUserId=0"));
            Assert.Equal(1L, ss.ExecuteScalar<Int64>("Select Count(*) From [Log] Where CreateUserId=10"));
            Assert.Equal(1L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where Id>={snow.GetId(cutoff)}"));

            // maximumRows=0 时继续按批删完剩余数据
            Assert.Equal(6, persistence.Delete(session, "CreateUserId=0", 0));
            Assert.Equal(0L, ss.ExecuteScalar<Int64>("Select Count(*) From [Log] Where CreateUserId=0"));
            Assert.Equal(1L, ss.ExecuteScalar<Int64>("Select Count(*) From [Log] Where CreateUserId=10"));
        });
    }

    [Fact(DisplayName = "SQLite日志保留按系统与用户分离清理并保留近期")]
    public void LogDeleteBefore_SeparatesSystemAndUser()
    {
        var dal = CreateDal("LogSplit");
        UseLogDatabase(dal, ss =>
        {
            var cutoff = DateTime.Today.AddDays(-10);
            var oldTime = cutoff.AddDays(-1);
            var newTime = cutoff.AddDays(1);
            var snow = Log.Meta.Factory.Snow;

            for (var i = 0; i < 3; i++) InsertLog(ss, snow.NewId(oldTime.AddMilliseconds(i)), 0, oldTime);
            InsertLog(ss, snow.NewId(oldTime.AddMilliseconds(4)), -1, oldTime);
            for (var i = 0; i < 3; i++) InsertLog(ss, snow.NewId(oldTime.AddMilliseconds(10 + i)), 100 + i, oldTime);
            InsertLog(ss, snow.NewId(newTime.AddMilliseconds(1)), 0, newTime);
            InsertLog(ss, snow.NewId(newTime.AddMilliseconds(2)), 200, newTime);

            // 系统日志包含 CreateUserId=0 与负值，不影响用户日志和近期日志
            Assert.Equal(4, Log.DeleteSystemBefore(cutoff));
            Assert.Equal(0L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where CreateUserId<=0 And Id<{snow.GetId(cutoff)}"));
            Assert.Equal(4L, ss.ExecuteScalar<Int64>("Select Count(*) From [Log] Where CreateUserId>0"));
            Assert.Equal(2L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where Id>={snow.GetId(cutoff)}"));

            // 只清理历史用户日志，近期日志保留
            Assert.Equal(3, Log.DeleteUserBefore(cutoff));
            Assert.Equal(0L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where Id<{snow.GetId(cutoff)}"));
            Assert.Equal(2L, ss.ExecuteScalar<Int64>("Select Count(*) From [Log]"));
            Assert.Equal(2L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where Id>={snow.GetId(cutoff)}"));
        });
    }

    [Fact(DisplayName = "SQLite日志保留受限清理达到上限即停且保留余下数据")]
    public void LogDeleteBefore_RespectsMaximumRows()
    {
        var dal = CreateDal("LogLimit", 2);
        UseLogDatabase(dal, ss =>
        {
            var cutoff = DateTime.Today.AddDays(-10);
            var oldTime = cutoff.AddDays(-1);
            var newTime = cutoff.AddDays(1);
            var snow = Log.Meta.Factory.Snow;

            for (var i = 0; i < 7; i++) InsertLog(ss, snow.NewId(oldTime.AddMilliseconds(i)), 0, oldTime);
            for (var i = 0; i < 3; i++) InsertLog(ss, snow.NewId(oldTime.AddMilliseconds(10 + i)), 100 + i, oldTime);
            InsertLog(ss, snow.NewId(newTime.AddMilliseconds(1)), 0, newTime);
            InsertLog(ss, snow.NewId(newTime.AddMilliseconds(2)), 200, newTime);

            // batchSize=2，maximumRows=4，删满上限即停，余下仍可查询
            Assert.Equal(4, Log.DeleteSystemBefore(cutoff, 4));
            Assert.Equal(4L, ss.ExecuteScalar<Int64>("Select Count(*) From [Log] Where CreateUserId<=0"));
            Assert.Equal(4L, ss.ExecuteScalar<Int64>("Select Count(*) From [Log] Where CreateUserId>0"));
            Assert.Equal(2L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where Id>={snow.GetId(cutoff)}"));

            // 继续整批清理剩余系统日志
            Assert.Equal(3, Log.DeleteSystemBefore(cutoff, 0));
            Assert.Equal(0L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where CreateUserId<=0 And Id<{snow.GetId(cutoff)}"));
            Assert.Equal(2L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where Id>={snow.GetId(cutoff)}"));

            // 用户日志同样按上限清理，达到上限后余下仍可继续清理
            Assert.Equal(2, Log.DeleteUserBefore(cutoff, 2));
            Assert.Equal(2L, ss.ExecuteScalar<Int64>("Select Count(*) From [Log] Where CreateUserId>0"));
            Assert.Equal(1, Log.DeleteUserBefore(cutoff, 0));
            Assert.Equal(0L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where CreateUserId>0 And Id<{snow.GetId(cutoff)}"));
            Assert.Equal(2L, ss.ExecuteScalar<Int64>("Select Count(*) From [Log]"));
            Assert.Equal(2L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where Id>={snow.GetId(cutoff)}"));
        });
    }

    [Fact(DisplayName = "SQLite日志旧DeleteBefore兼容只清理CreateUserId等于0的历史日志")]
    public void LogDeleteBefore_CompatibilityUsesZeroUserCondition()
    {
        var dal = CreateDal("LogCompat");
        UseLogDatabase(dal, ss =>
        {
            var cutoff = DateTime.Today.AddDays(-10);
            var oldTime = cutoff.AddDays(-1);
            var newTime = cutoff.AddDays(1);
            var snow = Log.Meta.Factory.Snow;

            for (var i = 0; i < 2; i++) InsertLog(ss, snow.NewId(oldTime.AddMilliseconds(i)), 0, oldTime);
            InsertLog(ss, snow.NewId(oldTime.AddMilliseconds(4)), -1, oldTime);
            for (var i = 0; i < 2; i++) InsertLog(ss, snow.NewId(oldTime.AddMilliseconds(10 + i)), 100 + i, oldTime);
            InsertLog(ss, snow.NewId(newTime.AddMilliseconds(1)), 0, newTime);

            // 兼容入口保持历史上的 CreateUserId=0 条件，不清理负值、用户日志和近期日志
            Assert.Equal(2, Log.DeleteBefore(cutoff));
            Assert.Equal(0L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where CreateUserId=0 And Id<{snow.GetId(cutoff)}"));
            Assert.Equal(1L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where CreateUserId=-1 And Id<{snow.GetId(cutoff)}"));
            Assert.Equal(2L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where CreateUserId>0 And Id<{snow.GetId(cutoff)}"));
            Assert.Equal(1L, ss.ExecuteScalar<Int64>($"Select Count(*) From [Log] Where CreateUserId=0 And Id>={snow.GetId(cutoff)}"));
        });
    }

    /// <summary>创建独立的临时 SQLite 测试库</summary>
    /// <param name="suffix">库名后缀</param>
    /// <param name="batchSize">批大小，0 表示使用默认值</param>
    /// <returns>测试数据访问层</returns>
    private DAL CreateDal(String suffix, Int32 batchSize = 0)
    {
        var file = Path.Combine(Path.GetTempPath(), $"xcode_delete_{suffix}_{Guid.NewGuid():N}.db");
        _files.Add(file);

        var connName = $"SQLite_Delete_{suffix}_{Guid.NewGuid():N}";
        DAL.AddConnStr(connName, $"Data Source={file}", null, "SQLite");
        var dal = DAL.Create(connName);
        if (batchSize > 0) dal.Db.BatchSize = batchSize;

        return dal;
    }

    /// <summary>把日志实体临时指向测试库并建表</summary>
    /// <param name="dal">测试数据访问层</param>
    /// <param name="action">测试操作</param>
    private static void UseLogDatabase(DAL dal, Action<IDbSession> action)
    {
        var old = Log.Meta.ConnName;
        Log.Meta.ConnName = dal.ConnName;
        try
        {
            var ss = dal.Session;
            Assert.True(dal.Db.CreateMetaData().CreateTable(Log.Meta.Table.DataTable));
            action(ss);
        }
        finally
        {
            Log.Meta.ConnName = old;
            ClearSqlitePools();
        }
    }

    /// <summary>直接写入一行日志，避免实体过滤器与自动填充干扰测试数据</summary>
    /// <param name="ss">数据库会话</param>
    /// <param name="id">雪花编号</param>
    /// <param name="createUserId">创建用户</param>
    /// <param name="createTime">创建时间</param>
    private static void InsertLog(IDbSession ss, Int64 id, Int32 createUserId, DateTime createTime)
    {
        var table = Log.Meta.Session.FormatedTableName;
        var time = ss.Database.FormatDateTime(createTime);
        ss.Execute($"Insert Into {table} (Id, Category, Action, LinkId, Success, CreateUserId, CreateTime) Values ({id}, 'Test', 'Delete', 0, 1, {createUserId}, {time})");
    }

    /// <summary>清空两种 SQLite 驱动的连接池，释放 Windows 下的文件句柄</summary>
    private static void ClearSqlitePools()
    {
        try { System.Data.SQLite.SQLiteConnection.ClearAllPools(); } catch { }
        try { Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools(); } catch { }
    }

    /// <summary>清理测试过程中创建的临时数据库文件</summary>
    public void Dispose()
    {
        ClearSqlitePools();
        foreach (var file in _files)
        {
            try
            {
                if (File.Exists(file)) File.Delete(file);
            }
            catch
            {
                // 文件被占用时留给系统临时目录清理，不影响测试结论
            }
        }
    }
}
