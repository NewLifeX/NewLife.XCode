using NewLife.Caching;
using NewLife.Data;
using NewLife.Log;
using XCode.Configuration;
using System.Diagnostics.CodeAnalysis;

namespace XCode.Membership;

/// <summary>数据权限上下文</summary>
/// <remarks>
/// 存储当前用户的数据权限范围，在查询时可用于构建过滤条件。
/// <para>使用方式：进入 FilterScope 作用域并设置 DataScopeContext.Current 后，后续查询自动应用数据权限过滤</para>
/// <para>配合 DataScopeFilter 实现实体增删改的权限校验</para>
/// </remarks>
public class DataScopeContext
{
    #region 属性
    /// <summary>用户编号</summary>
    public Int32 UserId { get; set; }

    /// <summary>用户所属部门编号</summary>
    public Int32 DepartmentId { get; set; }

    /// <summary>数据范围。取自角色的 DataScope 字段，多角色时取最大权限</summary>
    public DataScopes DataScope { get; set; }

    /// <summary>可访问的部门编号列表。根据数据范围计算得出，null 表示不限制</summary>
    public Int32[]? AccessibleDepartmentIds { get; set; }

    /// <summary>是否不受数据权限约束。等价于 DataScope == DataScopes.全部</summary>
    public Boolean IsSystem => DataScope == DataScopes.全部;

    /// <summary>是否可以查看敏感字段。取自角色的 ViewSensitive 字段</summary>
    public Boolean ViewSensitive { get; set; }

    /// <summary>当前菜单编号。用于菜单级数据权限</summary>
    public Int32 MenuId { get; set; }
    #endregion

    #region 静态属性
#if NET45
    private static readonly ThreadLocal<DataScopeContext?> _Current = new();
#else
    private static readonly AsyncLocal<DataScopeContext?> _Current = new();
#endif
    /// <summary>当前数据权限上下文</summary>
    public static DataScopeContext? Current { get => _Current.Value; set => _Current.Value = value; }

    /// <summary>部门缓存。缓存用户可访问的部门列表，key=userId，过期时间5分钟</summary>
    private static readonly ICache _cache = MemoryCache.Instance;

#if NET45
    private static readonly ThreadLocal<Boolean> _building = new();
#else
    private static readonly AsyncLocal<Boolean> _building = new();
#endif
    /// <summary>是否正在构建数据权限上下文。构建期间跳过数据权限过滤，避免计算过程查询实体时递归创建上下文</summary>
    internal static Boolean IsBuilding { get => _building.Value; set => _building.Value = value; }
    #endregion

    #region 构造
    /// <summary>从用户创建数据权限上下文</summary>
    /// <param name="user">用户对象</param>
    /// <param name="menu">当前菜单，用于菜单级数据权限</param>
    /// <returns></returns>
    public static DataScopeContext? Create(IUser? user, IMenu? menu = null)
    {
        if (user == null) return null;

        // 构建期间置位，拦截器跳过过滤：计算"我管理的部门"等过程需要查询实体，
        // 若拦截器再次触发上下文创建将造成无限递归
        var old = _building.Value;
        _building.Value = true;
        try
        {
            var ctx = new DataScopeContext
            {
                UserId = user.Id,
                DepartmentId = user.DepartmentId,
                MenuId = menu?.Id ?? 0,
            };

            // 获取所有角色
            var roles = user.Roles;
            if (roles == null || roles.Length == 0)
            {
                var role = user.Role;
                if (role != null) roles = [role];
            }

            if (roles != null && roles.Length > 0)
            {
                // 系统角色不受数据权限约束
                if (roles.Any(e => e.IsSystem))
                {
                    ctx.DataScope = DataScopes.全部;
                    ctx.ViewSensitive = true;
                    return ctx;
                }

                // 多角色取最大权限（数值越小权限越大，全部=0 > 本部门及下级=1 > 本部门=2 > 仅本人=3）
                ctx.DataScope = roles.Min(e => e.DataScope);

                // 敏感字段权限，任一角色有权即可
                ctx.ViewSensitive = roles.Any(e => e.ViewSensitive);

                // 检查菜单级数据权限覆盖
                if (menu != null) ctx.SetMenu(menu);

                // 从缓存获取或计算可访问部门列表
                ctx.AccessibleDepartmentIds ??= GetCachedDepartmentIds(user.Id, user.DepartmentId, roles, ctx.DataScope);
            }
            else
            {
                // 没有角色时，默认仅本人
                ctx.DataScope = DataScopes.仅本人;
            }

            return ctx;
        }
        finally
        {
            _building.Value = old;
        }
    }

