using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NewLife;
using NewLife.Log;
using NewLife.Threading;
using XCode;
using XCode.Cache;
using XCode.DataAccessLayer;
using Xunit;
using XUnitTest.XCode.TestEntity;

namespace XUnitTest.XCode.EntityTests;

/// <summary>实体总数计数策略测试</summary>
[Collection("Database")]
public class EntityCountTests
{
    [Fact(DisplayName = "默认小表同步精确计数")]
    public void SmallTable_DefaultExact()
    {
        var connName = $"Count_Exact_{Guid.NewGuid():N}";
        var dbFile = $"Data\\{connName}.db".GetFullPath();
        try
        {
            Prepare(connName, dbFile, 4);

            var sqls = new List<String>();
            DAL.LocalFilter = s => sqls.Add(s);

            var count = Role2.Meta.Count;

            Assert.True(count > 0, String.Join("\n", sqls));
            Assert.True(sqls.Any(s => s.Contains("Count(*)", StringComparison.OrdinalIgnoreCase)), String.Join("\n", sqls));
        }
        finally
        {
            DAL.LocalFilter = null;
            Role2.Meta.ConnName = null;
            TryDelete(dbFile);
        }
    }

    [Fact(DisplayName = "大表阈值时只走快速计数")]
    public void LargeTable_UsesFastCountOnly()
    {
        var setting = XCodeSetting.Current;
        var oldFloor = setting.FullCountFloor;

        var connName = $"Count_Fast_{Guid.NewGuid():N}";
        var dbFile = $"Data\\{connName}.db".GetFullPath();
        try
        {
            Prepare(connName, dbFile, 4);

            setting.FullCountFloor = 1;

            var sqls = new List<String>();
            DAL.LocalFilter = s => sqls.Add(s);

            var count = Role2.Meta.Count;

            Assert.True(count > 0, String.Join("\n", sqls));
            Assert.DoesNotContain(sqls, s => s.Contains("Count(*)", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(sqls, s => s.Contains("MIN(", StringComparison.OrdinalIgnoreCase) || s.Contains("MAX(", StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            DAL.LocalFilter = null;
            Role2.Meta.ConnName = null;
            setting.FullCountFloor = oldFloor;
            TryDelete(dbFile);
        }
    }

    [Fact(DisplayName = "删除底部数据后主键区间仍可估算")]
    public void IdentityRange_AfterDelete()
    {
        var setting = XCodeSetting.Current;
        var oldFloor = setting.FullCountFloor;

        var connName = $"Count_Range_{Guid.NewGuid():N}";
        var dbFile = $"Data\\{connName}.db".GetFullPath();
        try
        {
            Prepare(connName, dbFile, 4);

            var roles = Role2.FindAll().OrderBy(e => e.Id).ToList();
            Assert.Equal(4, roles.Count);

            roles[0].Delete();

            // 换一个连接名，得到全新会话，清掉进程内计数缓存
            var connName2 = connName + "_2";
            DAL.AddConnStr(connName2, $"Data Source={dbFile}", null, "SQLite");
            Role2.Meta.ConnName = connName2;

            setting.FullCountFloor = 1;

            var count = Role2.Meta.Count;
            Assert.Equal(3, count);
            Assert.Equal(3, Role2.FindCount());
        }
        finally
        {
            DAL.LocalFilter = null;
            Role2.Meta.ConnName = null;
            setting.FullCountFloor = oldFloor;
            TryDelete(dbFile);
        }
    }

    [Fact(DisplayName = "计数诊断日志走调试级别")]
    public void CountLogUsesDebugLevel()
    {
        var connName = $"Count_Log_{Guid.NewGuid():N}";
        var dbFile = $"Data\\{connName}.db".GetFullPath();
        try
        {
            Prepare(connName, dbFile, 2);

            // 换一个连接名得到全新会话，确保首次计数时会输出诊断日志
            var connName2 = connName + "_2";
            DAL.AddConnStr(connName2, $"Data Source={dbFile}", null, "SQLite");
            Role2.Meta.ConnName = connName2;

            var savedLog = XTrace.Log;
            var probe = new LevelProbe();
            try
            {
                XTrace.Log = probe;

                _ = Role2.Meta.Count;
            }
            finally
            {
                XTrace.Log = savedLog;
            }

            // 诊断消息以“类型名.Count”开头，并带本次唯一连接名，避免并行的其它测试干扰
            Assert.Contains(probe.Logs, e => e.Level == LogLevel.Debug && e.Message.Contains("Role2.Count") && e.Message.Contains(connName2));
            Assert.DoesNotContain(probe.Logs, e => e.Level >= LogLevel.Info && e.Message.Contains("Role2.Count") && e.Message.Contains(connName2));

            // 会话计数已缓存，重复访问不应再次输出诊断日志
            probe.Logs.Clear();
            var savedLog2 = XTrace.Log;
            try
            {
                XTrace.Log = probe;

                _ = Role2.Meta.Count;
            }
            finally
            {
                XTrace.Log = savedLog2;
            }

            Assert.DoesNotContain(probe.Logs, e => e.Message.Contains("Role2.Count") && e.Message.Contains(connName2));
        }
        finally
        {
            Role2.Meta.ConnName = null;
            TryDelete(dbFile);
        }
    }

    [Fact(DisplayName = "阈值0时只走快速计数")]
    public void Disabled_UsesFastCountOnly()
    {
        var setting = XCodeSetting.Current;
        var oldFloor = setting.FullCountFloor;

        var connName = $"Count_Disabled_{Guid.NewGuid():N}";
        var dbFile = $"Data\\{connName}.db".GetFullPath();
        try
        {
            Prepare(connName, dbFile, 4);

            setting.FullCountFloor = 0;

            var sqls = new List<String>();
            DAL.LocalFilter = s => sqls.Add(s);

            var count = Role2.Meta.Count;

            Assert.True(count > 0, String.Join("\n", sqls));
            Assert.DoesNotContain(sqls, s => s.Contains("Count(*)", StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            DAL.LocalFilter = null;
            Role2.Meta.ConnName = null;
            setting.FullCountFloor = oldFloor;
            TryDelete(dbFile);
        }
    }

    [Fact(DisplayName = "退避期内不再执行精确计数")]
    public void NextAllowed_SkipsExactCount()
    {
        var connName = $"Count_Backoff_{Guid.NewGuid():N}";
        var dbFile = $"Data\\{connName}.db".GetFullPath();
        var key = "";
        try
        {
            Prepare(connName, dbFile, 4);

            // 换一个连接名，得到全新会话并预置该表的退避状态
            var connName2 = connName + "_2";
            DAL.AddConnStr(connName2, $"Data Source={dbFile}", null, "SQLite");
            Role2.Meta.ConnName = connName2;

            key = $"{connName2}_{Role2.Meta.TableName}_{typeof(Role2).Name}";
            var stat = new CountStat
            {
                RowLimit = 1_000_000,
                InitFloor = XCodeSetting.Current.FullCountFloor,
                NextAllowed = TimerX.Now.AddHours(1),
            };
            DataCache.Current.CountStats[key] = stat;

            var sqls = new List<String>();
            DAL.LocalFilter = s => sqls.Add(s);

            var count = Role2.Meta.Count;

            Assert.Equal(4, count);
            Assert.DoesNotContain(sqls, s => s.Contains("Count(*)", StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            DAL.LocalFilter = null;
            Role2.Meta.ConnName = null;
            if (!key.IsNullOrEmpty()) DataCache.Current.CountStats.Remove(key);
            TryDelete(dbFile);
        }
    }

    [Fact(DisplayName = "整表实体缓存加载后同步行数缓存")]
    public void CacheLoad_RefreshesCount()
    {
        var connName = $"Count_Cache_{Guid.NewGuid():N}";
        var dbFile = $"Data\\{connName}.db".GetFullPath();
        try
        {
            Prepare(connName, dbFile, 4);

            var sqls = new List<String>();
            DAL.LocalFilter = s => sqls.Add(s);

            // 整表缓存会执行 Select * From Role2
            var list = Role2.Meta.Cache.Entities;
            Assert.Equal(4, list.Count);

            sqls.Clear();

            // 行数应直接取自实体缓存，不再查询数据库
            var count = Role2.Meta.Session.LongCount;
            Assert.Equal(4, count);
            Assert.DoesNotContain(sqls, s => s.Contains("Count(*)", StringComparison.OrdinalIgnoreCase) || s.Contains("MIN(", StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            DAL.LocalFilter = null;
            Role2.Meta.ConnName = null;
            TryDelete(dbFile);
        }
    }

    [Fact(DisplayName = "小表已知行数刷新时跳过主键区间估算")]
    public void SmallKnownCount_SkipsIdentityRange()
    {
        var connName = $"Count_SkipFast_{Guid.NewGuid():N}";
        var dbFile = $"Data\\{connName}.db".GetFullPath();
        try
        {
            Prepare(connName, dbFile, 4);

            var session = Role2.Meta.Session;
            Assert.Equal(4, session.LongCount);

            // 模拟计数缓存过期，下一次访问会同步重新计数
            var type = typeof(EntitySession<Role2>);
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            type.GetField("_Count", flags)!.SetValue(session, -2L);
            type.GetField("_NextCount", flags)!.SetValue(session, TimerX.Now.AddMinutes(-1));

            var sqls = new List<String>();
            DAL.LocalFilter = s => sqls.Add(s);

            var count = session.LongCount;

            Assert.Equal(4, count);
            // 已知小表直接使用缓存值，不应该再查 MIN(Id)/MAX(Id)
            Assert.DoesNotContain(sqls, s => s.Contains("MIN(", StringComparison.OrdinalIgnoreCase) || s.Contains("MAX(", StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            DAL.LocalFilter = null;
            Role2.Meta.ConnName = null;
            TryDelete(dbFile);
        }
    }

    [Fact(DisplayName = "非整表实体缓存不覆盖行数缓存")]
    public void FilteredCache_KeepsCount()
    {
        var connName = $"Count_Filtered_{Guid.NewGuid():N}";
        var dbFile = $"Data\\{connName}.db".GetFullPath();
        try
        {
            Prepare(connName, dbFile, 4);

            var count = Role2.Meta.Session.LongCount;
            Assert.Equal(4, count);

            // 只缓存其中一行，不能把它当成整表行数
            Role2.Meta.Cache.FillListMethod = () => Role2.FindAll().Take(1).ToList();
            var list = Role2.Meta.Cache.Entities;
            Assert.Single(list);

            Assert.Equal(4, Role2.Meta.Session.LongCount);
        }
        finally
        {
            Role2.Meta.ConnName = null;
            TryDelete(dbFile);
        }
    }

    [Fact(DisplayName = "缓存说非空但表已被清空时重新计数")]
    public void StaleCount_EmptyTable_Recounts()
    {
        var connName = $"Count_Stale_{Guid.NewGuid():N}";
        var dbFile = $"Data\\{connName}.db".GetFullPath();
        try
        {
            Prepare(connName, dbFile, 4);
            Assert.Equal(4, Role2.Meta.Count);

            var key = $"{connName}_{Role2.Meta.TableName}_{typeof(Role2).Name}";
            Assert.Equal(4, DataCache.Current.Counts[key]);

            // 外部清空数据表后，缓存仍是旧行数
            Role2.Meta.Session.Dal.Execute("Delete From Role2");

            // 换连接名得到全新会话，只有持久化缓存仍是旧值
            var connName2 = connName + "_2";
            DAL.AddConnStr(connName2, $"Data Source={dbFile}", null, "SQLite");
            Role2.Meta.ConnName = connName2;
            DataCache.Current.Counts[$"{connName2}_{Role2.Meta.TableName}_{typeof(Role2).Name}"] = 4;

            var count = Role2.Meta.Count;

            Assert.Equal(0, count);
        }
        finally
        {
            Role2.Meta.ConnName = null;
            TryDelete(dbFile);
        }
    }

    [Fact(DisplayName = "快速统计为0时丢弃非空行数缓存")]
    public void StaleCount_FastCountZero_DropsCache()
    {
        var connName = $"Count_StaleZero_{Guid.NewGuid():N}";
        var dbFile = $"Data\\{connName}.db".GetFullPath();
        var old = XCodeSetting.Current.FullCountFloor;
        try
        {
            Prepare(connName, dbFile, 4);
            Assert.Equal(4, Role2.Meta.Count);

            Role2.Meta.Session.Dal.Execute("Delete From Role2");

            // 关闭同步精确计数，让缓存丢弃后的重新计数仍走快速统计，测试结果不受库类型影响
            XCodeSetting.Current.FullCountFloor = 0;

            // 换连接名得到全新会话，模拟非 SQLite 库的快速统计返回 0
            var connName2 = connName + "_2";
            DAL.AddConnStr(connName2, $"Data Source={dbFile}", null, "SQLite");
            Role2.Meta.ConnName = connName2;

            var session = (EntitySession<Role2>)Role2.Meta.Session;
            session.SetFastCountForTest(() => 0);
            DataCache.Current.Counts[session.CacheKeyForTest] = 4;

            var count = Role2.Meta.Count;
            Assert.Equal(0, count);

            // 旧缓存已被丢弃，重新写入的是真实行数
            Assert.Equal(0, DataCache.Current.Counts[session.CacheKeyForTest]);
        }
        finally
        {
            XCodeSetting.Current.FullCountFloor = old;
            Role2.Meta.ConnName = null;
            TryDelete(dbFile);
        }
    }

    [Fact(DisplayName = "快速统计非0或失败时不丢弃行数缓存")]
    public void StaleCount_FastCountNotZero_KeepsCache()
    {
        var connName = $"Count_StaleKeep_{Guid.NewGuid():N}";
        var dbFile = $"Data\\{connName}.db".GetFullPath();
        try
        {
            Prepare(connName, dbFile, 4);
            Assert.Equal(4, Role2.Meta.Count);

            var session = (EntitySession<Role2>)Role2.Meta.Session;

            // 快速统计允许偏差，非 0 不能证明表已清空
            session.SetFastCountForTest(() => 7);
            Assert.False(session.IsCountStaleForTest(4));

            // 快速统计失败时不作判断
            session.SetFastCountForTest(() => -1);
            Assert.False(session.IsCountStaleForTest(4));

            // 表不存在时无论统计结果如何都要丢弃缓存
            Role2.Meta.Session.Dal.Execute("Drop Table Role2");
            session.SetFastCountForTest(() => 7);
            Assert.True(session.IsCountStaleForTest(4));
        }
        finally
        {
            Role2.Meta.ConnName = null;
            TryDelete(dbFile);
        }
    }

    [Fact(DisplayName = "表被删除后重建时丢弃旧行数缓存")]
    public void DeletedTable_DropsCachedCount()
    {
        var connName = $"Count_Dropped_{Guid.NewGuid():N}";
        var dbFile = $"Data\\{connName}.db".GetFullPath();
        try
        {
            Prepare(connName, dbFile, 4);
            Assert.Equal(4, Role2.Meta.Count);

            // 外部程序删表（模拟另一个进程删库）
            Role2.Meta.Session.Dal.Execute("Drop Table Role2");

            var connName2 = connName + "_2";
            DAL.AddConnStr(connName2, $"Data Source={dbFile}", null, "SQLite");
            Role2.Meta.ConnName = connName2;
            var key = $"{connName2}_{Role2.Meta.TableName}_{typeof(Role2).Name}";
            DataCache.Current.Counts[key] = 4;

            // 表不存在时不做初始化，行数缓存被丢弃，重新计数后为 0
            Role2.Meta.Session.InitData();
            var count = Role2.Meta.Count;

            Assert.Equal(0, count);
        }
        finally
        {
            Role2.Meta.ConnName = null;
            TryDelete(dbFile);
        }
    }
    private static void Prepare(String connName, String dbFile, Int32 rows)
    {
        DAL.AddConnStr(connName, $"Data Source={dbFile}", null, "SQLite");
        Role2.Meta.ConnName = connName;
        Role2.Meta.Session.InitData();

        for (var i = 0; i < rows; i++)
        {
            var entity = new Role2 { Name = $"role_{i}_{Guid.NewGuid():N}" };
            entity.Insert();
        }
    }

    private static void TryDelete(String file)
    {
        try
        {
            if (File.Exists(file)) File.Delete(file);
        }
        catch
        {
            // SQLite 连接可能仍被连接池持有，忽略清理失败
        }
    }

    /// <summary>记录日志级别与内容的探针</summary>
    private sealed class LevelProbe : Logger
    {
        public List<(LogLevel Level, String Message)> Logs { get; } = [];

        public LevelProbe() => Level = LogLevel.All;

        protected override void OnWrite(LogLevel level, String format, params Object?[] args) => Logs.Add((level, Format(format, args)));
    }
}

