# AlipayApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**alipayPost**](#alipaypost) | **POST** /Alipay | 支付宝统一下单  示例：/alipay|
|[**apiSystemAlipayPost**](#apisystemalipaypost) | **POST** /api/system/alipay | 支付宝统一下单  示例：/alipay|

# **alipayPost**
> alipayPost()


### Example

```typescript
import {
    AlipayApi,
    Configuration,
    AlipayTradeDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AlipayApi(configuration);

let alipayTradeDto: AlipayTradeDto; // (optional)

const { status, data } = await apiInstance.alipayPost(
    alipayTradeDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **alipayTradeDto** | **AlipayTradeDto**|  | |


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

# **apiSystemAlipayPost**
> apiSystemAlipayPost()


### Example

```typescript
import {
    AlipayApi,
    Configuration,
    AlipayTradeDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AlipayApi(configuration);

let alipayTradeDto: AlipayTradeDto; // (optional)

const { status, data } = await apiInstance.apiSystemAlipayPost(
    alipayTradeDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **alipayTradeDto** | **AlipayTradeDto**|  | |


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

