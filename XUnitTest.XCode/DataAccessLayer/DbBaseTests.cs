using System;
using System.Data.Common;
using Microsoft.Data.Sqlite;
using NewLife.Model;
using XCode.DataAccessLayer;
using Xunit;

namespace XUnitTest.XCode.DataAccessLayer;

// 与其它数据层用例同集合串行执行：工厂注册会写入进程级注册表，避免与并行用例互相干扰
[Collection("Database")]
public class DbBaseTests
{
    static DbBaseTests()
    {
        DAL.WriteLog("Init DbBaseTests");
    }

    [Theory]
    [InlineData("Name", "name")]
    [InlineData("NickName", "nick_name")]
    [InlineData("Id", "id")]
    [InlineData("id", "id")]
    [InlineData("ProductID", "product_id")]
    [InlineData("CreateIP", "create_ip")]
    //[InlineData("IPStart", "ip_start")]
    [InlineData("RoleId", "role_id")]
    [InlineData("RoleIds", "role_ids")]
    [InlineData("LastLoginIP", "last_login_ip")]
    public void FormatUnderlineName(String name, String result)
    {
        var table = ObjectContainer.Current.GetService<IDataTable>();
        table.Name = name;
        table.TableName = name;

        var db = DbFactory.Create(DatabaseType.SQLite);
        db.NameFormat = NameFormats.Underline;

        var rs = db.FormatName(table);
        Assert.Equal(result, rs);
    }

    [Fact]
    public void FormatUnderlineName2()
    {
        var table = ObjectContainer.Current.GetService<IDataTable>();
        table.Name = "OAuthConfig";
        table.TableName = "OAuthConfig";

        var db = DbFactory.Create(DatabaseType.SQLite);
        db.NameFormat = NameFormats.Underline;

        var rs = db.FormatName(table);
        Assert.Equal("oauth_config", rs);
    }

    [Fact]
    [System.ComponentModel.Description("只读工厂缓存不能阻止后续创建，避免能力探测把实例锁死为无驱动")]
    public void GetFactory_CacheRead_DoesNotBlockCreation()
    {
        var db = new CacheReadDatabase();

        // 能力探测等场景只读缓存，此时尚未创建工厂
        Assert.Null(db.ReadFactory());

        // 正式使用时必须能够创建并缓存工厂
        var factory = db.Factory;
        Assert.NotNull(factory);
        Assert.Same(factory, db.ReadFactory());
    }

    private sealed class CacheReadDatabase : DbBase
    {
        public override DatabaseType Type => DatabaseType.None;

        public DbProviderFactory? ReadFactory() => GetFactory(false);

        protected override DbProviderFactory? CreateFactory() => SqliteFactory.Instance;

        protected override IDbSession OnCreateSession() => throw new NotSupportedException();

        protected override IMetaData OnCreateMetaData() => throw new NotSupportedException();

        public override String PageSplit(String sql, Int64 startRowIndex, Int64 maximumRows, String? keyColumn) => throw new NotSupportedException();
    }

    [Fact]
    [System.ComponentModel.Description("注册的驱动工厂优先于反射创建，未注册时返回 null")]
    public void RegisterFactory_PrecedesCreateFactory()
    {
        // 使用进程内工厂缓存为空的 SQLite 数据库实例；注册后 GetFactory 应优先命中注册实例而不是 CreateFactory
        var dbType = DatabaseType.SQLite;
        Assert.False(DbFactory.UnregisterFactory(dbType));
        Assert.Null(DbFactory.GetRegisteredFactory(dbType));

        var db = new RegistryProbeDatabase();
        Assert.NotSame(SqliteFactory.Instance, db.ReadFactory());

        try
        {
            DbFactory.RegisterFactory(dbType, SqliteFactory.Instance);
            Assert.Same(SqliteFactory.Instance, DbFactory.GetRegisteredFactory(dbType));

            // 新建实例直接命中注册实例，CreateFactory 不会再被调用
            var db2 = new RegistryProbeDatabase();
            Assert.Same(SqliteFactory.Instance, db2.ReadFactory());
            Assert.False(db2.Created);
        }
        finally
        {
            DbFactory.UnregisterFactory(dbType);
        }

        Assert.Null(DbFactory.GetRegisteredFactory(dbType));
    }

    /// <summary>工厂注册探针：CreateFactory 返回 SQLite 工厂并记录是否被调用</summary>
    private sealed class RegistryProbeDatabase : DbBase
    {
        public override DatabaseType Type => DatabaseType.SQLite;

        /// <summary>CreateFactory 是否被调用</summary>
        public Boolean Created { get; private set; }

        public DbProviderFactory? ReadFactory() => GetFactory(false);

        protected override DbProviderFactory? CreateFactory()
        {
            Created = true;
            return SqliteFactory.Instance;
        }

        protected override IDbSession OnCreateSession() => throw new NotSupportedException();

        protected override IMetaData OnCreateMetaData() => throw new NotSupportedException();

        public override String PageSplit(String sql, Int64 startRowIndex, Int64 maximumRows, String? keyColumn) => throw new NotSupportedException();
    }
}
