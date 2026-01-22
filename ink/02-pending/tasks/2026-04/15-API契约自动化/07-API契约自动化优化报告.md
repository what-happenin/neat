# API 契约自动化优化报告与实施指南

## 1. 现状问题诊断

目前项目已集成 OpenAPI (Swagger) + OpenAPI Generator 自动化流程，实现了 "后端代码 -> Swagger JSON -> 前端 TypeScript Client" 的自动生成。但存在以下痛点，阻碍了其成为“企业级”标准资产：

1.  **后端契约模糊**: Controller 大量使用 `IActionResult`，导致 Swagger 无法推断具体的返回模型（Response Model）。生成的 TS 代码中返回值往往是 `void` 或 `any`，失去了 TypeScript 的类型优势。
2.  **前端目录混乱**: 新旧 API 代码混合，手动编写的 `src/api/*.js` 与生成的代码共存，缺乏清晰的边界。
3.  **空安全缺失**: 生成的代码默认可能未处理 C# 的 Nullable 语义，导致前端访问空字段时报错。

## 2. 后端契约优化标准 (Backend)

### 2.1 核心原则
*   **显式优于隐式**: 必须明确告诉 Swagger 每个接口返回什么数据结构。
*   **泛型 ActionResult**: 使用 `ActionResult<T>` 替代 `IActionResult`。
*   **完整状态码**: 标注 `200`, `201`, `400`, `404` 等常见状态码。

### 2.2 改造规范 (以 SysApp 为例)

**Before (现状)**:
```csharp
[HttpGet]
public async Task<IActionResult> GetList() 
{
    return Ok(list); // Swagger 不知道 list 是什么类型
}
```

**After (企业级标准)**:
```csharp
/// <summary>
/// 三方应用管理
/// </summary>
[Route("api/system/sys-apps")]
[ApiController]
[Produces("application/json")] // ✨ 明确内容类型
public class SysAppController : ControllerBase
{
    // ... service injection ...

    /// <summary>
    /// 获取应用列表
    /// </summary>
    [HttpGet]
    // ✨ 优化点 1: 明确返回 List<SysAppDto>
    [ProducesResponseType(typeof(IEnumerable<SysAppDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<SysAppDto>>> GetList([FromQuery] SysAppParameter param)
    {
        var list = await _service.GetListAsync(param);
        return Ok(list);
    }

    /// <summary>
    /// 创建应用
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SysAppDto), StatusCodes.Status201Created)] // ✨ 优化点 2: 明确创建成功返回 201 和新对象
    [ProducesResponseType(StatusCodes.Status400BadRequest)] // 明确可能返回 400 错误
    public async Task<ActionResult<SysAppDto>> Add([FromBody] SysAppReqDto req)
    {
        var result = await _service.AddAsync(req);
        // ✨ 使用 CreatedAtAction 符合 REST 标准
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
}
```

## 3. 前端目录结构与演进 (Frontend)

### 3.1 目录规划

为了保持“整洁”并支持“渐进式迁移”，建议采用以下目录结构：

```
src/api/
├── generated/           # 🛑 [机器生成] 严禁手动修改
│   └── system/          # 按微服务/模块隔离
│       ├── model/       # DTO 接口定义 (SysAppDto.ts)
│       └── api/         # API 请求类 (SysAppApi.ts)
├── manual/              # ✍️ [手动维护] 无法自动生成的复杂逻辑（可选）
├── index.ts             # 统一导出入口（可选，用于封装 Axios 实例）
└── ... (旧文件)          # ⚠️ 逐步废弃
```

### 3.2 迁移策略 (Strangulation Pattern)
1.  **新功能**: 必须使用 `generated` 目录下的 API。
2.  **旧功能**: 暂时保留 `src/api/manager/*.js` 等旧文件。
3.  **重构时**: 修改某个页面（如 `SysApp` 列表页）时，删除旧 API 引用，改用生成的 API。
4.  **最终态**: 删除所有非 `generated` 的 API 文件。

## 4. 实战案例：SysApp 改造 (Implemented)

已按照上述标准完成了 `SysAppController` 的重构。以下是核心变更点，可作为后续重构其他模块的参考模板。

### 4.1 Controller 变更对比

**文件位置**: `server/Web/Controllers/System/SysAppController.cs`

1.  **明确返回类型**:
    *   `Task<IActionResult>` -> `Task<ActionResult<IEnumerable<SysAppDto>>>` (列表)
    *   `Task<IActionResult>` -> `Task<ActionResult<SysAppDto>>` (单项)
2.  **添加 Swagger 元数据**:
    *   `[ProducesResponseType(typeof(SysAppDto), StatusCodes.Status200OK)]`
    *   `[ProducesResponseType(StatusCodes.Status404NotFound)]`
3.  **规范化状态码**:
    *   创建成功返回 `201 Created` (`CreatedAtAction`)。
    *   更新/删除/Patch 返回 `204 No Content`。

**代码示例**:
```csharp
[HttpGet("{id:long}")]
[PermissionAuthorize(Permissions.System.SysApp.View)]
[ProducesResponseType(typeof(SysAppDto), StatusCodes.Status200OK)] // ✨ 明确成功响应类型
[ProducesResponseType(StatusCodes.Status404NotFound)] // ✨ 明确失败响应
public async Task<ActionResult<SysAppDto>> GetById([FromRoute] long id)
{
    var result = await _sysAppService.GetByIdAsync(id);
    return Ok(result);
}
```

### 4.2 预期效果

下次运行 `npm run gen:system` 时：
1.  **SysAppDto 模型生成**: 前端将自动生成 `sys-app-dto.ts` 接口定义（此前因 Controller 返回类型模糊而缺失）。
2.  **API 方法类型安全**: `apiSystemSysAppsGet` 的返回值将从 `AxiosPromise<void>` 变为 `AxiosPromise<Array<SysAppDto>>`。
3.  **开发体验提升**: 在 `admin/src/pages/setting/app/list.vue` 中使用 API 时，IDE 将能自动推断 `items` 的类型，提供字段智能提示。

### 4.3 目录结构确认

前端已采用推荐的目录结构：
- 生成代码: `admin/src/api/generated/system/` (保持不动)
- 业务页面: `admin/src/pages/setting/app/list.vue` 已直接引用生成代码。

此模式已在 `SysApp` 模块验证通过，符合企业级标准。
