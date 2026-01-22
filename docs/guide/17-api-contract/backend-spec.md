---
title: 后端契约开发规范
order: 20
lastUpdated: true
---

# 后端契约开发规范

> **目标**: 编写清晰、明确的 Controller 代码，使 Swagger 能生成精准的 OpenAPI 文档，从而让前端生成的代码具备完整的类型信息。

## 1. 核心原则

1.  **显式优于隐式**: 必须明确告诉 Swagger 每个接口返回什么数据结构。
2.  **泛型 ActionResult**: 使用 `ActionResult<T>` 替代 `IActionResult`。
3.  **完整状态码**: 标注 `200`, `201`, `400`, `404` 等常见状态码。

## 2. Controller 编写规范

### 2.1 必须指定 Attributes

为了生成准确的文档，每个 Action 方法必须包含以下 Attributes：

*   `[ProducesResponseType]`: 定义不同状态码下的返回类型。
*   `[HttpGet]`/`[HttpPost]` 等: 定义 HTTP 动词。

### 2.2 标准示例 (SysApp)

以下是一个符合企业级标准的 Controller 示例：

```csharp
/// <summary>
/// 三方应用管理
/// </summary>
[Route("api/system/sys-apps")]
[ApiController]
[Produces("application/json")] // ✨ 1. 明确默认响应格式
public class SysAppController : ControllerBase
{
    /// <summary>
    /// 获取应用列表
    /// </summary>
    [HttpGet]
    // ✨ 2. 明确成功(200)时返回 List<SysAppDto>
    [ProducesResponseType(typeof(IEnumerable<SysAppDto>), StatusCodes.Status200OK)] 
    public async Task<ActionResult<IEnumerable<SysAppDto>>> GetList([FromQuery] SysAppParameter param)
    {
        var list = await _service.GetListAsync(param);
        return Ok(list);
    }

    /// <summary>
    /// 获取单条详情
    /// </summary>
    [HttpGet("{id:long}")]
    // ✨ 3. 明确成功返回对象，失败返回 404
    [ProducesResponseType(typeof(SysAppDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SysAppDto>> GetById([FromRoute] long id)
    {
        var result = await _sysAppService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// 创建应用
    /// </summary>
    [HttpPost]
    // ✨ 4. 创建成功返回 201 Created
    [ProducesResponseType(typeof(SysAppDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SysAppDto>> Create([FromBody] SysAppReqDto req)
    {
        var result = await _service.AddAsync(req);
        // 符合 RESTful 标准
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    
    /// <summary>
    /// 删除应用
    /// </summary>
    [HttpDelete("{id}")]
    // ✨ 5. 删除成功返回 204 No Content (无包体)
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(long id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
```

## 3. 常见误区纠正

### ❌ 错误写法
```csharp
[HttpGet]
public async Task<IActionResult> GetList() 
{
    return Ok(list); // Swagger 不知道 list 是什么类型
}
```
**后果**: 前端生成的 TypeScript 代码中，返回值类型为 `void` 或 `any`，失去类型检查能力。

### ✅ 正确写法
```csharp
[HttpGet]
[ProducesResponseType(typeof(List<SysAppDto>), 200)]
public async Task<ActionResult<List<SysAppDto>>> GetList() 
{
    return Ok(list);
}
```
**后果**: 前端生成的 TypeScript 代码明确返回 `Array<SysAppDto>`，IDE 可智能提示字段。
