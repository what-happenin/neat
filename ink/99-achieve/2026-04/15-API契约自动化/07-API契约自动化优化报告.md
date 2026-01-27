# API å¥‘çº¦è‡ªåŠ¨åŒ–ä¼˜åŒ–æŠ¥å‘Šä¸å®æ–½æŒ‡å—

## 1. ç°çŠ¶é—®é¢˜è¯Šæ–­

ç›®å‰é¡¹ç›®å·²é›†æˆ OpenAPI (Swagger) + OpenAPI Generator è‡ªåŠ¨åŒ–æµç¨‹ï¼Œå®ç°äº† "åç«¯ä»£ç  -> Swagger JSON -> å‰ç«¯ TypeScript Client" çš„è‡ªåŠ¨ç”Ÿæˆã€‚ä½†å­˜åœ¨ä»¥ä¸‹ç—›ç‚¹ï¼Œé˜»ç¢äº†å…¶æˆä¸ºâ€œä¼ä¸šçº§â€æ ‡å‡†èµ„äº§ï¼š

1.  **åç«¯å¥‘çº¦æ¨¡ç³Š**: Controller å¤§é‡ä½¿ç”¨ `IActionResult`ï¼Œå¯¼è‡´ Swagger æ— æ³•æ¨æ–­å…·ä½“çš„è¿”å›æ¨¡å‹ï¼ˆResponse Modelï¼‰ã€‚ç”Ÿæˆçš„ TS ä»£ç ä¸­è¿”å›å€¼å¾€å¾€æ˜¯ `void` æˆ– `any`ï¼Œå¤±å»äº† TypeScript çš„ç±»å‹ä¼˜åŠ¿ã€‚
2.  **å‰ç«¯ç›®å½•æ··ä¹±**: æ–°æ—§ API ä»£ç æ··åˆï¼Œæ‰‹åŠ¨ç¼–å†™çš„ `src/api/*.js` ä¸ç”Ÿæˆçš„ä»£ç å…±å­˜ï¼Œç¼ºä¹æ¸…æ™°çš„è¾¹ç•Œã€‚
3.  **ç©ºå®‰å…¨ç¼ºå¤±**: ç”Ÿæˆçš„ä»£ç é»˜è®¤å¯èƒ½æœªå¤„ç† C# çš„ Nullable è¯­ä¹‰ï¼Œå¯¼è‡´å‰ç«¯è®¿é—®ç©ºå­—æ®µæ—¶æŠ¥é”™ã€‚

## 2. åç«¯å¥‘çº¦ä¼˜åŒ–æ ‡å‡† (Backend)

### 2.1 æ ¸å¿ƒåŸåˆ™
*   **æ˜¾å¼ä¼˜äºéšå¼**: å¿…é¡»æ˜ç¡®å‘Šè¯‰ Swagger æ¯ä¸ªæ¥å£è¿”å›ä»€ä¹ˆæ•°æ®ç»“æ„ã€‚
*   **æ³›å‹ ActionResult**: ä½¿ç”¨ `ActionResult<T>` æ›¿ä»£ `IActionResult`ã€‚
*   **å®Œæ•´çŠ¶æ€ç **: æ ‡æ³¨ `200`, `201`, `400`, `404` ç­‰å¸¸è§çŠ¶æ€ç ã€‚

### 2.2 æ”¹é€ è§„èŒƒ (ä»¥ SysApp ä¸ºä¾‹)

**Before (ç°çŠ¶)**:
```csharp
[HttpGet]
public async Task<IActionResult> GetList()
{
    return Ok(list); // Swagger ä¸çŸ¥é“ list æ˜¯ä»€ä¹ˆç±»å‹
}
```

