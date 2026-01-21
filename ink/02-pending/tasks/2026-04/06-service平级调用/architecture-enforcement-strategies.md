# 如何强制执行服务层级架构：防腐化策略指南

## 1. 核心问题分析
在同一个物理程序集（`Services.dll`）中，命名空间（Namespace）仅仅是逻辑上的分组，编译器**不会阻止** `Services.System` 引用 `Services.Learning`。

完全依赖“开发规范文档”或“代码注释”通常是无效的，因为：
- 新人入职可能不看文档。
- 赶进度时容易打破规则（"就引用一次，以后再改"）。
- IDE 的智能提示会“好心”地帮你引入不该引用的命名空间。

要真正解决这个问题，我们需要从**物理隔离**、**自动化测试守护**、**框架级约束**三个维度入手。

---

## 2. 解决方案一：物理拆分 (Physical Separation) —— **最彻底的方案**

这是最“硬”的手段。编译器是最好的警察。

### 实施方案
将现有的 `Neat.Services` 项目拆分为两个（或多个）独立的 `.csproj` 项目：

1.  **`Neat.Services.Core.csproj` (L0 基础层)**
    -   包含：`System` (User, Config, File), `Notification`。
    -   引用：仅引用 `Domain`。
    -   **特点**：这个项目根本不知道“课程”、“会员”的存在。如果你试图在这里写 `using Services.Learning`，VS 会直接报错，无法编译。

2.  **`Neat.Services.Business.csproj` (L1 业务层)**
    -   包含：`Learning`, `Member`, `Article`。
    -   引用：引用 `Domain` 和 `Neat.Services.Core`。
    -   **特点**：可以调用基础服务，但基础服务无法反向调用它（否则会产生循环引用错误）。

### 优缺点
- ✅ **优点**：100% 杜绝反向引用，编译器强制执行。
- ❌ **缺点**：增加了项目数量，初期拆分工作量大（需要解耦现有的纠缠代码）。

---

## 3. 解决方案二：架构守护测试 (Architecture Testing) —— **最高性价比方案**

如果你不想大动干戈拆分项目，可以使用单元测试来“守护”架构。
推荐使用 .NET 社区流行的库：**[NetArchTest](https://github.com/BenMorris/NetArchTest)**。

### 实施方案
在你的测试项目（`Neat.Tests`）中添加一个架构测试类，专门检查依赖关系。

#### 代码示例
```csharp
using NetArchTest.Rules;

public class ArchitectureTests
{
    [Fact]
    public void System_Module_Should_Not_Depend_On_Business_Modules()
    {
        // 定义 L0 基础层所在的命名空间
        var result = Types.InAssembly(typeof(UserService).Assembly)
            .That()
            .ResideInNamespace("Services.System") // 选中 System 下的所有类
            .ShouldNot()
            .HaveDependencyOn("Services.Learning") // 严禁引用 Learning
            .And()
            .ShouldNot()
            .HaveDependencyOn("Services.Member")   // 严禁引用 Member
            .GetResult();

        // 如果 System 中有任何代码引用了 Learning，这里会直接断言失败，并列出违规的类名
        Assert.True(result.IsSuccessful, "基础模块违反了架构分层原则！请检查 System 模块是否引用了业务模块。");
    }
}
```

### 优缺点
- ✅ **优点**：
    - 不改动现有项目结构。
    - **CI/CD 集成**：每次提交代码或 PR 时自动运行，违规直接红灯，禁止合并。
    - 成本极低，写个测试只需要 10 分钟。
- ❌ **缺点**：
    - 反馈略有延迟（需要运行测试才知道，而不是写代码时立刻报错）。

---

## 4. 解决方案三：ABP 框架的解决之道 (Modular Architecture)

你提到的 ABP (ASP.NET Boilerplate / ABP vNext) 是业界标杆，它采用的是 **“模块化开发 (Modularity)”** 策略，本质上是 **方案一（物理拆分）的极致版**。

### ABP 是怎么做的？
ABP 认为每个模块（Identity, CMS, Blog, Saas）都应该是一个**独立的 NuGet 包**。

1.  **物理隔离**：
    - `Volo.Abp.Identity.Application.dll` 是一个独立的程序集。
    - `Volo.CmsKit.Application.dll` 是另一个独立的程序集。
    - 它们之间互不引用。

2.  **事件总线 (EventBus)**：
    - 当 Identity 模块创建一个用户时，它只管发一个 `UserCreatedEto`。
    - CMS 模块订阅这个事件来初始化作者档案。
    - **解耦**：Identity 不需要知道 CMS 的存在。

3.  **弱类型/配置化集成**：
    - 如果必须调用，ABP 有时会使用通过 `FeatureManagement` 或配置接口来间接交互，而不是直接的方法调用。

### 对 Neat 的启示
ABP 的模式说明：**要彻底解决纠缠，必须把模块当成独立产品来设计，而不是同一个大项目里的文件夹。**

---

## 5. 针对 Neat 项目的落地建议

考虑到项目当前还在开发迭代中，完全物理拆分可能动作太大。建议按以下步骤推进：

### 第一步：引入架构测试 (立即执行)
不要只靠文档约束，要在 `Neat.Tests` 中加入 `NetArchTest`。
- 这是“最低成本、最高收益”的手段。
- 它能像 CI 警察一样，在此后的每一次提交中保护你的架构不劣化。

### 第二步：利用 IDE 提示 (辅助)
在 `.editorconfig` 中虽然难以配置复杂的层级依赖，但可以通过规范 Review 流程：
- 凡是 `Services/System` 下的文件，Reviewer 只要看到 `using Services.Learning;` 立刻打回。

### 第三步：关键路径事件化 (重构)
对于已经存在的“坏味道”（如 `NotifyService` 强依赖业务实体）：
- 采用之前文档提到的 **L2 聚合层** 或 **事件驱动** 进行剥离。

### 总结
> **不要相信人的自律，要相信机器的约束。**
> 初期用 **NetArchTest** 建立防线，后期随着模块壮大，再考虑将其拆分为独立的物理程序集 (`Neat.Services.Core` vs `Neat.Services.Biz`)。
