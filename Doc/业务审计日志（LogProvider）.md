# 业务审计日志（LogProvider/LogEntity）

XCode Membership 内置**业务审计日志**机制，将增删改操作自动记录到数据库，提供字段级变更追踪、用户溯源和操作链接。

---

## 1. 核心组件

| 类 | 职责 |
|---|---|
| `LogProvider` | 日志写入门面，自动填充用户信息，构建变更摘要 |
| `LogEntity<T>` | 实体基类，重写 Insert/Update/Delete 后自动调用 `LogProvider` |
| `Log`（Membership 实体） | 日志数据库表，存储所有操作记录 |

---

## 2. LogProvider 用法

### 2.1 全局访问点

```csharp
LogProvider.Provider.WriteLog(typeof(User), "登录", true, "管理员登录成功");
```

`LogProvider.Provider` 是静态单例，Cube 在启动时可替换为子类实现。

### 2.2 主要方法

| 方法 | 说明 |
|------|------|
| `WriteLog(type, action, success, remark)` | 以类型为分类写日志 |
| `WriteLog(category, action, success, remark)` | 以字符串为分类写日志 |
| `WriteLog(action, entity, error?)` | **实体对象日志**，自动构建字段摘要（见下） |
| `CreateLog(…)` | 构造但不写入，适合批量 / 延迟写 |
| `AsLog(category)` | 转换为标准 `ILog` 接口，接入 NewLife 日志体系 |

### 2.3 实体对象日志（WriteLog 字段级追踪）

```csharp
// 在 Valid() 或重写方法中调用
LogProvider.Provider.WriteLog("修改", this);
// 输出示例：Name=旧名 -> 新名,Age=25 -> 26
```

- **"添加"/"删除"**：记录所有非空、非零字段
- **"修改"**：对比 `Dirtys`（脏数据字典，记录旧值）和当前值，输出 `字段=旧值 -> 新值`；旧值等于新值的脏字段会被跳过，避免残留脏标记产生 `0 -> 0` 之类的假变更
- **凭据字段**（`SensitiveDataMasker.IsSensitiveName`，如 `Password`/`AppSecret`/`AccessToken`）以及显式 `ItemType=password` 的只写字段：按脱敏模式掩码，完全模式下记录为 `***`

### 2.4 备注文本脱敏

`CreateLog` 写入前统一调用 `SensitiveDataMasker.Redact`，按 `XCode:LogMaskMode` 掩码备注中的密钥、口令与令牌，适配两类形态：

- JSON 报文：`{"Secret":"$md5$..."}` → `{"Secret":"***"}`
- 查询串/键值文本：`secret=abc123&clientId=...` → `secret=***&clientId=...`

脱敏模式按严格程度递增，默认 `Full`：

| 模式 | 备注文本 | 实体字段 |
|------|----------|----------|
| `Off` | 原样记录 | 原样记录 |
| `PasswordOnly` | 口令全掩，密钥与令牌原样 | 同左 |
| `Partial` | 口令全掩，密钥与令牌保留头尾：`secret=abcd****ijkl` | 同左 |
| `Full` | 全部凭据整值掩码 | 全部敏感字段记为 `***` |

约定：

- 口令类（`password`/`pwd`/`pass`）在任何模式下都全掩，不保留头尾
- 部分模式中间固定四位星号，不泄漏原值长度；值短于 12 位时退化为全掩
- 只识别“凭据字段名 + 分隔符 + 值”，普通叙述文本（如 `Secret validation failed`）原样保留
- 实体字段日志同样识别显式标记为只写（`ItemType=password`）的字段
- 掩码只作用于新写入的日志，历史数据不变
- `Off` 会把凭据明文写入数据库，仅限本地调试

### 2.5 自动填充用户信息

`CreateLog` 内部会调用：

```csharp
var user = ManageProvider.Provider?.Current;
if (user != null)
{
    log.CreateUserID = user.ID;
    log.UserName     = user.ToString();
}
log.CreateIP = ManageProvider.UserHost;
```

无需手动传入用户，Cube 环境下自动来自当前请求上下文。

---

## 3. LogEntity 基类

继承 `LogEntity<TEntity>` 让实体**自动在每次 Insert/Update/Delete 时写日志**，无需任何额外代码：

```csharp
[DisplayName("产品")]
[BindTable("Product", Description = "产品")]
public class Product : LogEntity<Product>
{
    // 无需任何额外代码，Insert/Update/Delete 均自动写日志
}
```

实现原理（`LogEntity` 内部）：

```csharp
public override Int32 Insert()
{
    var err = "";
    try   { return base.Insert(); }
    catch (Exception ex) { err = ex.Message; throw; }
    finally { LogProvider.Provider.WriteLog("添加", this, err); }
}

public override Int32 Update()
{
    // 必须在 base.Update() 前记录，因为保存后脏数据会清空
    if (HasDirty) LogProvider.Provider.WriteLog("修改", this);
    return base.Update();
}
```

> ⚠️ `Update()` 中**必须在保存前**调用 `WriteLog`，因修改后脏字典会清空，日志将记不到旧值。

---

## 4. 手动写日志示例

### Valid() 中的操作审计

```csharp
public override Boolean Valid(DataMethod method)
{
    if (method == DataMethod.Delete)
    {
        // 记录删除前的实体数据
        LogProvider.Provider.WriteLog("删除", this);
        return true;
    }
    return base.Valid(method);
}
```

### 自定义业务操作

```csharp
// 审批操作
LogProvider.Provider.WriteLog(typeof(Order), "审批", true,
    $"订单 {OrderNo} 审批通过，金额 {Amount} 元");
```

### 与标准日志接口互通

```csharp
// 获取 ILog 实例写不带实体上下文的消息
var log = LogProvider.Provider.AsLog("系统管理");
log.Info("启动 重置缓存 操作");
```

---

## 5. Enable 开关

```csharp
// 全局禁用（如压测/迁移场景）
LogProvider.Provider.Enable = false;
```

---

## 关联阅读

- `/xcode/membership_guide`（Membership 实体用法总览）
- `/xcode/manage_provider`（用户上下文、`ManageProvider.Provider.Current`）
- `/xcode/entity_valid`（Valid 中触发日志的典型位置）
