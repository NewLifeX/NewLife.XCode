using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using NewLife;
using NewLife.Log;
using XCode.Code;
using XCode.DataAccessLayer;
using Xunit;

namespace XUnitTest.XCode.Code;

public class EntityBuilderTests
{
    private IList<IDataTable> _tables;
    private IDataTable _table;
    private IDataTable _tableLog;
    private BuilderOption _option;

    public EntityBuilderTests()
    {
        _option = new BuilderOption();
        _tables = ClassBuilder.LoadModels(@"../../XCode/Membership/Member.xml", _option, out _);
        _table = _tables.FirstOrDefault(e => e.Name == "User");
        _tableLog = _tables.FirstOrDefault(e => e.Name == "Log");
    }

    private String ReadTarget(String file, String text)
    {
        var target = "";
        var file2 = @"../../XUnitTest.XCode/".CombinePath(file);
        if (File.Exists(file2)) target = File.ReadAllText(file2.GetFullPath());

        File.WriteAllText(file2, text);

        //if (!File.Exists(file)) return null;
        //var target = File.ReadAllText(file.GetFullPath());

        return target;
    }

    [Fact]
    public void Normal()
    {
        var option = new EntityBuilderOption
        {
            ConnName = "MyConn",
            Namespace = "Company.MyName",
            //Partial = true,
            Nullable = true,
        };
        option.Usings.Add("NewLife.Remoting");

        var builder = new EntityBuilder
        {
            Table = _table,
            Option = option,
        };

        // 加载已有业务类文件，防止覆盖
        builder.LoadCodeFile("Code/entity_user_normal_biz.cs");

        // 数据类
        builder.Execute();

        var rs = builder.ToString();
        Assert.NotEmpty(rs);
        Assert.Contains("case \"Mail\": _Mail = value?.ToString(); break;", rs);
        Assert.Contains("case \"Name\": _Name = value?.ToString() ?? \"\"; break;", rs);

        var target = ReadTarget("Code/entity_user_normal.cs", rs);
        Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());

        // 业务类
        builder.Clear();
        builder.Business = true;
        builder.Execute();

        rs = builder.ToString();
        Assert.NotEmpty(rs);