    /// <summary>从缓存获取可访问部门列表</summary>
    private static Int32[]? GetCachedDepartmentIds(Int32 userId, Int32 deptId, IRole[] roles, DataScopes scope)
    {
        // 全部权限不需要缓存
        if (scope == DataScopes.全部) return null;

        // 缓存键包含部门编号，用户调岗（DepartmentId 变化）后立即使用新的部门列表，无需等待过期
        var key = $"DataScope:{userId}:{deptId}:{(Int32)scope}";
        return _cache.GetOrAdd(key, k => DataScopeHelper.GetAccessibleDepartmentIds(deptId, roles, scope, userId));
    }

    /// <summary>清除用户的数据权限缓存</summary>
    /// <param name="userId">用户编号，0表示清除所有</param>
    public static void ClearCache(Int32 userId = 0)
    {
        if (userId > 0)
        {
            // 清除该用户所有缓存键（同时兼容旧键 DataScope:{userId}:{scope} 与新键 DataScope:{userId}:{deptId}:{scope}）
            // 缓存失效为尽力而为：快照期间并发新增的键可能被漏删，但其值本身就是最新计算结果，漏删无害
            var prefix = $"DataScope:{userId}:";
            foreach (var key in _cache.Keys.ToArray())
            {
                if (key.StartsWith(prefix)) _cache.Remove(key);
            }
        }
        else
            _cache.Clear();
    }

    /// <summary>设置当前菜单，用于菜单级数据权限</summary>
    /// <param name="menuId">菜单编号</param>
    public void SetMenu(Int32 menuId)
    {
        if (menuId <= 0) return;

        MenuId = menuId;

        // 检查菜单级数据权限覆盖
        var menu = ManageProvider.Menu?.FindByID(menuId) ?? Menu.FindById(menuId);
        if (menu != null && menu.DataScope >= 0)
        {
            SetMenu(menu);
        }
    }

    /// <summary>设置当前菜单，用于菜单级数据权限</summary>
    /// <param name="menu">菜单</param>
    public void SetMenu(IMenu menu)
    {
        if (menu == null) return;

        MenuId = menu.Id;

        // 检查菜单级数据权限覆盖
        if (menu.DataScope >= 0)
        {
            // 菜单级数据权限优先，覆盖角色默认值
            DataScope = (DataScopes)menu.DataScope;

            // 重新计算可访问部门
            var user = ManageProvider.User;
            if (user != null)
            {
                var roles = user.Roles ?? (user.Role != null ? [user.Role] : null);
                if (roles != null)
                    AccessibleDepartmentIds = GetCachedDepartmentIds(user.Id, DepartmentId, roles, DataScope);
            }
        }
    }
    #endregion
}

