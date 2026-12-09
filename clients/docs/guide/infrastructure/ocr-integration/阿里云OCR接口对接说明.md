---
title: 阿里云 OCR 接口对接说明
order: 1
lastUpdated: true
---

# 阿里云 OCR 接口对接说明

Neat 的图片/PDF 文字识别由底座 `Core/Infrastructure/Parsing/AliyunOcrParser.cs` 承接：它是一个 `IDocumentParser` 实现，基于阿里云 OCR **统一识别接口** `RecognizeAllText`（SDK `AlibabaCloud.SDK.Ocr-api20210707`），在 DI 中经 `AddParsingModule()` 注册，供上层按文件扩展名选用。

> 本文原为一次「旧版 SDK → 统一识别接口」的会话式调整记录，2026-11 按当前代码重写为对接说明；两代接口的差异保留在 §1。

## 1. 接口版本区别

阿里云 OCR 有两代接口体系，容易混淆：

| 维度 | 旧版独立接口 | 新版统一接口（当前采用） |
| :-- | :-- | :-- |
| SDK 包 | `AlibabaCloud.SDK.Ocr20191230` | `AlibabaCloud.SDK.Ocr-api20210707` |
| 接口 | `RecognizeCharacter` / `RecognizeBankCard` 等，一功能一接口 | `RecognizeAllText`，一个接口覆盖多场景 |
| 区分方式 | 调用不同 API | 入参 `Type`：`General` / `IdentityCard` / `BankCard` / `BusinessLicense` / `Invoice` 等 |
| 开通方式 | 需在控制台分别开通「通用文字识别」「身份证识别」等能力 | 开通「OCR统一识别」服务即可 |
| 集成成本 | 新增证件类型要改代码、换 API | 只改 `Type` 参数 |

**为何切换**：旧版 `RecognizeCharacter` 需要账号单独开通对应服务，未开通时返回 `403 Specified api is not purchased`；统一接口只需开通一项服务，后续扩展证件类型也无需改代码。代码现已整体切到新版。

## 2. 实现位置

| 内容 | 路径 |
| :-- | :-- |
| 解析接口 | `server/src/Core/Infrastructure/Parsing/IDocumentParser.cs` |
| OCR 实现 | `server/src/Core/Infrastructure/Parsing/AliyunOcrParser.cs` |
| DI 注册 | `server/src/Web/Hosting/Composition/Infrastructure/ParsingExtensions.cs`（`AddParsingModule()`） |
| 调用点 | `server/src/Web/Hosting/WebModule.cs`（`services.AddParsingModule();`） |

`IDocumentParser` 是策略模式统一抽象，`AddParsingModule()` 一并注册了 `WordParser` / `ExcelParser` / `PdfParser` / `AliyunOcrParser`；上层解析文件时按 `CanHandle(ext)` 选择具体实现。

## 3. 配置

OCR 复用阿里云账号的全局密钥，并支持独立 Endpoint：

| 配置键 | 说明 | 默认值 |
| :-- | :-- | :-- |
| `Aliyun:AccessKeyId` | 阿里云 AccessKey，空则 OCR 不可用（启动打警告） | 空（环境变量 `Aliyun__AccessKeyId` 注入） |
| `Aliyun:AccessKeySecret` | 阿里云 AccessKeySecret | 空（环境变量 `Aliyun__AccessKeySecret` 注入） |
| `Aliyun:Ocr:Endpoint` | OCR 服务接入点 | 代码兜底 `ocr.cn-shanghai.aliyuncs.com`；`appsettings.json` 默认 `ocr-api.cn-hangzhou.aliyuncs.com` |

> 提示：`AccessKeyId` / `AccessKeySecret` 未配置时，`AliyunOcrParser` 内部 `_isEnabled = false`，`CanHandle` 一律返回 `false`（OCR 静默不启用），并输出一条 `Aliyun OCR 未配置 ...` 警告。密钥禁止入库，走环境变量或 `appsettings.Local.json`。

## 4. 使用方式

- **支持格式**：`.jpg`、`.jpeg`、`.png`、`.bmp`、`.pdf`（见 `CanHandle`；其余扩展名返回 `false`）。
- **必须传公网 URL**：`ParseAsync(stream, context)` 的 `context` 需传入可从公网访问的文件 URL（字符串）。阿里云 OCR 由服务端拉取文件，本地流不可用；缺 URL 时返回 `[Error] OCR 解析失败: 缺少有效的公网 URL...`。
- **请求参数**：固定 `Type = "General"`（通用文字识别）、`OutputCoordinate = "points"`，文件地址走 `Url` 字段。
- **返回处理**：读取 `response.Body.Data.Content`；若内容为 JSON 数组字符串（`[...]`）会尝试拆成多条，否则整体作为一条返回。

```csharp
// 调用形态（示意）
string publicUrl = /* 文件已落地并取得公网 URL */;
var segments = await parser.ParseAsync(stream, publicUrl);
```

## 5. 验证

配置好密钥与 Endpoint 后，用一张含文字的图片走 OCR 解析，能拿到识别文本即为连通；若日志出现 `Aliyun OCR 未配置`，说明密钥未注入。

## 6. 故障排查

### 403 Specified api is not purchased

**症状**：调用返回 403，提示指定 API 未购买。

**原因**：账号未开通对应 OCR 服务。旧版独立接口需逐个开通；统一接口需开通「OCR统一识别」。

**解决**：在阿里云控制台开通「OCR统一识别」，或为该账号激活对应资源包 / 按量付费。

### OCR 一直不生效

**症状**：图片/PDF 解析结果为空，或直接跳过 OCR。

**排查**：① 确认 `Aliyun:AccessKeyId` / `Aliyun:AccessKeySecret` 已注入（看启动日志有无 `Aliyun OCR 未配置` 警告）；② 确认 `context` 传了公网 `http(s)` URL；③ 确认扩展名在支持列表内。

## 参考资料

- [阿里云 OCR 统一识别接口（RecognizeAllText）](https://help.aliyun.com/zh/ocr/developer-reference/api-ocr-api-2021-07-07-recognizealltext)
- [阿里云 OCR 产品文档](https://help.aliyun.com/zh/ocr/)
