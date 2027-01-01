using System.Collections.Generic;
using System.Linq;
using NewLife.Log;
using NewLife.Serialization;
using XCode.DataAccessLayer;
using XCode.Membership;
using Xunit;

namespace XUnitTest.XCode.DataAccessLayer;

[Collection("Database")]
public class DAL_Trace_Tests
{
    [Fact]
    public void Test1()
    {
        var tracer = new DefaultTracer { Log = XTrace.Log };
        DAL.GlobalTracer = tracer;

        // 使用独立角色名，避免碰到初始化数据中被保护的系统角色
        var name = "Trace_" + System.Guid.NewGuid().ToString("N");
        var r = new Role();
        r.Name = name;
        r.Insert();

        var r2 = Role.FindByName(name);
        XTrace.WriteLine("FindByName: {0}", r2.ToJson());

        r.Enable = true;
        r.Update();

        var r3 = Role.Find(Role._.Name == name);
        XTrace.WriteLine("Find: {0}", r3.ToJson());

        r.Delete();

        var n = Role.FindCount();
        XTrace.WriteLine("count={0}", n);

        var bs = tracer.TakeAll();
        Assert.NotNull(bs);
        Assert.True(bs.Length >= 3);

        var keys = bs.Select(e => e.Name).ToArray();
        Assert.Contains("db:Membership:Query:Role", keys);
        Assert.Contains("db:Membership:SelectCount:Role", keys);
        Assert.Contains("db:Membership:Insert:Role", keys);
        Assert.Contains("db:Membership:Update:Role", keys);
        Assert.Contains("db:Membership:Delete:Role", keys);
    }
}