/// <summary>数据权限辅助类</summary>
/// <remarks>
/// 提供数据权限相关的计算和过滤方法。
/// <para>主要功能：</para>
/// <para>1. 根据角色计算可访问的部门Id列表</para>
/// <para>2. 构建数据权限过滤表达式</para>
/// <para>3. 处理多角色数据权限合并</para>
/// <para>4. 支持通过 PageParameter 传递数据权限过滤</para>
/// </remarks>
public static class DataScopeHelper
{
    #region 核心方法
    /// <summary>获取可访问的部门编号列表</summary>
    /// <param name="userDeptId">用户所属部门编号</param>
    /// <param name="roles">用户的所有角色</param>
    /// <param name="scope">指定的数据范围，为 null 时从角色中取最大权限</param>
    /// <param name="userId">用户编号。大于0时，并入该用户作为管理者（ManagerId）负责的部门及其下级部门</param>
    /// <returns>可访问的部门编号列表，null 表示不限制（全部可访问）</returns>
    public static Int32[]? GetAccessibleDepartmentIds(Int32 userDeptId, IRole[] roles, DataScopes? scope = null, Int32 userId = 0)
    {
        if (roles == null || roles.Length == 0) return [];

        // 系统角色不受限制
        if (roles.Any(e => e.IsSystem)) return null;

        // 如果指定了数据范围，使用指定的；否则从角色中计算
        var effectiveScope = scope ?? roles.Min(e => e.DataScope);

        // 全部权限不限制
        if (effectiveScope == DataScopes.全部) return null;

        var allDeptIds = new HashSet<Int32>();

        switch (effectiveScope)
        {
            case DataScopes.本部门及下级:
                var deptAndChildren = GetDepartmentAndChildren(userDeptId);
                foreach (var id in deptAndChildren)
                {
                    allDeptIds.Add(id);
                }
                break;

            case DataScopes.本部门:
                if (userDeptId > 0) allDeptIds.Add(userDeptId);
                break;

            case DataScopes.仅本人:
                // 仅本人不添加部门，由调用方使用 UserId 过滤
                break;

            case DataScopes.自定义:
                // 自定义时合并所有角色的自定义部门
                foreach (var role in roles)
                {
                    if (role.DataScope == DataScopes.自定义)
                    {
                        var customIds = ParseDepartmentIds(role.DataDepartmentIds);
                        foreach (var id in customIds)
                        {
                            allDeptIds.Add(id);
                        }
                    }
                }
                break;
        }

        // 部门管理者：并入"我管理的部门"及其下级部门。
        // 管理职责独立于所属部门，用户即使不属于被管理部门，也应当能够访问其管理范围内的数据。
        // 仅本人范围保持最小语义，不并入管理范围。
        if (userId > 0 && effectiveScope != DataScopes.仅本人)
        {
            foreach (var id in GetManagedDepartmentIds(userId))
            {
                allDeptIds.Add(id);
            }
        }

        return allDeptIds.ToArray();
    }

    /// <summary>获取用户作为管理者（ManagerId）负责的部门及其所有下级部门编号</summary>
    /// <param name="userId">用户编号</param>
    /// <returns>部门编号数组。查询失败时返回空数组</returns>
    /// <remarks>
    /// 用于数据权限增强：部门管理者应当能够访问其管理范围内的数据，即使本人不属于这些部门。
    /// 该查询发生在数据权限上下文建立之前（DataScopeContext.Current 为空），不会触发数据权限递归过滤。
    /// </remarks>
    public static Int32[] GetManagedDepartmentIds(Int32 userId)
    {
        if (userId <= 0) return [];

        try
        {
            var managed = Department.FindAll(Department._.ManagerId == userId & Department._.Enable == true);
            if (managed.Count == 0) return [];

            var ids = new HashSet<Int32>();
            foreach (var dept in managed)
            {
                if (ids.Add(dept.Id))
                {
                    foreach (var id in GetDepartmentAndChildren(dept.Id))
                    {
                        ids.Add(id);
                    }
                }
            }

            return ids.ToArray();
        }
        catch (Exception ex)
        {
            // 数据权限辅助计算失败不应影响主流程，退化为不扩展
            XTrace.WriteException(ex);
            return [];
        }
    }

    /// <summary>获取部门及其所有下级部门的编号</summary>
    /// <param name="departmentId">部门编号</param>
    /// <returns>部门编号列表（包含自身）</returns>
    public static Int32[] GetDepartmentAndChildren(Int32 departmentId)
    {
        if (departmentId <= 0) return [];

        var dept = Department.FindById(departmentId);
        if (dept == null) return [departmentId];

        var ids = new List<Int32> { departmentId };
        CollectChildDepartmentIds(dept, ids);

        return ids.ToArray();
    }

