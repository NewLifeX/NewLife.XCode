using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using System.Xml.Serialization;
using NewLife;
using NewLife.Data;
using NewLife.Reflection;

namespace XCode.Membership;

/// <summary>租户关系。用户选择租户进入系统后，以租户关系角色组替代自有角色组来进行鉴权</summary>
public partial class TenantUserModel : IModel
{
    #region 属性
    /// <summary>编号</summary>
    public Int32 Id { get; set; }

    /// <summary>租户</summary>
    public Int32 TenantId { get; set; }

    /// <summary>用户</summary>
    public Int32 UserId { get; set; }

    /// <summary>启用</summary>
    public Boolean Enable { get; set; }

    /// <summary>部门。用户在该租户所属的部门</summary>
    public Int32 DepartmentId { get; set; }

    /// <summary>角色。用户在该租户所对应的主要角色，替换用户自身的角色组</summary>
    public Int32 RoleId { get; set; }

    /// <summary>角色组。次要角色集合</summary>
    public String? RoleIds { get; set; }

    /// <summary>描述</summary>
    public String? Remark { get; set; }

    /// <summary>邀请标识。添加成员时填写的手机号或邮箱，用户未注册时用于登录后自动关联</summary>
    public String? InviteKey { get; set; }
    #endregion

    #region 获取/设置 字段值
    /// <summary>获取/设置 字段值</summary>
    /// <param name="name">字段名</param>
    /// <returns></returns>
    public virtual Object? this[String name]
    {
        get
        {
            return name switch
            {
                "Id" => Id,
                "TenantId" => TenantId,
                "UserId" => UserId,
                "Enable" => Enable,
                "DepartmentId" => DepartmentId,
                "RoleId" => RoleId,
                "RoleIds" => RoleIds,
                "Remark" => Remark,
                "InviteKey" => InviteKey,
                _ => this.GetValue(name, false),
            };
        }
        set
        {
            switch (name)
            {
                case "Id": Id = value.ToInt(); break;
                case "TenantId": TenantId = value.ToInt(); break;
                case "UserId": UserId = value.ToInt(); break;
                case "Enable": Enable = value.ToBoolean(); break;
                case "DepartmentId": DepartmentId = value.ToInt(); break;
                case "RoleId": RoleId = value.ToInt(); break;
                case "RoleIds": RoleIds = value?.ToString(); break;
                case "Remark": Remark = value?.ToString(); break;
                case "InviteKey": InviteKey = value?.ToString(); break;
                default: this.SetValue(name, value); break;
            }
        }
    }
    #endregion

    #region 拷贝
    /// <summary>拷贝模型对象</summary>
    /// <param name="model">模型</param>
    public void Copy(ITenantUser model)
    {
        Id = model.Id;
        TenantId = model.TenantId;
        UserId = model.UserId;
        Enable = model.Enable;
        DepartmentId = model.DepartmentId;
        RoleId = model.RoleId;
        RoleIds = model.RoleIds;
        Remark = model.Remark;
        InviteKey = model.InviteKey;
    }
    #endregion
}