**After (ä¼ä¸šçº§æ ‡å‡†)**:
```csharp
/// <summary>
/// ä¸‰æ–¹åº”ç”¨ç®¡ç†
/// </summary>
[Route("api/system/sys-apps")]
[ApiController]
[Produces("application/json")] // âœ¨ æ˜ç¡®å†…å®¹ç±»å‹
public class SysAppController : ControllerBase
{
    // ... service injection ...

    /// <summary>
    /// è·å–åº”ç”¨åˆ—è¡¨
    /// </summary>
    [HttpGet]
    // âœ¨ ä¼˜åŒ–ç‚¹ 1: æ˜ç¡®è¿”å› List<SysAppDto>
    [ProducesResponseType(typeof(IEnumerable<SysAppDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<SysAppDto>>> GetList([FromQuery] SysAppParameter param)
    {
        var list = await _service.GetListAsync(param);
        return Ok(list);
    }

    /// <summary>
    /// åˆ›å»ºåº”ç”¨
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SysAppDto), StatusCodes.Status201Created)] // âœ¨ ä¼˜åŒ–ç‚¹ 2: æ˜ç¡®åˆ›å»ºæˆåŠŸè¿”å› 201 å’Œæ–°å¯¹è±¡
    [ProducesResponseType(StatusCodes.Status400BadRequest)] // æ˜ç¡®å¯èƒ½è¿”å› 400 é”™è¯¯
    public async Task<ActionResult<SysAppDto>> Add([FromBody] SysAppReqDto req)
    {
        var result = await _service.AddAsync(req);
        // âœ¨ ä½¿ç”¨ CreatedAtAction ç¬¦åˆ REST æ ‡å‡†
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
}
```

## 3. å‰ç«¯ç›®å½•ç»“æ„ä¸æ¼”è¿› (Frontend)

### 3.1 ç›®å½•è§„åˆ’

ä¸ºäº†ä¿æŒâ€œæ•´æ´â€å¹¶æ”¯æŒâ€œæ¸è¿›å¼è¿ç§»â€ï¼Œå»ºè®®é‡‡ç”¨ä»¥ä¸‹ç›®å½•ç»“æ„ï¼š

```
src/api/
â”œâ”€â”€ generated/           # ğŸ›‘ [æœºå™¨ç”Ÿæˆ] ä¸¥ç¦æ‰‹åŠ¨ä¿®æ”¹
â”‚   â””â”€â”€ system/          # æŒ‰å¾®æœåŠ¡/æ¨¡å—éš”ç¦»
â”‚       â”œâ”€â”€ model/       # DTO æ¥å£å®šä¹‰ (SysAppDto.ts)
â”‚       â””â”€â”€ api/         # API è¯·æ±‚ç±» (SysAppApi.ts)
â”œâ”€â”€ manual/              # âœï¸ [æ‰‹åŠ¨ç»´æŠ¤] æ— æ³•è‡ªåŠ¨ç”Ÿæˆçš„å¤æ‚é€»è¾‘ï¼ˆå¯é€‰ï¼‰
â”œâ”€â”€ index.ts             # ç»Ÿä¸€å¯¼å‡ºå…¥å£ï¼ˆå¯é€‰ï¼Œç”¨äºå°è£… Axios å®ä¾‹ï¼‰
â””â”€â”€ ... (æ—§æ–‡ä»¶)          # âš ï¸ é€æ­¥åºŸå¼ƒ
```

### 3.2 è¿ç§»ç­–ç•¥ (Strangulation Pattern)
1.  **æ–°åŠŸèƒ½**: å¿…é¡»ä½¿ç”¨ `generated` ç›®å½•ä¸‹çš„ APIã€‚
2.  **æ—§åŠŸèƒ½**: æš‚æ—¶ä¿ç•™ `src/api/manager/*.js` ç­‰æ—§æ–‡ä»¶ã€‚
3.  **é‡æ„æ—¶**: ä¿®æ”¹æŸä¸ªé¡µé¢ï¼ˆå¦‚ `SysApp` åˆ—è¡¨é¡µï¼‰æ—¶ï¼Œåˆ é™¤æ—§ API å¼•ç”¨ï¼Œæ”¹ç”¨ç”Ÿæˆçš„ APIã€‚
4.  **æœ€ç»ˆæ€**: åˆ é™¤æ‰€æœ‰é `generated` çš„ API æ–‡ä»¶ã€‚

## 4. å®æˆ˜æ¡ˆä¾‹ï¼šSysApp æ”¹é€  (Implemented)