    /// <summary>递归收集下级部门编号</summary>
    private static void CollectChildDepartmentIds(Department dept, List<Int32> ids)
    {
        var childs = dept.Childs;
        if (childs == null) return;

        foreach (var child in childs)
        {
            if (!ids.Contains(child.Id))
            {
                ids.Add(child.Id);
                CollectChildDepartmentIds(child, ids);
            }
        }
    }

    /// <summary>解析部门编号字符串</summary>
    /// <param name="departmentIds">逗号分隔的部门编号字符串</param>
    /// <returns>部门编号数组</returns>
    public static Int32[] ParseDepartmentIds(String? departmentIds)
    {
        if (departmentIds.IsNullOrWhiteSpace()) return [];

        return departmentIds.SplitAsInt();
    }
    #endregion

    #region 过滤表达式
    /// <summary>根据实体工厂获取数据权限过滤表达式</summary>
    /// <param name="factory">实体工厂</param>
    /// <param name="context">数据权限上下文</param>
    /// <returns>过滤表达式</returns>
    public static Expression? GetFilter(IEntityFactory factory, DataScopeContext? context = null)
    {
        if (factory == null) return null;

        context ??= DataScopeContext.Current;
        if (context == null || context.IsSystem) return null;
        if (context.DataScope == DataScopes.全部) return null;

        var type = factory.EntityType;

        // 根据实体实现的接口选择过滤方式
        if (typeof(IDataScope).IsAssignableFrom(type))
        {
            var userField = GetUserField(factory);
            var deptField = GetDepartmentField(factory);
            return BuildFilter(context, userField, deptField);
        }

        if (typeof(IUserScope).IsAssignableFrom(type))
        {
            // 纯用户实体（无部门列，如日志）：非全部权限始终按当前用户过滤。
            // 无部门列时，本部门/自定义等范围不会 join 用户表放大成同事数据，避免越权可见。
            var userField = GetUserField(factory);
            if (userField is not null)
                return userField.Equal(context.UserId);
        }

        if (typeof(IDepartmentScope).IsAssignableFrom(type))
        {
            var deptField = GetDepartmentField(factory);
            if (deptField is not null)
                return BuildDepartmentScopeFilter(context, deptField);
        }

        return null;
    }

    /// <summary>获取数据权限过滤表达式（完整数据权限实体）</summary>
    /// <typeparam name="TEntity">实体类型，需实现 IDataScope 接口</typeparam>
    /// <param name="context">数据权限上下文，为 null 时尝试使用 DataScopeContext.Current</param>
    /// <returns>过滤表达式，null 表示不需要过滤</returns>
    public static Expression? GetFilter<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TEntity>(DataScopeContext? context = null) where TEntity : Entity<TEntity>, new() => GetFilter(Entity<TEntity>.Meta.Factory, context);

    /// <summary>构建过滤表达式</summary>
    private static Expression? BuildFilter(DataScopeContext context, FieldItem? userField, FieldItem? deptField)
    {
        switch (context.DataScope)
        {
            case DataScopes.全部:
                return null;

            case DataScopes.仅本人:
                // 仅本人：按用户过滤
                if (userField is not null)
                    return userField.Equal(context.UserId);
                // 没有用户字段时，退化为按部门过滤
                if (deptField is not null)
                    return deptField.Equal(context.DepartmentId);
                return null;

            case DataScopes.本部门:
            case DataScopes.本部门及下级:
            case DataScopes.自定义:
                var deptFilter = BuildDepartmentFilter(context, deptField);

                // 本人数据始终可见：无部门归属、调岗或兼任管理部门时，
                // 仅按部门集合过滤会把用户自己的数据排除在外（例如个人中心打不开自己的记录）
                if (userField is not null && deptFilter is not null)
                    return deptFilter | userField.Equal(context.UserId);

                return deptFilter;

            default:
                return null;
        }
    }

