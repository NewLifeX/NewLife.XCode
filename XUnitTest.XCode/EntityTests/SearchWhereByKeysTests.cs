using System;
using System.ComponentModel;
using System.Linq;
using NewLife;
using XCode;
using XCode.DataAccessLayer;
using Xunit;

namespace XUnitTest.XCode.Entity;

/// <summary>关键字模糊搜索的敏感字段过滤测试</summary>
public class SearchWhereByKeysTests
{
    [Fact(DisplayName = "关键字搜索跳过password字段与敏感名称字段")]
    public void ExcludesSensitiveFields()
    {
        var exp = SensitiveSearchEntity.SearchWhereByKeys("secret");
        var fields = exp.OfType<LikeExpression>().Select(e => e.Field.Name).ToArray();

        Assert.Contains(nameof(SensitiveSearchEntity.Name), fields);
        Assert.Contains(nameof(SensitiveSearchEntity.Remark), fields);
        Assert.DoesNotContain(nameof(SensitiveSearchEntity.Hint), fields);
        Assert.DoesNotContain(nameof(SensitiveSearchEntity.Password), fields);
        Assert.DoesNotContain(nameof(SensitiveSearchEntity.RefreshToken), fields);
    }

    [Fact(DisplayName = "显式传入敏感字段也不参与关键字搜索")]
    public void ExplicitSensitiveFieldExcluded()
    {
        var fields = new[] { SensitiveSearchEntity.Meta.Table.FindByName(nameof(SensitiveSearchEntity.Hint)) };

        var exp = SensitiveSearchEntity.SearchWhereByKey("secret", fields);

        Assert.Empty(exp.OfType<LikeExpression>());
    }

    [Fact(DisplayName = "多个关键字仍只匹配普通字段")]
    public void MultipleKeysOnlyMatchPlainFields()
    {
        var exp = SensitiveSearchEntity.SearchWhereByKeys("alpha beta");
        var fields = exp.OfType<LikeExpression>().Select(e => e.Field.Name).Distinct().ToArray();

        Assert.Equal(2, fields.Length);
        Assert.All(fields, name => Assert.True(name == nameof(SensitiveSearchEntity.Name) || name == nameof(SensitiveSearchEntity.Remark)));
    }
}

/// <summary>带敏感字段的搜索测试实体</summary>
[Serializable]
[DataObject]
[Description("敏感字段搜索测试实体")]
[BindTable("SensitiveSearchEntity", Description = "敏感字段搜索测试实体", ConnName = "SearchTest", DbType = DatabaseType.None)]
public partial class SensitiveSearchEntity : Entity<SensitiveSearchEntity>
{
    #region 属性
    private Int32 _Id;
    /// <summary>编号</summary>
    [DataObjectField(true, true, false, 0)]
    [BindColumn("Id", "编号", "")]
    public Int32 Id { get => _Id; set { if (OnPropertyChanging("Id", value)) { _Id = value; OnPropertyChanged("Id"); } } }

    private String _Name = null!;
    /// <summary>名称</summary>
    [DataObjectField(false, false, false, 50)]
    [BindColumn("Name", "名称", "")]
    public String Name { get => _Name; set { if (OnPropertyChanging("Name", value)) { _Name = value; OnPropertyChanged("Name"); } } }

    private String _Remark = null!;
    /// <summary>备注</summary>
    [DataObjectField(false, false, true, 200)]
    [BindColumn("Remark", "备注", "")]
    public String Remark { get => _Remark; set { if (OnPropertyChanging("Remark", value)) { _Remark = value; OnPropertyChanged("Remark"); } } }

    private String _Hint = null!;
    /// <summary>提示。显式标记为只写字段，但名称并不敏感</summary>
    [DataObjectField(false, false, true, 50)]
    [BindColumn("Hint", "提示", "", ItemType = "password")]
    public String Hint { get => _Hint; set { if (OnPropertyChanging("Hint", value)) { _Hint = value; OnPropertyChanged("Hint"); } } }

    private String _Password = null!;
    /// <summary>密码。未显式标记 ItemType，但名称本身属于敏感凭据</summary>
    [DataObjectField(false, false, true, 50)]
    [BindColumn("Password", "密码", "")]
    public String Password { get => _Password; set { if (OnPropertyChanging("Password", value)) { _Password = value; OnPropertyChanged("Password"); } } }

    private String _RefreshToken = null!;
    /// <summary>刷新令牌。名称属于敏感凭据</summary>
    [DataObjectField(false, false, true, 200)]
    [BindColumn("RefreshToken", "刷新令牌", "")]
    public String RefreshToken { get => _RefreshToken; set { if (OnPropertyChanging("RefreshToken", value)) { _RefreshToken = value; OnPropertyChanged("RefreshToken"); } } }
    #endregion

    #region 获取/设置 字段值
    /// <summary>获取/设置 字段值</summary>
    /// <param name="name">字段名</param>
    /// <returns>字段值</returns>
    public override Object? this[String name]
    {
        get => name switch
        {
            "Id" => _Id,
            "Name" => _Name,
            "Remark" => _Remark,
            "Hint" => _Hint,
            "Password" => _Password,
            "RefreshToken" => _RefreshToken,
            _ => base[name],
        };
        set
        {
            switch (name)
            {
                case "Id": _Id = value.ToInt(); break;
                case "Name": _Name = (String)value!; break;
                case "Remark": _Remark = (String)value!; break;
                case "Hint": _Hint = (String)value!; break;
                case "Password": _Password = (String)value!; break;
                case "RefreshToken": _RefreshToken = (String)value!; break;
                default: base[name] = value; break;
            }
        }
    }
    #endregion
}
