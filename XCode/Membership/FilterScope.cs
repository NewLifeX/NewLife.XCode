using System;
using System.Collections.Generic;

namespace XCode.Membership;

/// <summary>过滤作用域种类</summary>
public enum FilterKinds
{
    /// <summary>租户隔离</summary>
    Tenant,

    /// <summary>行级数据权限（用户/部门）</summary>
    DataScope,
}

/// <summary>过滤作用域。决定租户过滤与数据权限过滤是否生效</summary>
/// <remarks>
/// <b>过滤器默认不生效</b>：未进入作用域时不追加条件，后台任务不会因为异步线程残留的租户上下文被隐式收窄。
/// <para>两条职责分开：「选择身份」由 <c>TenantContext.Current</c> / <c>DataScopeContext.Current</c> 承载，「是否启用过滤」由本类承载。
/// <see cref="EnterTenant(Int32)"/> 同时做两件事；只想打开开关而不改身份时用 <see cref="EnterTenantFilter"/>。</para>
/// <para>Web 请求边界使用 <see cref="EnterTenant(Int32)"/> + <see cref="EnterDataScope(DataScopeContext?)"/>；后台任务需要按租户处理时显式进入作用域，宿主/跨租户场景需 <see cref="EnterTenant(Int32)"/> 配合 <see cref="EnterDataScope(DataScopeContext?)"/> 打开数据权限开关，否则只启用了租户过滤。</para>
/// <para>缓存加载、整表预热等需要读取全部原始数据的场景用 <see cref="ExitAll"/>；其余过滤器（时间、用户等填充）照常执行。</para>
/// </remarks>
public static class FilterScope
{
#if NET45
    private static readonly System.Threading.ThreadLocal<FilterKinds[]> _kinds = new();
#else
    private static readonly System.Threading.AsyncLocal<FilterKinds[]> _kinds = new();
#endif
    #region 属性
    /// <summary>本次操作已判定是否生效的上下文键</summary>
    internal const String TenantDecidedKey = "TenantFilter_Decided";

    /// <summary>数据权限过滤器本次操作判定键</summary>
    internal const String DataScopeDecidedKey = "DataScopeFilter_Decided";

    /// <summary>当前已启用的过滤种类</summary>
    internal static FilterKinds[] Current => _kinds.Value ?? [];
    #endregion

    #region 判断
    /// <summary>指定种类的过滤器当前是否生效</summary>
    /// <param name="kind">过滤种类</param>
    /// <returns></returns>
    public static Boolean IsActive(FilterKinds kind) => (_kinds.Value ?? []).Contains(kind);

    /// <summary>租户过滤是否生效</summary>
    public static Boolean IsTenantActive => IsActive(FilterKinds.Tenant);

    /// <summary>数据权限过滤是否生效</summary>
    public static Boolean IsDataScopeActive => IsActive(FilterKinds.DataScope);

    /// <summary>当前是否处于任何过滤作用域内</summary>
    public static Boolean IsAnyActive => (_kinds.Value ?? []).Length > 0;
    #endregion

    #region 进入
    /// <summary>进入租户作用域并切换租户身份</summary>
    /// <param name="tenantId">租户编号。大于0按该租户隔离；0为宿主，可见全部租户数据；负数无效</param>
    /// <returns>释放即退出作用域并恢复进入前的租户上下文</returns>
    /// <remarks>需要只打开开关、沿用当前租户时改用 <see cref="EnterTenantFilter"/>。</remarks>
    public static IDisposable EnterTenant(Int32 tenantId = 0)
    {
        if (tenantId < 0) throw new ArgumentOutOfRangeException(nameof(tenantId), tenantId, "Tenant id cannot be negative. Use 0 for the host scope.");

        return Enter([FilterKinds.Tenant], tenantId, true, null);
    }

    /// <summary>只启用租户过滤，不改变当前租户身份</summary>
    /// <returns>释放即退出作用域</returns>
    /// <remarks>用于 Web 中间件等"租户身份已由上游设置好、这里只需打开过滤"的场景。</remarks>
    public static IDisposable EnterTenantFilter() => Enter([FilterKinds.Tenant], 0, false, null);

    /// <summary>进入数据权限作用域</summary>
    /// <param name="context">数据权限上下文。不为 null 时写入 DataScopeContext.Current；为 null 时沿用已有上下文，没有则按当前登录用户创建</param>
    /// <returns>释放即退出作用域</returns>
    public static IDisposable EnterDataScope(DataScopeContext? context) => Enter([FilterKinds.DataScope], 0, false, context);