    /// <summary>构建部门过滤表达式</summary>
    private static Expression? BuildDepartmentFilter(DataScopeContext context, FieldItem? deptField)
    {
        if (deptField is null) return null;

        var deptIds = context.AccessibleDepartmentIds;
        if (deptIds == null) return null; // null 表示不限制

        if (deptIds.Length == 0) return deptField.Equal(-1); // 空数组表示无权限，返回恒假条件
        if (deptIds.Length == 1) return deptField.Equal(deptIds[0]);

        return deptField.In(deptIds);
    }

    /// <summary>构建纯部门实体的过滤表达式</summary>
    /// <remarks>
    /// 适用于“一行一个部门”的表（如部门表，DepartmentId 映射到主键 Id）。
    /// 仅本人时没有可访问部门列表，退化为“当前用户所在部门”，即 Id=当前用户.DepartmentId，
    /// 而不是恒假条件 Equal(-1) 导致空表。其余数据范围与普通部门过滤保持一致。
    /// </remarks>
    private static Expression? BuildDepartmentScopeFilter(DataScopeContext context, FieldItem? deptField)
    {
        if (deptField is null) return null;

        // 仅本人：部门表退化为“当前用户所在部门”，避免恒假条件导致空表
        if (context.DataScope == DataScopes.仅本人)
            return deptField.Equal(context.DepartmentId);

        // 其余范围（本部门/本部门及下级/自定义）与普通部门过滤语义一致，空数组仍为恒假条件
        return BuildDepartmentFilter(context, deptField);
    }
    #endregion

    #region 权限校验
    /// <summary>校验是否有权操作指定数据（完整数据权限实体）</summary>
    /// <param name="entity">实体对象</param>
    /// <param name="context">数据权限上下文</param>
    /// <returns>是否有权操作</returns>
    public static Boolean CanAccess(IDataScope entity, DataScopeContext? context = null)
    {
        context ??= DataScopeContext.Current;
        if (context == null || context.IsSystem) return true;

        switch (context.DataScope)
        {
            case DataScopes.全部:
                return true;

            case DataScopes.仅本人:
                return entity.UserId == context.UserId;

            case DataScopes.本部门:
            case DataScopes.本部门及下级:
            case DataScopes.自定义:
                // 本人数据始终可访问：无部门归属、调岗或兼任管理部门时，仅按部门集合校验会拒绝用户自己的数据
                if (entity.UserId == context.UserId) return true;

                var deptIds = context.AccessibleDepartmentIds;
                if (deptIds == null) return true;
                return deptIds.Contains(entity.DepartmentId);

            default:
                return true;
        }
    }

    /// <summary>校验是否有权操作指定数据（仅用户标识实体）</summary>
    /// <param name="entity">实体对象</param>
    /// <param name="context">数据权限上下文</param>
    /// <returns>是否有权操作</returns>
    public static Boolean CanAccess(IUserScope entity, DataScopeContext? context = null)
    {
        context ??= DataScopeContext.Current;
        if (context == null || context.IsSystem) return true;

        // 全部权限可访问所有数据
        if (context.DataScope == DataScopes.全部) return true;

        // 仅用户标识的实体，按用户校验
        return entity.UserId == context.UserId;
    }

    /// <summary>校验是否有权操作指定数据（仅部门标识实体）</summary>
    /// <param name="entity">实体对象</param>
    /// <param name="context">数据权限上下文</param>
    /// <returns>是否有权操作</returns>
    public static Boolean CanAccess(IDepartmentScope entity, DataScopeContext? context = null)
    {
        context ??= DataScopeContext.Current;
        if (context == null || context.IsSystem) return true;

        // 全部权限可访问所有数据
        if (context.DataScope == DataScopes.全部) return true;

        // 仅本人：部门表“一行一个部门”，退化为“当前用户所在部门”
        if (context.DataScope == DataScopes.仅本人)
            return entity.DepartmentId == context.DepartmentId;

        var deptIds = context.AccessibleDepartmentIds;
        if (deptIds == null) return true;

        return deptIds.Contains(entity.DepartmentId);
    }
    #endregion