å·²æŒ‰ç…§ä¸Šè¿°æ ‡å‡†å®Œæˆäº† `SysAppController` çš„é‡æ„ã€‚ä»¥ä¸‹æ˜¯æ ¸å¿ƒå˜æ›´ç‚¹ï¼Œå¯ä½œä¸ºåç»­é‡æ„å…¶ä»–æ¨¡å—çš„å‚è€ƒæ¨¡æ¿ã€‚

### 4.1 Controller å˜æ›´å¯¹æ¯”

**æ–‡ä»¶ä½ç½®**: `server/Web/Controllers/System/SysAppController.cs`

1.  **æ˜ç¡®è¿”å›ç±»å‹**:
    *   `Task<IActionResult>` -> `Task<ActionResult<IEnumerable<SysAppDto>>>` (åˆ—è¡¨)
    *   `Task<IActionResult>` -> `Task<ActionResult<SysAppDto>>` (å•é¡¹)
2.  **æ·»åŠ  Swagger å…ƒæ•°æ®**:
    *   `[ProducesResponseType(typeof(SysAppDto), StatusCodes.Status200OK)]`
    *   `[ProducesResponseType(StatusCodes.Status404NotFound)]`
3.  **è§„èŒƒåŒ–çŠ¶æ€ç **:
    *   åˆ›å»ºæˆåŠŸè¿”å› `201 Created` (`CreatedAtAction`)ã€‚
    *   æ›´æ–°/åˆ é™¤/Patch è¿”å› `204 No Content`ã€‚

**ä»£ç ç¤ºä¾‹**:
```csharp
[HttpGet("{id:long}")]
[PermissionAuthorize(Permissions.System.SysApp.View)]
[ProducesResponseType(typeof(SysAppDto), StatusCodes.Status200OK)] // âœ¨ æ˜ç¡®æˆåŠŸå“åº”ç±»å‹
[ProducesResponseType(StatusCodes.Status404NotFound)] // âœ¨ æ˜ç¡®å¤±è´¥å“åº”
public async Task<ActionResult<SysAppDto>> GetById([FromRoute] long id)
{
    var result = await _sysAppService.GetByIdAsync(id);
    return Ok(result);
}
```

### 4.2 é¢„æœŸæ•ˆæœ

ä¸‹æ¬¡è¿è¡Œ `npm run gen:system` æ—¶ï¼š
1.  **SysAppDto æ¨¡å‹ç”Ÿæˆ**: å‰ç«¯å°†è‡ªåŠ¨ç”Ÿæˆ `sys-app-dto.ts` æ¥å£å®šä¹‰ï¼ˆæ­¤å‰å›  Controller è¿”å›ç±»å‹æ¨¡ç³Šè€Œç¼ºå¤±ï¼‰ã€‚
2.  **API æ–¹æ³•ç±»å‹å®‰å…¨**: `apiSystemSysAppsGet` çš„è¿”å›å€¼å°†ä» `AxiosPromise<void>` å˜ä¸º `AxiosPromise<Array<SysAppDto>>`ã€‚
3.  **å¼€å‘ä½“éªŒæå‡**: åœ¨ `admin/src/pages/setting/app/list.vue` ä¸­ä½¿ç”¨ API æ—¶ï¼ŒIDE å°†èƒ½è‡ªåŠ¨æ¨æ–­ `items` çš„ç±»å‹ï¼Œæä¾›å­—æ®µæ™ºèƒ½æç¤ºã€‚

### 4.3 ç›®å½•ç»“æ„ç¡®è®¤

å‰ç«¯å·²é‡‡ç”¨æ¨èçš„ç›®å½•ç»“æ„ï¼š
- ç”Ÿæˆä»£ç : `admin/src/api/generated/system/` (ä¿æŒä¸åŠ¨)
- ä¸šåŠ¡é¡µé¢: `admin/src/pages/setting/app/list.vue` å·²ç›´æ¥å¼•ç”¨ç”Ÿæˆä»£ç ã€‚

æ­¤æ¨¡å¼å·²åœ¨ `SysApp` æ¨¡å—éªŒè¯é€šè¿‡ï¼Œç¬¦åˆä¼ä¸šçº§æ ‡å‡†ã€‚
