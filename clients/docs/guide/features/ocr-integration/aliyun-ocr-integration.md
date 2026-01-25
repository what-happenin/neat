---
title: 阿里云 OCR 接口对接说明
order: 999
lastUpdated: true
---

# 阿里云 OCR 接口对接说明

## 1. 接口版本区别

目前阿里云 OCR 服务主要分为两个版本的接口体系，容易混淆：

### A. 旧版/独立接口体系 (SDK: `AlibabaCloud.SDK.Ocr20191230`)
- **接口名称**：`RecognizeCharacter` (通用文字识别)、`RecognizeBankCard` (银行卡识别) 等。
- **特点**：每个功能对应一个独立的 API 接口。
- **开通方式**：需要在阿里云控制台分别开通“通用文字识别”、“身份证识别”等具体的服务能力。
- **现状**：代码中原本使用的是这个版本 (`Ocr20191230`)。
- **报错原因**：您收到的 `403 Specified api is not purchased` errors，表明您当前账号**未单独开通**“通用文字识别 (RecognizeCharacter)”这一特定服务，或者该服务的资源包/按量付费未激活。

### B. 新版/统一识别接口体系 (SDK: `AlibabaCloud.SDK.Ocr20210707`)
- **接口名称**：`RecognizeAllText` (OCR统一识别)。
- **特点**：一个接口 (`RecognizeAllText`) 支持多种业务场景，通过入参 `Type` (如 `General`, `IdentityCard`) 来指定识别类型。
- **开通方式**：通常对应“OCR统一识别”服务。
- **优势**：集成更简单，无需为每个新证件类型修改代码调用不同的 API，只需改参数。
- **您的requirements**：您提供的链接 (`api-ocr-api-2021-07-07-recognizealltext`) 对应的是这个新版接口。

## 2. 调整方案

鉴于您希望使用 `RecognizeAllText` (OCR统一识别) 且可能已经开通了该服务，我们将对代码进行以下调整：

1.  **更换 SDK**：将 `AlibabaCloud.SDK.Ocr20191230` 替换为 `AlibabaCloud.SDK.Ocr20210707`。
2.  **更新调用逻辑**：
    -   废弃 `RecognizeCharacterRequest`。
    -   启用 `RecognizeAllTextRequest`。
    -   设置 `Type = "General"` 以实现原来的通用文字识别功能。

## 3. 参数说明 (RecognizeAllText)

调用 `RecognizeAllText` 时，`Type` 参数必填，常用值如下：
- `General`: 通用文字识别 (对应原 RecognizeCharacter)
- `IdentityCard`: 身份证
- `BankCard`: 银行卡
- `BusinessLicense`: 营业执照
- `Invoice`: 发票

我们将默认使用 `General` 模式来保持原有功能。