    #region WhereExpression 扩展
    /// <summary>同时应用租户和数据权限过滤</summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <param name="where">现有条件</param>
    /// <param name="context">数据权限上下文</param>
    /// <returns>合并后的条件</returns>
    /// <remarks>
    /// 在 Search 方法中使用示例：
    /// <code>
    /// public static IList&lt;Order&gt; Search(Int32 status, PageParameter page)
    /// {
    ///     var exp = new WhereExpression();
    ///     if (status &gt;= 0) exp &amp;= _.Status == status;
    ///     
    ///     // 同时应用租户和数据权限过滤
    ///     exp = exp.ApplyScope&lt;Order&gt;();
    ///     
    ///     return FindAll(exp, page);
    /// }
    /// </code>
    /// </remarks>
    public static WhereExpression ApplyScope<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TEntity>(this WhereExpression where, DataScopeContext? context = null) where TEntity : Entity<TEntity>, new() => ApplyScope(where, Entity<TEntity>.Meta.Factory, context);

    /// <summary>同时应用租户和数据权限过滤（通过实体工厂）</summary>
    /// <param name="where">现有条件</param>
    /// <param name="factory">实体工厂</param>
    /// <param name="context">数据权限上下文</param>
    /// <returns>合并后的条件</returns>
    /// <remarks>显式调用时总是应用数据权限条件，不受 <see cref="FilterScope"/> 影响；自动过滤由 <see cref="DataScopeFilter"/> 按作用域决定</remarks>
    public static WhereExpression ApplyScope(this WhereExpression where, IEntityFactory factory, DataScopeContext? context = null)
    {
        // 先应用租户过滤，再应用数据权限过滤
        where = where.ApplyTenant(factory);

        return where.ApplyDataScope(factory, context);
    }
    #endregion

    #region 显式过滤
    /// <summary>根据指定的数据权限上下文构造过滤条件，不受过滤作用域影响</summary>
    /// <param name="where">现有条件</param>
    /// <param name="factory">实体工厂</param>
    /// <param name="context">数据权限上下文。为 null 时使用 <see cref="DataScopeContext.Current"/></param>
    /// <returns>合并后的条件</returns>
    /// <remarks>用于显式指定权限口径的场景，例如后台任务按用户处理数据</remarks>
    public static WhereExpression ApplyDataScope(this WhereExpression where, IEntityFactory factory, DataScopeContext? context)
    {
        var filter = GetFilter(factory, context);
        if (filter != null)
            where &= filter;

        return where;
    }
    #endregion

    #region 辅助
    /// <summary>获取用户字段</summary>
    /// <param name="factory">实体工厂</param>
    /// <returns>用户字段</returns>
    public static FieldItem? GetUserField(IEntityFactory factory)
    {
        // 尝试从实体实例获取自定义字段名
        var entity = factory.Create();
        if (entity is IDataScopeFieldProvider provider)
        {
            var field = provider.GetUserField();
            if (field != null) return field;
        }

        // 使用默认字段名
        return factory.Table.FindByName(nameof(IUserScope.UserId));
    }

    /// <summary>获取部门字段</summary>
    /// <param name="factory">实体工厂</param>
    /// <returns>部门字段</returns>
    public static FieldItem? GetDepartmentField(IEntityFactory factory)
    {
        // 尝试从实体实例获取自定义字段名
        var entity = factory.Create();
        if (entity is IDataScopeFieldProvider provider)
        {
            var field = provider.GetDepartmentField();
            if (field != null) return field;
        }

        // 使用默认字段名
        return factory.Table.FindByName(nameof(IDepartmentScope.DepartmentId));
    }
    #endregion
}
