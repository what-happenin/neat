# WeChatPayApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiSystemWechatPayOauthPost**](#apisystemwechatpayoauthpost) | **POST** /api/system/wechat-pay/oauth | 返回授权拼接好地址  示例：/wechatpay/oauth|
|[**apiSystemWechatPayPost**](#apisystemwechatpaypost) | **POST** /api/system/wechat-pay | 微信统一下单  示例：/wechatpay|
|[**weChatPayOauthPost**](#wechatpayoauthpost) | **POST** /WeChatPay/oauth | 返回授权拼接好地址  示例：/wechatpay/oauth|
|[**weChatPayPost**](#wechatpaypost) | **POST** /WeChatPay | 微信统一下单  示例：/wechatpay|

# **apiSystemWechatPayOauthPost**
> apiSystemWechatPayOauthPost()


### Example

```typescript
import {
    WeChatPayApi,
    Configuration,
    WeChatPayOAuthDto
} from './api';

const configuration = new Configuration();
const apiInstance = new WeChatPayApi(configuration);

let weChatPayOAuthDto: WeChatPayOAuthDto; // (optional)

const { status, data } = await apiInstance.apiSystemWechatPayOauthPost(
    weChatPayOAuthDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **weChatPayOAuthDto** | **WeChatPayOAuthDto**|  | |


### Return type

void (empty response body)

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: application/json-patch+json, application/json, text/json, application/*+json, application/xml, text/xml, application/*+xml
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **apiSystemWechatPayPost**
> apiSystemWechatPayPost()


### Example

```typescript
import {
    WeChatPayApi,
    Configuration,
    WeChatPayDto
} from './api';

const configuration = new Configuration();
const apiInstance = new WeChatPayApi(configuration);

let weChatPayDto: WeChatPayDto; // (optional)

const { status, data } = await apiInstance.apiSystemWechatPayPost(
    weChatPayDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **weChatPayDto** | **WeChatPayDto**|  | |


### Return type

void (empty response body)

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: application/json-patch+json, application/json, text/json, application/*+json, application/xml, text/xml, application/*+xml
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **weChatPayOauthPost**
> weChatPayOauthPost()


### Example

```typescript
import {
    WeChatPayApi,
    Configuration,
    WeChatPayOAuthDto
} from './api';

const configuration = new Configuration();
const apiInstance = new WeChatPayApi(configuration);

let weChatPayOAuthDto: WeChatPayOAuthDto; // (optional)

const { status, data } = await apiInstance.weChatPayOauthPost(
    weChatPayOAuthDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **weChatPayOAuthDto** | **WeChatPayOAuthDto**|  | |


### Return type

void (empty response body)

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: application/json-patch+json, application/json, text/json, application/*+json, application/xml, text/xml, application/*+xml
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **weChatPayPost**
> weChatPayPost()


### Example

```typescript
import {
    WeChatPayApi,
    Configuration,
    WeChatPayDto
} from './api';

const configuration = new Configuration();
const apiInstance = new WeChatPayApi(configuration);

let weChatPayDto: WeChatPayDto; // (optional)

const { status, data } = await apiInstance.weChatPayPost(
    weChatPayDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **weChatPayDto** | **WeChatPayDto**|  | |


### Return type

void (empty response body)

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: application/json-patch+json, application/json, text/json, application/*+json, application/xml, text/xml, application/*+xml
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

