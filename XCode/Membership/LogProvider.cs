using System.Collections;
using NewLife;
using NewLife.Collections;
using NewLife.Log;
using NewLife.Model;
using NewLife.Reflection;
using XCode.Configuration;

namespace XCode.Membership;

/// <summary>日志提供者。提供业务日志输出到数据库的功能</summary>
public class LogProvider
{
    #region 基本功能
    /// <summary>写日志</summary>
    /// <param name="category">类型</param>
    /// <param name="action">操作</param>
    /// <param name="remark">备注</param>
    /// <param name="userid">用户</param>
    /// <param name="name">名称</param>
    /// <param name="ip">地址</param>
    [Obsolete]
    public virtual void WriteLog(String category, String action, String remark, Int32 userid = 0, String? name = null, String? ip = null) => WriteLog(category, action, true, remark, userid, name, ip);

    /// <summary>写日志</summary>
    /// <param name="type">类型</param>
    /// <param name="action">操作</param>
    /// <param name="remark">备注</param>
    /// <param name="userid">用户</param>
    /// <param name="name">名称</param>
    /// <param name="ip">地址</param>
    [Obsolete]
    public virtual void WriteLog(Type type, String action, String remark, Int32 userid = 0, String? name = null, String? ip = null) => WriteLog(type, action, true, remark, userid, name, ip);

    /// <summary>创建日志，未写入</summary>
    /// <param name="category">类型</param>
    /// <param name="action">操作</param>
    /// <param name="success">成功</param>
    /// <param name="remark">备注</param>
    /// <param name="userid">用户</param>
    /// <param name="name">名称</param>
    /// <param name="ip">地址</param>
    public virtual Log CreateLog(String category, String action, Boolean success, String remark, Int32 userid = 0, String? name = null, String? ip = null)
    {
        if (category.IsNullOrEmpty()) throw new ArgumentNullException(nameof(category));

        var factory = EntityFactory.CreateFactory(typeof(Log));
        var log = (factory.Create() as Log)!;
        log.Category = category;
        log.Action = action;
        log.Success = success;

        // 加上关联编号。兼容旧版本 ID= 前缀
        if (remark.StartsWithIgnoreCase("Id="))
        {
            if (factory.Table.FindByName("Id") is FieldItem fi && fi.Type.IsInt())
            {
                var value = remark[3..];
                var p = value.IndexOf(',');
                log.LinkId = (p >= 0 ? value[..p] : value).ToLong();
            }
        }

        if (userid > 0) log.CreateUserId = userid;
        if (!name.IsNullOrEmpty()) log.UserName = name;
        if (!ip.IsNullOrEmpty()) log.CreateIP = ip;

        // 获取当前登录信息
        if (log.CreateUserId == 0 || name.IsNullOrEmpty())
        {
            // 当前登录用户
            var prv = Provider2 ?? ManageProvider.Provider;
            //var user = prv?.Current ?? HttpContext.Current?.User?.Identity as IManageUser;
            var user = prv?.Current;
            if (user != null)
            {
                if (log.CreateUserId == 0) log.CreateUserId = user.Id;
                if (log.UserName.IsNullOrEmpty()) log.UserName = user + "";
            }
        }
        if (log.CreateIP.IsNullOrEmpty()) log.CreateIP = ManageProvider.UserHost;

        //log.TraceId = DefaultSpan.Current?.TraceId;
        if (remark != null) remark = SensitiveDataMasker.Redact(remark, XCodeSetting.Current.LogMaskMode);
        log.Remark = remark;
        log.CreateTime = DateTime.Now;

        return log;
    }

