using System;
using System.ComponentModel;
using NewLife;
using NewLife.Log;
using NewLife.Security;
using XCode;
using XCode.Membership;
using Xunit;

namespace XUnitTest.XCode.Membership;

/// <summary>用户测试。操作共享 Membership 库，需与其他数据库测试串行，避免并行读写干扰</summary>
[Collection("Database")]
public class UserTests
{
    [Fact]
    public void IndexerStringNullability()
    {
        var user = new User();

        user["Mail"] = null;
        Assert.Null(user.Mail);

        user["Name"] = null;
        Assert.Equal("", user.Name);
    }

    [Fact]
    public void TestRoleIds()
    {
        var user = new User
        {
            Name = Rand.NextString(16),
            RoleIds = ",3,2,1,7,4",
        };
        user.Insert();

        Assert.Equal(1, user.RoleId);
        Assert.Equal(4, user.RoleIds.SplitAsInt().Length);
        Assert.Equal(",2,3,4,7,", user.RoleIds);

        var user2 = User.FindByKey(user.Id);
        Assert.Equal(1, user2.RoleId);
        Assert.Equal(4, user2.RoleIds.SplitAsInt().Length);
        Assert.Equal(",2,3,4,7,", user2.RoleIds);

        user2.RoleIds = "5,3,9,2,";
        user2.Update();

        var user3 = User.FindByKey(user.Id);
        Assert.Equal(1, user3.RoleId);
        Assert.Equal(4, user3.RoleIds.SplitAsInt().Length);
        Assert.Equal(",2,3,5,9,", user3.RoleIds);

        var dal = User.Meta.Session.Dal;
        var str = dal.QuerySingle<String>("select roleIds from user where id=@id", new { id = user.Id });
        Assert.Equal(",2,3,5,9,", str);

        //var ids = dal.QuerySingle<Int32[]>("select roleIds from user where id=@id", new { id = user.Id });
        //Assert.Equal(new[] { 2, 3, 5, 9 }, ids);
    }

    [Fact]
    public void StringLength()
    {
        var user = new User { Name = Rand.NextString(64) };
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => user.Insert());
        Assert.Equal("Name", ex.ParamName);

        // 不依赖当前语言：字段标识与长度限制在英文源文和译文中都保留
        Assert.Contains("Name/名称@User", ex.Message);
        Assert.Contains("50", ex.Message);
    }

    [Fact]
    public void GetOrAdd()
    {
        var name = Rand.NextString(8);
        XTrace.WriteLine("GetOrAdd {0}", name);

        var user = User.GetOrAdd(name, k => User.FindByName(k), k => new User { Name = k });
        Assert.NotNull(user);

        XTrace.WriteLine("GetOrAdd2 {0}", name);

        var user2 = User.GetOrAdd(name, k => User.FindByName(k), k => new User { Name = k });
        Assert.NotNull(user2);
        Assert.Equal(user.Id, user2.Id);

        user.Delete();
    }

    [Fact(DisplayName = "空键返回空，不抛空引用异常")]
    public void GetOrAdd_NullKey()
    {
        String key = null!;

        // 普通查找重载
        var user = User.GetOrAdd(key!, k => User.FindByName(k), k => new User { Name = k });
        Assert.Null(user);

        // 带缓存查找重载
        var user2 = User.GetOrAdd(key!, (k, b) => User.FindByName(k), k => new User { Name = k });
        Assert.Null(user2);

        // 字段重载
        var user3 = User.GetOrAdd("name", key!);
        Assert.Null(user3);
    }

    [Fact]
    public void GetOrAdd3()
    {
        var name = Rand.NextString(8);

        //var u = new User { ["name"] = name };
        //u.Insert();
        //var u = new User();
        //u.SetItem("Name", name);
        //u.Insert();

        XTrace.WriteLine("GetOrAdd {0}", name);

        var user = User.GetOrAdd("name", name);
        Assert.NotNull(user);

        XTrace.WriteLine("GetOrAdd2 {0}", name);

        var user2 = User.GetOrAdd("name", name);
        Assert.NotNull(user2);
        Assert.Equal(user.Id, user2.Id);

        user.Delete();
    }

    [Fact]
    [DisplayName("新用户无角色时自动分配默认角色")]
    public void DefaultRole_WhenNoRoles()
    {
        // 确保默认角色存在
        var role = Role.Add("普通用户", false);
        Assert.NotNull(role);

        var user = new User { Name = Rand.NextString(16) };
        user.Insert();

        try
        {
            // 默认角色为"普通用户"或"游客"
            Assert.True(user.RoleId > 0);
        }
        finally
        {
            user.Delete();
        }
    }

    [Fact]
    [DisplayName("租户上下文下角色列表替代为租户关系角色")]
    public void GetRoleIDs_WithTenantContext_UsesTenantRoles()
    {
        var roleA = Role.Add("租户测试A" + Rand.NextString(4), false, RoleTypes.普通, DataScopes.本部门);
        var roleB = Role.Add("租户测试B" + Rand.NextString(4), false, RoleTypes.普通, DataScopes.本部门);

        var user = new User { Name = Rand.NextString(16), RoleId = roleA.Id };
        user.Insert();

        var tu = new TenantUser { TenantId = 9527, UserId = user.Id, RoleId = roleB.Id, Enable = true };
        tu.Insert();

        try
        {
            // 无租户上下文：返回自有角色
            TenantContext.Current = null!;
            Assert.Equal(new[] { roleA.Id }, user.GetRoleIds());
            Assert.Equal(new[] { roleA.Id }, user.GetOwnRoleIds());

            // 有租户上下文：以租户关系角色替代自有角色
            TenantContext.Current = new TenantContext { TenantId = 9527 };
            Assert.Equal(new[] { roleB.Id }, user.GetRoleIds());
            Assert.Equal(new[] { roleA.Id }, user.GetOwnRoleIds());
        }
        finally
        {
            TenantContext.Current = null!;
            tu.Delete();
            user.Delete();
            roleB.Delete();
            roleA.Delete();
        }
    }

    [Fact]
    [DisplayName("表单创建用户时跳过主键预填")]
    public void CreateForEdit_SkipsPrimaryKeyPrefill()
    {
        using var scope = FilterScope.EnterDataScope(new DataScopeContext { UserId = 100, DepartmentId = 200, DataScope = DataScopes.全部 });
        try
        {
            var user = (User)User.Meta.Factory.Create(true);

            Assert.Equal(0, user.Id);
            Assert.Equal(200, user.DepartmentId);
        }
        finally
        {
            DataScopeContext.Current = null;
        }
    }

    [Fact]
    [DisplayName("数据加载不执行创建预填且实体保持干净")]
    public void LoadData_WithDataScope_KeepsEntityClean()
    {
        var user = new User { Name = Rand.NextString(16) };
        user.Insert();

        using var scope = FilterScope.EnterDataScope(new DataScopeContext { UserId = 2, DepartmentId = 8, DataScope = DataScopes.全部 });
        try
        {
            // 直接走 LoadData，绕过缓存，验证物化过程不会执行创建过滤器
            var list = User.LoadData(User.Meta.Session.Query($"Select * From User Where Id={user.Id}"));

            Assert.Single(list);
            var loaded = list[0];
            Assert.False(((IEntity)loaded).HasDirty);
            Assert.Empty(((IEntity)loaded).Dirtys.GetDictionary());
            Assert.Equal(0, loaded.DepartmentId);
        }
        finally
        {
            DataScopeContext.Current = null;
            user.Delete();
        }
    }
}