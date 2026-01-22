# Neat 项目单元测试编写教程

> **目标读者**: 刚接触 Neat 项目，需要编写测试的开发者。
> **前提**: 熟悉 C# 基础语法，已阅读《Visual Studio 单元测试工具使用教程》。

Neat 项目采用了 **xUnit** 作为测试框架，**FluentAssertions** 作为断言库。我们的测试分为两类：
1.  **单元测试 (UnitTests)**: 测工具类、扩展方法、纯逻辑。速度快。
2.  **集成测试 (IntegrationTests)**: 测 API 接口、数据库交互。速度稍慢但更可靠。

---

## 1. 编写单元测试 (Unit Test)

**场景**: 你写了一个新的 Helper 方法，或者一个复杂的正则表达式验证，你想确认它好不好用。

### 步骤
1.  在 `server/tests/UnitTests` 项目中，建立与业务代码对应的文件夹结构（如 `Core/Helpers`）。
2.  新建一个类，命名为 `UserHelperTests.cs` (被测类名 + Tests)。
3.  **直接复制**下面的模板：

```csharp
using FluentAssertions; // 1. 引用断言库
using Xunit;           // 2. 引用测试框架

namespace UnitTests.Core.Helpers
{
    public class StringHelperTests
    {
        // [Fact] 标记这是一个普通测试方法
        [Fact]
        public void IsEmail_WithValidEmail_ShouldReturnTrue()
        {
            // 1. Arrange (准备): 准备数据
            var email = "test@example.com";

            // 2. Act (执行): 调用你要测试的方法
            // 假设这是你写的一个扩展方法
            var result = Core.Helpers.StringHelper.IsEmail(email);

            // 3. Assert (断言): 验证结果是否符合预期
            // 翻译：result 应该是 True
            result.Should().BeTrue(); 
        }

        // [Theory] 标记这是一个参数化测试，可以传多组数据
        [Theory]
        [InlineData("invalid-email")]
        [InlineData("test@")]
        [InlineData("@example.com")]
        public void IsEmail_WithInvalidEmail_ShouldReturnFalse(string invalidEmail)
        {
            // Act
            var result = Core.Helpers.StringHelper.IsEmail(invalidEmail);

            // Assert
            result.Should().BeFalse();
        }
    }
}
```

### 核心技巧
*   **方法命名**: `MethodName_Condition_Expectation` (方法名_在什么条件下_应该得到什么结果)。
*   **Should()**: 我们使用 FluentAssertions，它的以此读起来像英语句子。例如：
    *   `result.Should().Be(5);`
    *   `result.Should().NotBeNull();`
    *   `result.Should().StartWith("http");`
    *   `action.Should().Throw<Exception>();` (测异常)

---

## 2. 编写集成测试 (Integration Test)

**场景**: 你写好了一个 Controller (如 `QuestionBankController`)，想测一下它的 `GetPage` 接口能不能正常查库、返回数据。

Neat 项目已经配置好了 `CustomWebApplicationFactory`，它会在内存中启动一个测试服务器，并使用**内存数据库 (InMemory DB)**，所以你不用担心弄脏真实的数据库。

### 步骤
1.  在 `server/tests/IntegrationTests/Api` 目录下新建测试类。
2.  **直接复制**下面的模板：

```csharp
using Xunit;
using FluentAssertions;
using System.Net.Http.Json;
using IntegrationTests.Setup; // 必须引用这个命名空间
using Domain.Dtos.Testing;    // 引用你的 DTO
using System.Net;

namespace IntegrationTests.Api
{
    // 1. 继承 IClassFixture<CustomWebApplicationFactory<Program>>
    // 这会让 xUnit 在运行这个类之前，先启动我们的测试服务器
    public class QuestionBankApiTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        // 2. 构造函数注入 Factory
        public QuestionBankApiTests(CustomWebApplicationFactory<Program> factory)
        {
            // 创建一个模拟的 HTTP 客户端
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetPage_ShouldReturnOk()
        {
            // Arrange
            // 准备查询参数，假设我们要查第一页
            var url = "/api/testing/question-bank/page?pageIndex=1&pageSize=10";

            // Act
            // 模拟发送 GET 请求
            var response = await _client.GetAsync(url);

            // Assert
            // 1. 验证状态码是 200 OK
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            // 2. 读取返回内容 (假设返回的是标准的 PaginationList 结构)
            // dynamic 可以偷懒，或者你可以写具体的类型
            var result = await response.Content.ReadFromJsonAsync<dynamic>();
            
            // 3. 简单的验证
            ((int)result.total).Should().BeGreaterThanOrEqualTo(0);
        }

        [Fact]
        public async Task Add_WithValidData_ShouldSuccess()
        {
            // Arrange
            // 只有登录才能添加，我们需要模拟 Token (进阶话题，目前先假设接口允许匿名或 Factory 已处理 Auth)
            var newBank = new QuestionBankReqDto 
            { 
                Title = "单元测试专用题库", 
                Description = "自动创建的" 
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/testing/question-bank", newBank);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            // 验证库里真的有了? (这是集成测试的强大之处，你可以再查一遍)
            // var checkResponse = await _client.GetAsync("/api/testing/question-bank/options");
            // ...
        }
    }
}
```

---

## 3. 如何解决“需要登录”的问题？

目前的集成测试中最麻烦的是 Auth。大部分接口都有 `[Authorize]` 标签。
如果直接调，会返回 `401 Unauthorized`。

**解决方案**:
我们在 `CustomWebApplicationFactory` 中封装了一个 `AuthenticateAsync` 辅助方法，它可以帮你自动完成登录（包括验证码处理）并设置好 Token。

**使用方法**：

```csharp
public class QuestionBankApiTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory<Program> _factory; // 1. 保存 Factory 引用

    public QuestionBankApiTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetPage_WithAuth_ShouldReturnOk()
    {
        // Arrange
        // 一行代码完成登录！默认使用 admin 账号
        await _factory.AuthenticateAsync(_client); 

        // Act
        // 现在可以调用需要登录的接口了
        var response = await _client.GetAsync("/api/testing/question-bank/page");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
```

> **注意**：`AuthenticateAsync` 方法默认使用 `admin / 123456` 登录。如果你需要测试其他用户，可以传参：`await _factory.AuthenticateAsync(_client, "teacher", "123456");` (前提是数据库里得有这个用户)。


---

## 4. 总结

1.  **想测逻辑细节** (如正则、计算) -> 写 **UnitTests**。
2.  **想测接口通不通** (如 SQL 报错、参数绑定) -> 写 **IntegrationTests**。
3.  **遇到红灯 (Fail)** -> 下断点调试，不要猜。
4.  **复制粘贴** -> 善用上面的模板，把类名改改就能用。
