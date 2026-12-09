using System.Collections.Concurrent;
using System.Data.Common;
using NewLife;
using NewLife.Collections;
using NewLife.Reflection;

namespace XCode.DataAccessLayer;

/// <summary>数据库工厂</summary>
public static class DbFactory
{
    #region 静态构造
    static DbFactory()
    {
        Register<SQLite>(DatabaseType.SQLite);
        Register<MySql>(DatabaseType.MySql);
        Register<Oracle>(DatabaseType.Oracle);
        Register<SqlServer>(DatabaseType.SqlServer);
        Register<PostgreSQL>(DatabaseType.PostgreSQL);
        Register<DaMeng>(DatabaseType.DaMeng);
        Register<DB2>(DatabaseType.DB2);
        Register<TDengine>(DatabaseType.TDengine);
        Register<Hana>(DatabaseType.Hana);
        Register<KingBase>(DatabaseType.KingBase);
        Register<HighGo>(DatabaseType.HighGo);
        Register<IRIS>(DatabaseType.IRIS);
        Register<VastBase>(DatabaseType.VastBase);
        Register<InfluxDB>(DatabaseType.InfluxDB);
        Register<NovaDb>(DatabaseType.NovaDb);
        Register<ClickHouse>(DatabaseType.ClickHouse);
        Register<DuckDB>(DatabaseType.DuckDB);
        Register<MongoDB>(DatabaseType.MongoDB);
        Register<SonnetDB>(DatabaseType.SonnetDB);
        Register<Presto>(DatabaseType.Presto);
        Register<Trino>(DatabaseType.Trino);
        Register<Snowflake>(DatabaseType.Snowflake);
        Register<Vertica>(DatabaseType.Vertica);
        Register<Ase>(DatabaseType.Ase);
        Register<Teradata>(DatabaseType.Teradata);
        Register<YashanDB>(DatabaseType.YashanDB);
        Register<MonetDB>(DatabaseType.MonetDB);
        Register<Spanner>(DatabaseType.Spanner);
        Register<OpenTSDB>(DatabaseType.OpenTSDB);
        Register<IoTDB>(DatabaseType.IoTDB);
        Register<Prometheus>(DatabaseType.Prometheus);
        Register<NetworkDb>(DatabaseType.Network);
        Register<Firebird>(DatabaseType.Firebird);
        //Register<Access>(DatabaseType.Access);
        //Register<SqlCe>(DatabaseType.SqlCe);
    }
    #endregion

    #region 提供者
    private static readonly IDictionary<DatabaseType, IDatabase> _dbs = new NullableDictionary<DatabaseType, IDatabase>();
    /// <summary>注册数据库提供者</summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dbType"></param>
    public static void Register<T>(DatabaseType dbType) where T : IDatabase, new() => _dbs[dbType] = new T();

    /// <summary>注册数据库提供者实例。外部程序集可通过该入口接入自定义数据库</summary>
    /// <param name="db">数据库提供者</param>
    public static void Register(IDatabase db)
    {
        if (db == null) throw new ArgumentNullException(nameof(db));

        _dbs[db.Type] = db;
    }

    /// <summary>注册数据库提供者类型。外部程序集可通过该入口接入自定义数据库</summary>
    /// <param name="type">数据库提供者类型，必须实现 <see cref="IDatabase"/> 且具有无参构造函数</param>
    public static void Register(Type type)
    {
        if (type == null) throw new ArgumentNullException(nameof(type));
        if (!typeof(IDatabase).IsAssignableFrom(type)) throw new ArgumentException(L.T("Type [{0}] does not implement [{1}].", type.FullName, nameof(IDatabase)), nameof(type));

        if (type.CreateInstance() is not IDatabase db) throw new ArgumentException(L.T("Unable to create database provider [{0}].", type.FullName), nameof(type));

        Register(db);
    }

    /// <summary>根据数据库类型创建提供者</summary>
    /// <param name="dbType"></param>
    /// <returns></returns>
    public static IDatabase? Create(DatabaseType dbType) => _dbs[dbType]?.GetType().CreateInstance() as IDatabase;

    /// <summary>根据名称获取默认提供者</summary>
    /// <param name="dbType"></param>
    /// <returns></returns>
    internal static IDatabase? GetDefault(Type dbType) => _dbs.Values.FirstOrDefault(e => e.GetType() == dbType);

    internal static IDatabase? GetDefault(DatabaseType dbType) => _dbs[dbType];
    #endregion

    #region 工厂注册
    private static readonly ConcurrentDictionary<DatabaseType, DbProviderFactory> _factoryRegistry = [];

    /// <summary>注册数据库驱动工厂。注册后优先于驱动自动加载与反射，适合 NativeAOT/裁剪场景</summary>
    /// <remarks>
    /// NativeAOT 下无法反射创建驱动工厂，可由应用在启动时手工注册：
    /// <code>
    /// DbFactory.RegisterFactory(DatabaseType.SQLite, Microsoft.Data.Sqlite.SqliteFactory.Instance);
    /// DbFactory.RegisterFactory(DatabaseType.PostgreSQL, Npgsql.NpgsqlFactory.Instance);
    /// </code>
    /// </remarks>
    /// <param name="dbType">数据库类型</param>
    /// <param name="factory">提供者工厂实例</param>
    public static void RegisterFactory(DatabaseType dbType, DbProviderFactory factory)
    {
        if (factory == null) throw new ArgumentNullException(nameof(factory));

        _factoryRegistry[dbType] = factory;
    }

    /// <summary>注销数据库驱动工厂</summary>
    /// <param name="dbType">数据库类型</param>
    /// <returns>是否注销成功</returns>
    public static Boolean UnregisterFactory(DatabaseType dbType) => _factoryRegistry.TryRemove(dbType, out _);

    /// <summary>获取已注册的数据库驱动工厂</summary>
    /// <param name="dbType">数据库类型</param>
    /// <returns>提供者工厂；未注册时返回 null</returns>
    public static DbProviderFactory? GetRegisteredFactory(DatabaseType dbType) => _factoryRegistry.TryGetValue(dbType, out var factory) ? factory : null;
    #endregion

    #region 方法
    /// <summary>从提供者和连接字符串猜测数据库处理器</summary>
    /// <param name="connStr"></param>
    /// <param name="provider"></param>
    /// <returns></returns>
    public static Type GetProviderType(String connStr, String? provider)
    {
        // 尝试从连接字符串获取优先提供者
        if (!connStr.IsNullOrWhiteSpace())
        {
            var builder = new ConnectionStringBuilder(connStr);
            if (builder.TryGetValue("provider", out var prv))
            {
                foreach (var item in _dbs)
                {
                    if (item.Value.Support(prv)) return item.Value.GetType();
                }
            }
        }

        // 尝试解析提供者
        if (!provider.IsNullOrEmpty())
        {
            var n = 0;
            foreach (var item in _dbs)
            {
                n++;

                if (item.Value.Support(provider)) return item.Value.GetType();
            }

            if (DAL.Debug) DAL.WriteLog("Unable to recognize {1} among {0} default database providers!", n, provider);

            // 注册外部提供者
            var type = provider.GetTypeEx();
            if (type != null)
            {
                if (type.CreateInstance() is IDatabase db) _dbs[db.Type] = db;

                return type;
            }
        }

        // 默认SQLite
        return _dbs[DatabaseType.SQLite].GetType();
    }
    #endregion
}