    /// <summary>创建日志，未写入</summary>
    /// <param name="type">实体类型</param>
    /// <param name="action">操作</param>
    /// <param name="success">成功</param>
    /// <param name="remark">备注</param>
    /// <param name="userid">用户</param>
    /// <param name="name">名称</param>
    /// <param name="ip">地址</param>
    /// <param name="linkid">关联编号</param>
    public virtual Log CreateLog(Type type, String action, Boolean success, String remark, Int32 userid = 0, String? name = null, String? ip = null, Int64 linkid = 0)
    {
        if (type == null) throw new ArgumentNullException(nameof(type));

        var cat = "";
        if (type.As<IEntity>())
        {
            var fact = EntityFactory.CreateFactory(type);
            if (fact != null) cat = fact.Table.DataTable.DisplayName;
        }
        if (cat.IsNullOrEmpty()) cat = type.GetDisplayName() ?? type.GetDescription() ?? type.Name;

        // 类别是元数据，按当前语言翻译后再写入，避免日志永远停留在源文
        var log = CreateLog(L.T(cat), action, success, remark, userid, name, ip);
        if (linkid > 0) log.LinkId = linkid;

        return log;
    }

    /// <summary>写日志</summary>
    /// <param name="category">类型</param>
    /// <param name="action">操作</param>
    /// <param name="success">成功</param>
    /// <param name="remark">备注</param>
    /// <param name="userid">用户</param>
    /// <param name="name">名称</param>
    /// <param name="ip">地址</param>
    public virtual void WriteLog(String category, String action, Boolean success, String remark, Int32 userid = 0, String? name = null, String? ip = null)
    {
        if (!Enable) return;

        var log = CreateLog(category, action, success, remark, userid, name, ip);

        log.SaveAsync();
    }

    /// <summary>写日志</summary>
    /// <param name="type">类型</param>
    /// <param name="action">操作</param>
    /// <param name="success">成功</param>
    /// <param name="remark">备注</param>
    /// <param name="userid">用户</param>
    /// <param name="name">名称</param>
    /// <param name="ip">地址</param>
    public virtual void WriteLog(Type type, String action, Boolean success, String remark, Int32 userid = 0, String? name = null, String? ip = null)
    {
        if (!Enable) return;

        var log = CreateLog(type, action, success, remark, userid, name, ip);

        log.SaveAsync();
    }

    /// <summary>输出实体对象日志</summary>
    /// <param name="action">操作</param>
    /// <param name="entity">实体</param>
    /// <param name="error">错误信息</param>
    public void WriteLog(String action, IEntity entity, String? error = null)
    {
        if (!Enable) return;

        var type = entity.GetType();
        var fact = EntityFactory.CreateFactory(type);

        var remark = GetEntityRemark(action, entity, error);

        // 对象链接
        var linkId = 0L;
        var uk = fact.Unique;
        if (uk != null && uk.Type.IsInt()) linkId = entity[uk.Name].ToLong();

        var userid = 0;
        var name = "";
        if (entity is IManageUser user)
        {
            userid = user.Id;
            name = user + "";
        }

        //WriteLog(entity.GetType(), action, error.IsNullOrEmpty(), sb.Put(true), userid, name);
        var category = fact.Table.DataTable.DisplayName;
        if (category.IsNullOrEmpty()) category = type.GetDisplayName() ?? type.GetDescription() ?? type.Name;

        // 类别是元数据，按当前语言翻译后再写入，避免日志永远停留在源文。
        // 操作名由调用方决定（多为已本地化的文案），此处原样写入
        var log = CreateLog(L.T(category), action, error.IsNullOrEmpty(), remark, userid, name);
        log.LinkId = linkId;

        log.SaveAsync();
    }

