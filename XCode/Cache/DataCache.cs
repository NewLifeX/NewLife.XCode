using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using NewLife;
using NewLife.Common;
using NewLife.Serialization;
using NewLife.Threading;

namespace XCode.Cache;

/// <summary>运行数据缓存</summary>
public class DataCache
{
    #region 静态
    private static DataCache? _Current;
    /// <summary>当前实例</summary>
    public static DataCache Current => _Current ??= Load();
    #endregion

    #region 属性
    /// <summary>名称</summary>
    public String Name { get; set; } = L.T("XCode data cache, used to speed up entity initialization");
    #endregion

    #region 方法
    private static DataCache Load()
    {
        //var path = Path.GetTempPath().CombinePath(SysConfig.Current.Name);
        // 使用Data数据目录保存缓存数据，某些系统IIS无权访问Temp临时目录
        var path = NewLife.Setting.Current.DataPath;
        var file = path.CombinePath("DataCache.config").GetBasePath();
        var old = @"Config\DataCache.config".GetBasePath();

        if (!File.Exists(file) && File.Exists(old))
        {
            try
            {
                file.EnsureDirectory(true);
                File.Move(old, file);
            }
            catch
            {
                file = old;
            }
        }

        return Load(file, true)!;
    }

    private static void Save(DataCache? data)
    {
        //var path = Path.GetTempPath().CombinePath(SysConfig.Current.Name);
        var path = NewLife.Setting.Current.DataPath;
        var file = path.CombinePath("DataCache.config").GetBasePath();

        if (data != null)
            Save(file, data);
    }

    /// <summary>加载</summary>
    /// <param name="file"></param>
    /// <param name="create"></param>
    /// <returns></returns>
    public static DataCache? Load(String file, Boolean create = false)
    {
        DataCache? data = null;
        if (!file.IsNullOrEmpty() && File.Exists(file))
        {
            // 如果数据损坏，迟点异常
            try
            {
                data = File.ReadAllText(file).ToJsonEntity<DataCache>();
            }
            catch { }
        }

        if (data != null)
        {
            // 反序列化得到的是普通字典，后续会被多个线程并发写入，这里统一归一化为并发字典
            if (data.Counts is not ConcurrentDictionary<String, Int64>)
                data.Counts = new ConcurrentDictionary<String, Int64>(data.Counts ?? new Dictionary<String, Int64>());
            if (data.FieldCache is not ConcurrentDictionary<String, Dictionary<String, String>>)
                data.FieldCache = new ConcurrentDictionary<String, Dictionary<String, String>>(data.FieldCache ?? new Dictionary<String, Dictionary<String, String>>());
            if (data.CountStats is not ConcurrentDictionary<String, CountStat>)
                data.CountStats = new ConcurrentDictionary<String, CountStat>(data.CountStats ?? new Dictionary<String, CountStat>());
        }

        if (data == null && create)
        {
            data = new DataCache();
            data.SaveAsync();
        }

        return data;
    }

    /// <summary>保存</summary>
    /// <param name="file"></param>
    /// <param name="data"></param>
    public static void Save(String file, DataCache data)
    {
        file.EnsureDirectory(true);
        var js = data.ToJson(true);

        try
        {
            File.WriteAllText(file, js, Encoding.UTF8);
        }
        catch (IOException) { }
    }

    private TimerX? _timer;
    /// <summary>异步保存</summary>
    public void SaveAsync()
    {
        _timer ??= new TimerX(s => Save(s as DataCache), this, 100, 10 * 60 * 1000) { Async = true };
        _timer.SetNext(100);
    }
    #endregion

    #region 总记录数
    /// <summary>每个表总记录数</summary>
    public IDictionary<String, Int64> Counts { get; set; } = new ConcurrentDictionary<String, Int64>();

    /// <summary>每个表的计数学习状态。记录精确计数上限、实测吞吐率与退避时间，跨重启保存</summary>
    public IDictionary<String, CountStat> CountStats { get; set; } = new ConcurrentDictionary<String, CountStat>();

    /// <summary>清除指定表的总记录数缓存</summary>
    /// <param name="key">缓存键，等于 <c>{连接名}_{表名}_{实体类名}</c></param>
    /// <remarks>
    /// 行数缓存会随配置文件持久化，但数据表可能被外部程序或另一个进程清空、删表后重建。
    /// 缓存值与真实行数不一致时，依赖行数判断“是否已初始化”的逻辑会跳过初始化，
    /// 因此丢弃该表的行数缓存，让下一次访问重新查询真实行数。
    /// <para>计数学习状态记录实测吞吐率与退避时间，与行数无关，重建表后仍然有效，不予清理。</para>
    /// </remarks>
    public void ClearCount(String key)
    {
        if (key.IsNullOrEmpty()) return;

        if (Counts.Remove(key)) SaveAsync();
    }
    #endregion

    #region 字段缓存
    /// <summary>字段缓存，每个缓存项的值</summary>
    public IDictionary<String, Dictionary<String, String>> FieldCache { get; set; } = new ConcurrentDictionary<String, Dictionary<String, String>>();
    #endregion
}