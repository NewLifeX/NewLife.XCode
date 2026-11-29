using System;
using System.Data.Common;
using Microsoft.Data.Sqlite;
using NewLife.Model;
using XCode.DataAccessLayer;
using Xunit;

namespace XUnitTest.XCode.DataAccessLayer;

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
}