        target = ReadTarget("Code/entity_user_normal_biz.cs", rs);
        Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());
    }

    [Fact]
    public void ViewTable()
    {
        _table.IsView = true;

        var builder = new EntityBuilder
        {
            Table = _table,
            Option = new EntityBuilderOption
            {
                ConnName = "MyConn",
                Namespace = "Company.MyName",
            },
        };

        builder.Execute();

        Assert.Contains(", IsView = true)]", builder.ToString());
    }

    [Fact]
    public void ExtendOnData()
    {
        var option = new EntityBuilderOption
        {
            ConnName = "MyConn",
            Namespace = "Company.MyName",
            //Partial = true,
            Nullable = true,
        };
        option.Usings.Add("NewLife.Remoting");

        var builder = new EntityBuilder
        {
            Table = _tableLog,
            Option = option,
        };

        // 加载已有业务类文件，防止覆盖
        builder.LoadCodeFile("Code/entity_log_normal_biz.cs");

        // 数据类
        builder.Execute();

        var rs = builder.ToString();
        Assert.NotEmpty(rs);

        var target = ReadTarget("Code/entity_log_normal.cs", rs);
        Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());

        // 业务类
        builder.Clear();
        builder.Business = true;
        builder.Execute();

        rs = builder.ToString();
        Assert.NotEmpty(rs);

        target = ReadTarget("Code/entity_log_normal_biz.cs", rs);
        Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());
    }

    [Fact]
    public void Exclude()
    {
        var option = new EntityBuilderOption
        {
            ConnName = "MyConn",
            Namespace = "Company.MyName",
            //Partial = true,
            Nullable = true,
        };
        option.Usings.Add("NewLife.Remoting");

        var builder = new EntityBuilder
        {
            Table = _table,
            Option = option,
        };

        // 加载已有业务类文件，防止覆盖
        builder.LoadCodeFile("Code/entity_user_normal_biz.cs");

        // 数据类
        builder.Execute();

        var columns = _table.Columns.Where(e => e.Properties["Model"] == "False").ToList();
        Assert.Equal(4, columns.Count);

        var rs = builder.ToString();
        Assert.NotEmpty(rs);

        var target = ReadTarget("Code/entity_user_normal.cs", rs);
        Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());

        // 业务类
        builder.Clear();
        builder.Business = true;
        builder.Execute();

        rs = builder.ToString();
        Assert.NotEmpty(rs);

        target = ReadTarget("Code/entity_user_normal_biz.cs", rs);
        Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());
    }

    //[Fact]
    //public void GenericType()
    //{
    //    var option = new BuilderOption
    //    {
    //        ConnName = "MyConn",
    //        Namespace = "Company.MyName"
    //    };

    //    var builder = new EntityBuilder
    //    {
    //        Table = _table,
    //        GenericType = true,
    //        Option = option,
    //    };

    //    builder.Execute();

    //    var rs = builder.ToString();
    //    Assert.NotEmpty(rs);

    //    var target = File.ReadAllText("Code/entity_user_generictype.cs",rs);
    //    Assert.Equal(target, rs);
    //}

    [Fact]
    public void BuildUser()
    {
        var dir = @"./Entity/".GetFullPath();
        if (Directory.Exists(dir)) Directory.Delete(dir, true);

        dir = @"./Output/EntityModels/".GetFullPath();
        if (Directory.Exists(dir)) Directory.Delete(dir, true);

        dir = @"./Output/EntityInterfaces/".GetFullPath();
        if (Directory.Exists(dir)) Directory.Delete(dir, true);

        // 加载模型文件，得到数据表
        var file = @"../../XUnitTest.XCode/Code/Member.xml";
        var option = new EntityBuilderOption
        {
            //Partial = true,
        };
        var tables = ClassBuilder.LoadModels(file, option, out var atts);
        EntityBuilder.FixModelFile(file, option, atts, tables);

        option.Nullable = true;

        // 生成实体类
        option.Output = @"./Entity/";
        option.BaseClass = "I{name}";
        option.ModelNameForCopy = "I{name}";
        option.ChineseFileName = true;
        EntityBuilder.BuildTables(tables, option);

        // 生成简易模型类
        option.Output = @"Output/EntityModels/";
        option.ClassNameTemplate = "{name}Model";
        option.ModelNameForCopy = "I{name}";
        ModelBuilder.BuildModels(tables, option);

        // 生成简易接口
        option.BaseClass = null;
        option.ClassNameTemplate = null;
        option.Output = @"Output/EntityInterfaces/";
        InterfaceBuilder.BuildInterfaces(tables, option);

        // 精确控制生成
        /*foreach (var item in tables)
        {
            var builder = new ClassBuilder
            {
                Table = item,
                Option = option,
            };
            builder.Execute();
            builder.Save(null, true, false);
        }*/

        {
            var rs = File.ReadAllText("Entity/用户.cs".GetFullPath());
            var target = ReadTarget("Code/Entity/用户.cs", rs);
            Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());
        }

        {
            var rs = File.ReadAllText("Entity/用户.Biz.cs".GetFullPath());
            var target = ReadTarget("Code/Entity/用户.Biz.cs", rs);
            Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());
        }

        {
            var rs = File.ReadAllText("Output/EntityModels/UserModel.cs".GetFullPath());
            var target = ReadTarget("Code/EntityModels/UserModel.cs", rs);
            Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());
        }

        {
            var rs = File.ReadAllText("Output/EntityInterfaces/IUser.cs".GetFullPath());
            var target = ReadTarget("Code/EntityInterfaces/IUser.cs", rs);
            Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());
        }
    }

    [Fact]
    public void BuildLog()
    {
        var dir = @"./Entity/".GetFullPath();
        if (Directory.Exists(dir)) Directory.Delete(dir, true);

        dir = @"./Output/EntityModels/".GetFullPath();
        if (Directory.Exists(dir)) Directory.Delete(dir, true);

        dir = @"./Output/EntityInterfaces/".GetFullPath();
        if (Directory.Exists(dir)) Directory.Delete(dir, true);

        // 加载模型文件，得到数据表
        var file = @"../../XUnitTest.XCode/Code/Member.xml";
        var option = new EntityBuilderOption
        {
            //Partial = true,
        };
        var tables = ClassBuilder.LoadModels(file, option, out var atts);
        EntityBuilder.FixModelFile(file, option, atts, tables);

        option.Nullable = true;

        // 生成实体类
        option.Output = @"./Entity/";
        option.BaseClass = "I{name}";
        option.ModelNameForCopy = "I{name}";
        option.ChineseFileName = true;
        EntityBuilder.BuildTables(tables, option);

        // 生成简易模型类
        option.Output = @"Output/EntityModels/";
        option.ClassNameTemplate = "{name}Model";
        option.ModelNameForCopy = "I{name}";
        ModelBuilder.BuildModels(tables, option);

        // 生成简易接口
        option.BaseClass = null;
        option.ClassNameTemplate = null;
        option.Output = @"Output/EntityInterfaces/";
        InterfaceBuilder.BuildInterfaces(tables, option);

        // 拷贝输出到原始目录，仅测试使用
        foreach (var table in tables)
        {
            {
                var rs = File.ReadAllText($"Entity/{table.DisplayName}.cs".GetFullPath());
                var target = ReadTarget($"Code/Entity/{table.DisplayName}.cs", rs);
            }
            {
                var rs = File.ReadAllText($"Entity/{table.DisplayName}.Biz.cs".GetFullPath());
                var target = ReadTarget($"Code/Entity/{table.DisplayName}.Biz.cs", rs);
            }
            {
                var rs = File.ReadAllText($"Output/EntityModels/{table.Name}Model.cs".GetFullPath());
                var target = ReadTarget($"Code/EntityModels/{table.Name}Model.cs", rs);
            }
            {
                var rs = File.ReadAllText($"Output/EntityInterfaces/I{table.Name}.cs".GetFullPath());
                var target = ReadTarget($"Code/EntityInterfaces/I{table.Name}.cs", rs);
            }
        }

        {
            var rs = File.ReadAllText("Entity/日志.cs".GetFullPath());
            var target = ReadTarget("Code/Entity/日志.cs", rs);
            Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());
        }
        {
            var rs = File.ReadAllText("Entity/日志.Biz.cs".GetFullPath());
            var target = ReadTarget("Code/Entity/日志.Biz.cs", rs);
            Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());
        }
        {
            var rs = File.ReadAllText("Output/EntityModels/LogModel.cs".GetFullPath());
            var target = ReadTarget("Code/EntityModels/LogModel.cs", rs);
            Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());
        }
        {
            var rs = File.ReadAllText("Output/EntityInterfaces/ILog.cs".GetFullPath());
            var target = ReadTarget("Code/EntityInterfaces/ILog.cs", rs);
            Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());
        }

        {
            var rs = File.ReadAllText("Entity/用户日志.cs".GetFullPath());
            var target = ReadTarget("Code/Entity/用户日志.cs", rs);
            Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());
        }
        {
            var rs = File.ReadAllText("Entity/用户日志.Biz.cs".GetFullPath());
            var target = ReadTarget("Code/Entity/用户日志.Biz.cs", rs);
            Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());

            rs = File.ReadAllText("Output/EntityInterfaces/IUserLog.cs".GetFullPath());
            ReadTarget("Code/EntityInterfaces/IUserLog.cs", rs);
        }

        {
            var rs = File.ReadAllText("Entity/成员日志.cs".GetFullPath());
            var target = ReadTarget("Code/Entity/成员日志.cs", rs);
            Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());
        }
        {
            var rs = File.ReadAllText("Entity/成员日志.Biz.cs".GetFullPath());
            var target = ReadTarget("Code/Entity/成员日志.Biz.cs", rs);
            Assert.Equal(target.NormalizeNewLine(), rs.NormalizeNewLine());

            rs = File.ReadAllText("Output/EntityInterfaces/IMemberLog.cs".GetFullPath());
            ReadTarget("Code/EntityInterfaces/IMemberLog.cs", rs);
        }
    }

    [Theory(DisplayName = "新旧创建人字段名都能触发UserFilter")]
    [InlineData("CreateUserId", "UpdateUserId")]
    [InlineData("CreateUserID", "UpdateUserID")]
    public void UserFilterNameCompatible(String createName, String updateName)
    {
        var table = _tables.First(e => e.Name == "User").Clone() as IDataTable;
        foreach (var item in table!.Columns)
        {
            if (item.Name.EqualIgnoreCase("CreateUserId", "CreateUserID")) item.Name = createName;
            if (item.Name.EqualIgnoreCase("UpdateUserId", "UpdateUserID")) item.Name = updateName;
        }

        var builder = new EntityBuilder
        {
            Table = table,
            Option = new EntityBuilderOption { ConnName = "Test", Namespace = "Test", Nullable = true },
        };
        builder.Execute();
        builder.Clear();
        builder.Business = true;
        builder.Execute();
        var code = builder.ToString();

        Assert.Contains("Meta.Filters.Add(new UserFilter", code);
    }

    [Fact]
    public void BusinessTenantTable_ImplementsITenantScope()
    {
        var option = new EntityBuilderOption
        {
            ConnName = "Test",
            Namespace = "Test",
            Nullable = true,
        };

        var table = _tables.First(e => e.Name == "Role");
        var builder = new EntityBuilder
        {
            Table = table,
            AllTables = _tables,
            Option = option,
            Business = true,
        };

        builder.Execute();
        var code = builder.ToString();

        Assert.Contains("public partial class Role : Entity<Role>, ITenantScope", code);
        Assert.Contains("Meta.Filters.Add<TenantFilter>();", code);

        table = _tables.First(e => e.Name == "Tenant");
        builder = new EntityBuilder
        {
            Table = table,
            AllTables = _tables,
            Option = option,
        };

        builder.Execute();
        code = builder.ToString();

        Assert.DoesNotContain("public partial class Tenant : Entity<Tenant>, ITenantScope", code);
    }

    [Fact]
    public void UpgradeModuleNames_MigratesToFilters()
    {
        var file = Path.GetTempFileName();
        try
        {
            File.WriteAllText(file, """
public partial class Order : Entity<Order>, ITenantSource
{
    static Order()
    {
        // 过滤器 UserModule、TimeModule、IPModule
        // 处理当前已登录用户信息，可以由UserModule过滤器代劳
        Meta.Modules.Add<TenantModule>();
        Meta.Modules.Add<TimeModule>();
        Meta.Modules.Add<UserModule>();
        Meta.Modules.Add<IPModule>();
        Meta.Modules.Add<TraceModule>();
        Meta.Interceptors.Add<TenantInterceptor>();
        Meta.Interceptors.Add(new TenantInterceptor());
        Meta.Interceptors.Add<DataScopeInterceptor>();
        Meta.Interceptors.Add(new DataScopeInterceptor());
        Meta.Interceptors.Add<TimeInterceptor>();
        Meta.Interceptors.Add(new UserInterceptor { AllowEmpty = false });
        Meta.Interceptors.Add<IPInterceptor>();
        Meta.Interceptors.Add<TraceInterceptor>();
    }
}
""");

            var builder = new UpgradeEntityBuilder();
            Assert.True(builder.Upgrade(file));

            var text = File.ReadAllText(file);
            Assert.Contains("Meta.Filters.Add<TenantFilter>();", text);
            Assert.Contains("Meta.Filters.Add<TimeFilter>();", text);
            Assert.Contains("Meta.Filters.Add(new UserFilter { AllowEmpty = false });", text);
            Assert.Contains("Meta.Filters.Add<IPFilter>();", text);
            Assert.Contains("Meta.Filters.Add<TraceFilter>();", text);
            Assert.Contains("Meta.Filters.Add(new TenantFilter());", text);
            Assert.Contains("Meta.Filters.Add<DataScopeFilter>();", text);
            Assert.Contains("Meta.Filters.Add(new DataScopeFilter());", text);
            Assert.Contains("public partial class Order : Entity<Order>, ITenantScope", text);
            Assert.Contains("// 过滤器 UserFilter、TimeFilter、IPFilter", text);
            Assert.Contains("可以由UserFilter过滤器代劳", text);
            Assert.DoesNotContain("Meta.Modules", text);
            Assert.DoesNotContain("Meta.Interceptors", text);
            Assert.DoesNotContain("Module>", text);
            Assert.DoesNotContain("Interceptor>", text);
            Assert.DoesNotContain("ITenantSource", text);
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact(DisplayName = "检测XCode版本_沿项目引用链查找")]
    public void DetectXCodeVersion_FollowsProjectReference()
    {
        var root = Path.Combine(Path.GetTempPath(), "xcode-detect-" + Guid.NewGuid().ToString("N"));
        var appDir = Path.Combine(root, "App");
        var libDir = Path.Combine(root, "Lib");
        var entityDir = Path.Combine(appDir, "Areas", "School", "Models", "Entity");
        try
        {
            Directory.CreateDirectory(entityDir);
            Directory.CreateDirectory(libDir);
            File.WriteAllText(Path.Combine(appDir, "App.csproj"), """
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="..\Lib\Lib.csproj" />
  </ItemGroup>
</Project>
""");
            File.WriteAllText(Path.Combine(libDir, "Lib.csproj"), """
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <PackageReference Include="NewLife.XCode" Version="12.3.2026.1127-beta0723" />
  </ItemGroup>
</Project>
""");

            var version = EntityBuilder.DetectXCodeVersion(entityDir, 5);

            Assert.Equal("12.3.2026.1127-beta0723", version);
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    [Fact(DisplayName = "检测XCode版本_读取NuGet还原产物")]
    public void DetectXCodeVersion_ReadsNuGetAssets()
    {
        var root = Path.Combine(Path.GetTempPath(), "xcode-detect-" + Guid.NewGuid().ToString("N"));
        var appDir = Path.Combine(root, "App");
        var entityDir = Path.Combine(appDir, "Areas", "School", "Models", "Entity");
        try
        {
            Directory.CreateDirectory(entityDir);
            Directory.CreateDirectory(Path.Combine(appDir, "obj"));
            File.WriteAllText(Path.Combine(appDir, "App.csproj"), """
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <PackageReference Include="NewLife.Cube" Version="6.15.2026.1022" />
  </ItemGroup>
</Project>
""");
            File.WriteAllText(Path.Combine(appDir, "obj", "project.assets.json"), """
{
  "version": 3,
  "libraries": {
    "NewLife.Core/12.0.2026.1125-beta0539": { "type": "package" },
    "NewLife.XCode/12.3.2026.1127-beta0723": { "type": "package" }
  }
}
""");

            var version = EntityBuilder.DetectXCodeVersion(entityDir, 5);

            Assert.Equal("12.3.2026.1127-beta0723", version);
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    private class UpgradeEntityBuilder : EntityBuilder
    {
        public Boolean Upgrade(String file) => UpgradeModuleNames(file);
    }

    [Fact]
    public void FixModelFile()
    {
        // 加载模型文件，得到数据表
        var file = @"../../XUnitTest.XCode/Code/Member.xml";
        var option = new EntityBuilderOption();
        var tables = ClassBuilder.LoadModels(file, option, out var atts);
        EntityBuilder.FixModelFile(file, option, atts, tables);

        //atts["NameFormat"] = "underline";
        option.NameFormat = NameFormats.Underline;
        file = @"../../XUnitTest.XCode/Code/Member2.xml";
        EntityBuilder.FixModelFile(file, option, atts, tables);

        var xml = File.ReadAllText(file);
        Assert.Contains("Name", xml);
    }

    /// <summary>
    /// 验证：Map特性只有表@主键（无显示字段），且被映射表无Master/Name字段时，
    /// 不应生成孤立的[Map(...)]特性（缺少属性声明）
    /// </summary>
    [Fact]
    public void BuildMap_NoDisplayField_NoOrphanedMapAttribute()
    {
        // 构造 ProductRelease 表（无 Master 字段，无 Name 字段）
        var releaseTable = new XTable("ProductRelease") { Description = "产品版本" };
        var releaseId = (XField)releaseTable.CreateColumn();
        releaseId.Name = "Id";
        releaseId.DataType = typeof(Int32);
        releaseId.Identity = true;
        releaseId.PrimaryKey = true;
        releaseTable.Columns.Add(releaseId);

        var releaseVersion = (XField)releaseTable.CreateColumn();
        releaseVersion.Name = "Version";
        releaseVersion.DataType = typeof(String);
        releaseTable.Columns.Add(releaseVersion);

        // 构造 ProductPackage 表，ReleaseId 的 Map 只有 "ProductRelease@Id"（无显示字段）
        var packageTable = new XTable("ProductPackage") { Description = "产品发布包" };
        var pkgId = (XField)packageTable.CreateColumn();
        pkgId.Name = "Id";
        pkgId.DataType = typeof(Int32);
        pkgId.Identity = true;
        pkgId.PrimaryKey = true;
        packageTable.Columns.Add(pkgId);

        var releaseIdCol = (XField)packageTable.CreateColumn();
        releaseIdCol.Name = "ReleaseId";
        releaseIdCol.DataType = typeof(Int32);
        releaseIdCol.Map = "ProductRelease@Id";
        releaseIdCol.Description = "发布版本。所属发布版本";
        packageTable.Columns.Add(releaseIdCol);

        var allTables = new List<IDataTable> { releaseTable, packageTable };

        var option = new EntityBuilderOption
        {
            ConnName = "Test",
            Namespace = "Test",
            Nullable = true,
        };

        var builder = new EntityBuilder
        {
            Table = packageTable,
            AllTables = allTables,
            Option = option,
        };

        builder.Execute();
        var code = builder.ToString();

        Assert.NotEmpty(code);

        // 验证不存在孤立的[Map(...)]特性（即[Map后面紧跟空行或#endregion）
        Assert.DoesNotContain("[Map(nameof(ReleaseId)", code);

        // 验证仍然生成了对象引用属性（ProductRelease对象），且使用 Extends.Get 模式
        Assert.Contains("public ProductRelease? Release => Extends.Get(nameof(Release), k => ProductRelease.FindById(ReleaseId));", code);
    }

    [Fact(Skip = "跳过")]
    public void Merge()
    {
        // 加载模型文件，得到数据表
        var file = @"../../XUnitTest.XCode/Code/Member.xml";
        var option = new EntityBuilderOption();
        var tables = ClassBuilder.LoadModels(file, option, out var atts);

        // 生成实体类
        option.Output = @"./Entity/";
        option.Nullable = true;

        var builder = new EntityBuilder
        {
            AllTables = tables,
            Option = option.Clone(),
            Log = XTrace.Log,
        };

        builder.Load(tables.FirstOrDefault(e => e.Name == "User"));

        builder.Business = true;
        builder.Execute();
        //builder.Save(null, false, option.ChineseFileName);

        // 该文件需要手工维护，ReadTarget并不会回写
        var fileName = "Code/Entity/用户.Biz2.cs".GetBasePath();
        builder.Merge(fileName);

        {
            var rs = File.ReadAllText(fileName);
            var target = ReadTarget("Code/Entity/用户.Biz.cs", rs);
            //Assert.Equal(target, rs);

            // 扩展查询部分，由于插入在后面，无法进行相等比较
            var p1 = rs.IndexOf("#region 高级查询");
            var p2 = target.IndexOf("#region 高级查询");
            var str1 = rs.Substring(0, p1);
            var str2 = target.Substring(0, p2);
            Assert.Equal(str2, str1);
            //Assert.Contains("FindByName(String name)", rs);
            //Assert.Contains("FindAllByMail(String mail)", rs);
        }
    }

    [Fact]
    [DisplayName("数组字段生成强类型属性与数组转换")]
    public void ArrayColumn()
    {
        var table = DAL.CreateTable();
        table.Name = "ArrayModel";
        table.TableName = "ArrayModel";
        table.DbType = DatabaseType.SQLite;

        var id = table.CreateColumn();
        id.Name = "Id";
        id.ColumnName = "Id";
        id.DataType = typeof(Int32);
        id.PrimaryKey = true;
        id.Identity = true;
        id.Nullable = false;
        table.Columns.Add(id);

        var tags = table.CreateColumn();
        tags.Name = "Tags";
        tags.ColumnName = "Tags";
        tags.DataType = typeof(String[]);
        tags.RawType = "array(varchar)";
        tags.Nullable = true;
        tags.Length = -1;
        table.Columns.Add(tags);

        table.Fix();

        var option = new EntityBuilderOption
        {
            ConnName = "MyConn",
            Namespace = "Company.MyName",
            Nullable = true,
        };
        var builder = new EntityBuilder
        {
            Table = table,
            Option = option,
        };

        builder.Execute();

        var code = builder.ToString();
        Assert.Contains("public String[] Tags", code);
        Assert.Contains("_Tags = ValidHelper.ToStringArray(value);", code);
    }

    [Theory]
    [DisplayName("枚举列使用非整型存储时生成 ToEnum 转换")]
    [InlineData("XCode.Membership.SexKinds")]
    [InlineData("Route.Enums.XHRunType")]
    public void EnumColumnWithNonIntegerDataType(String enumType)
    {
        var code = BuildEnumColumnCode(typeof(String), enumType);

        Assert.Contains($"case \"RunType\": _RunType = ValidHelper.ToEnum<{enumType}>(value); break;", code);
        Assert.DoesNotContain($"ValidHelper.ToObject<{enumType}>", code);
    }

    [Fact]
    [DisplayName("整型枚举列保持原有转换代码")]
    public void EnumColumnWithIntegerDataType()
    {
        var code = BuildEnumColumnCode(typeof(Int32), "XCode.Membership.SexKinds");

        Assert.Contains("case \"RunType\": _RunType = (XCode.Membership.SexKinds)value.ToInt(); break;", code);
    }

    [Fact]
    [DisplayName("可解析的引用类型列继续生成 ToObject 转换")]
    public void ObjectColumnWithReferenceDataType()
    {
        var code = BuildEnumColumnCode(typeof(String), "XCode.Membership.User");

        Assert.Contains("case \"RunType\": _RunType = ValidHelper.ToObject<XCode.Membership.User>(value); break;", code);
    }

    private static String BuildEnumColumnCode(Type dataType, String enumType)
    {
        var table = DAL.CreateTable();
        table.Name = "EnumModel";
        table.TableName = "EnumModel";
        table.DbType = DatabaseType.SQLite;

        var id = table.CreateColumn();
        id.Name = "Id";
        id.ColumnName = "Id";
        id.DataType = typeof(Int32);
        id.PrimaryKey = true;
        id.Identity = true;
        id.Nullable = false;
        table.Columns.Add(id);

        var runType = table.CreateColumn();
        runType.Name = "RunType";
        runType.ColumnName = "RunType";
        runType.DataType = dataType;
        runType.Properties["Type"] = enumType;
        runType.Nullable = false;
        table.Columns.Add(runType);

        table.Fix();

        var builder = new EntityBuilder
        {
            Table = table,
            Option = new EntityBuilderOption
            {
                ConnName = "MyConn",
                Namespace = "Company.MyName",
                Nullable = true,
            },
        };

        builder.Execute();

        return builder.ToString();
    }

    [Theory]
    [DisplayName("高级查询Search方法的key参数跟随可空上下文")]
    [InlineData(true, "String? key")]
    [InlineData(false, "String key")]
    public void SearchKeyParameterRespectsNullableContext(Boolean nullable, String expected)
    {
        var table = _table.Clone() as IDataTable;
        Assert.NotNull(table);

        var builder = new EntityBuilder
        {
            Table = table,
            AllTables = _tables,
            Option = new EntityBuilderOption
            {
                ConnName = "Test",
                Namespace = "Test",
                Nullable = nullable,
            },
            Business = true,
        };
        builder.Execute();

        var code = builder.ToString();
        Assert.Contains(expected, code);
    }
}