    /// <summary>进入租户与数据权限作用域，Web 请求边界使用</summary>
    /// <param name="tenantId">租户编号。大于0按该租户隔离；0为宿主，可见全部租户数据；负数无效</param>
    /// <param name="context">数据权限上下文。不为 null 时写入 DataScopeContext.Current；为 null 时沿用已有上下文，没有则按当前登录用户创建</param>
    /// <returns>释放即退出全部作用域</returns>
    /// <remarks>租户身份先写入再创建上下文，因为角色解析依赖租户上下文；不需要数据权限时改用 <see cref="EnterTenant(Int32)"/>。</remarks>
    public static IDisposable EnterAll(Int32 tenantId, DataScopeContext? context = null)
    {
        if (tenantId < 0) throw new ArgumentOutOfRangeException(nameof(tenantId), tenantId, "Tenant id cannot be negative. Use 0 for the host scope.");

        return Enter([FilterKinds.Tenant, FilterKinds.DataScope], tenantId, true, context);
    }
    #endregion

    #region 退出
    /// <summary>租户与数据权限过滤当前均未启用。测试与缓存加载可用它断言"读到了全部原始数据"</summary>
    public static Boolean IsBypassed => !IsTenantActive && !IsDataScopeActive;

    /// <summary>退出指定种类的作用域，释放时恢复</summary>
    /// <param name="kinds">要退出的种类</param>
    /// <returns>释放即恢复原有作用域</returns>
    /// <remarks>只移除"是否启用"的开关，不修改租户与数据权限上下文。未进入过作用域时调用为空操作。</remarks>
    public static IDisposable Exit(params FilterKinds[] kinds)
    {
        var oldKinds = _kinds.Value;
        var list = (oldKinds ?? []).Where(e => !kinds.Contains(e)).ToArray();
        _kinds.Value = list; //! 故意允许空集合：退出后视为未进入任何作用域

        return new ScopeToken(() => _kinds.Value = oldKinds!);
    }

    /// <summary>退出全部作用域，释放时恢复</summary>
    /// <returns>释放即恢复原有作用域</returns>
    public static IDisposable ExitAll() => Exit(FilterKinds.Tenant, FilterKinds.DataScope);
    #endregion

    #region 辅助
    private static IDisposable Enter(FilterKinds[] kinds, Int32 tenantId, Boolean switchIdentity, DataScopeContext? context)
    {
        var oldKinds = _kinds.Value;
        var oldTenant = TenantContext.Current;
        var oldScope = DataScopeContext.Current;

        // 合并而非覆盖：局部再进入某一类作用域时，不能把已启用的其它种类顶掉
        _kinds.Value = Merge(oldKinds, kinds);

        if (switchIdentity) TenantContext.Current = new TenantContext { TenantId = tenantId };

        //! 先切换租户身份再构建上下文，角色解析依赖租户上下文
        var scope = context;
        if (kinds.Contains(FilterKinds.DataScope))
        {
            // 未显式传入时沿用外层上下文，没有才按当前登录用户创建
            scope ??= oldScope ?? BuildScopeContext();
        }
        var switchScope = scope != null && !ReferenceEquals(scope, oldScope);
        if (switchScope) DataScopeContext.Current = scope;

        return new ScopeToken(() =>
        {
            _kinds.Value = oldKinds!;
            //! 只在进入时改写过身份才恢复，避免把外部直接赋值的上下文清掉
            if (switchIdentity) TenantContext.Current = oldTenant;
            if (switchScope) DataScopeContext.Current = oldScope;
        });
    }

    /// <summary>合并过滤种类。全部已启用或本次无新增时直接复用原数组，避免无谓分配</summary>
    private static FilterKinds[] Merge(FilterKinds[]? oldKinds, FilterKinds[] kinds)
    {
        if (oldKinds == null || oldKinds.Length == 0) return kinds;
        if (kinds.Length == 0) return oldKinds;

        var list = new List<FilterKinds>(oldKinds);
        foreach (var kind in kinds)
        {
            if (!list.Contains(kind)) list.Add(kind);
        }

        // 没有新增时复用原数组，避免无谓分配
        return list.Count == oldKinds.Length ? oldKinds : [.. list];
    }

    /// <summary>按当前登录用户创建数据权限上下文。租户身份须在此之前写入，角色解析依赖租户上下文</summary>
    private static DataScopeContext? BuildScopeContext()
    {
        var user = ManageProvider.User;
        return user == null ? null : DataScopeContext.Create(user, ManageProvider.CurrentMenu);
    }

    private sealed class ScopeToken(Action restore) : IDisposable
    {
        private Action? _restore = restore;

        public void Dispose() => Interlocked.Exchange(ref _restore, null)?.Invoke();
    }
    #endregion
}