    /// <summary>构造实体变更明细文本</summary>
    /// <remarks>
    /// 修改操作输出字段修改前后的对比，其余操作输出字段快照。
    /// 字段名取元数据显示名并按当前语言翻译；主键保留属性名（Id=xxx），便于机器检索与关联。
    /// </remarks>
    /// <param name="action">操作</param>
    /// <param name="entity">实体对象</param>
    /// <param name="error">错误信息</param>
    /// <returns>可写入日志的明细文本</returns>
    protected virtual String GetEntityRemark(String action, IEntity entity, String? error = null)
    {
        var fact = EntityFactory.CreateFactory(entity.GetType());
        var mode = XCodeSetting.Current.LogMaskMode;

        // 构造字段数据的字符串表示形式
        var sb = Pool.StringBuilder.Get();
        if (error.IsNullOrEmpty()) sb.Append(error);
        // 修改操作生成修改前后的数据对比
        if (action == "修改" || action == "Update")
        {
            var ds = entity.Dirtys.GetDictionary();
            foreach (var fi in fact.Fields)
            {
                if (fi.PrimaryKey)
                {
                    sb.Separate(",").AppendFormat("{0}={1}", fi.Name, entity[fi.Name]);
                }
                else
                {
                    if (!ds.TryGetValue(fi.Name, out var v1)) continue;

                    var v2 = entity[fi.Name];

                    // 脏标记可能与实际值不一致（如加载阶段被误标），旧值等于新值时不必记录
                    if (EntityBase.CheckEqual(v1, v2)) continue;

                    // 日志里面不要出现密码、密钥与令牌
                    if (SensitiveDataMasker.IsSensitiveField(fi))
                    {
                        v1 = SensitiveDataMasker.MaskField(fi, v1, mode);
                        v2 = SensitiveDataMasker.MaskField(fi, v2, mode);
                    }

                    if (v1 is DateTime dt1)
                        v1 = dt1.ToFullString();
                    else if (v1 is IList list)
                        v1 = list.Join(",");

                    if (v2 is DateTime dt2)
                        v2 = dt2.ToFullString();
                    else if (v2 is IList list)
                        v2 = list.Join(",");

                    sb.Separate(",").AppendFormat("{0}={1} -> {2}", L.T(fi.DisplayName ?? fi.Name), v1, v2);
                }
            }
        }
        else
        {
            foreach (var fi in fact.Fields)
            {
                var v = entity[fi.Name];
                // 空字符串不写日志
                if (action is "添加" or "删除" or "Insert" or "Delete")
                {
                    if (v + "" == "") continue;
                    if (v is Boolean b && !b) continue;
                    if (v is Int32 vi && vi == 0) continue;
                    if (v is DateTime dt && dt == DateTime.MinValue) continue;
                }

                // 日志里面不要出现密码、密钥与令牌
                if (SensitiveDataMasker.IsSensitiveField(fi)) v = SensitiveDataMasker.MaskField(fi, v, mode);

                if (v is DateTime dt2)
                    v = dt2.ToFullString();
                else if (v is IList list)
                    v = list.Join(",");

                var label = fi.PrimaryKey ? fi.Name : L.T(fi.DisplayName ?? fi.Name);
                sb.Separate(",").AppendFormat("{0}={1}", label, v);
            }
        }

        return sb.Return(true);
    }

    /// <summary>是否使用日志</summary>
    public Boolean Enable { get; set; } = true;
    #endregion

    #region 日志转换
    /// <summary>转为标准日志接口</summary>
    /// <param name="category">日志分类</param>
    /// <returns></returns>
    public NewLife.Log.ILog AsLog(String category) => new DbLog { Provider = this, Category = category };

    class DbLog : Logger
    {
        public LogProvider? Provider { get; set; }

        public String? Category { get; set; }

        protected override void OnWrite(LogLevel level, String format, params Object?[] args)
        {
            var msg = String.Format(format, args);
            var act = "";
            var p = msg.IndexOf(' ');
            if (p > 0)
            {
                act = msg[..p].Trim();
                msg = msg[(p + 1)..].Trim();
            }

            // 从参数里提取用户对象
            var user = args.FirstOrDefault(e => e is IManageUser) as IManageUser;

            Provider?.WriteLog(Category!, act, true, msg, user?.Id ?? 0, user + "");
        }
    }
    #endregion

    #region 静态属性
    /// <summary>当前成员提供者</summary>
    public static LogProvider Provider { get; set; } = new LogProvider();

    /// <summary>当前用户提供者</summary>
    public IManageProvider? Provider2 { get; set; }
    #endregion
}