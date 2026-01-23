# AlipayNotifyApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**alipayNotifyTransactionsTypePost**](#alipaynotifytransactionstypepost) | **POST** /alipay/notify/transactions/{type} | 支付成功回调  示例：/alipay/notify/transactions/app|
|[**apiSystemAlipayNotifyTransactionsTypePost**](#apisystemalipaynotifytransactionstypepost) | **POST** /api/system/alipay/notify/transactions/{type} | 支付成功回调  示例：/alipay/notify/transactions/app|

# **alipayNotifyTransactionsTypePost**
> alipayNotifyTransactionsTypePost()


### Example

```typescript
import {
    AlipayNotifyApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AlipayNotifyApi(configuration);

let type: string; // (default to undefined)

const { status, data } = await apiInstance.alipayNotifyTransactionsTypePost(
    type
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **type** | [**string**] |  | defaults to undefined|


### Return type

void (empty response body)

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **apiSystemAlipayNotifyTransactionsTypePost**
> apiSystemAlipayNotifyTransactionsTypePost()


### Example

```typescript
import {
    AlipayNotifyApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AlipayNotifyApi(configuration);

let type: string; // (default to undefined)

const { status, data } = await apiInstance.apiSystemAlipayNotifyTransactionsTypePost(
    type
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **type** | [**string**] |  | defaults to undefined|


### Return type

void (empty response body)

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

