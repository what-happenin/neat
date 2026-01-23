# WeChatPayNotifyApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiSystemWechatPayNotifyTransactionsPaymentIdPost**](#apisystemwechatpaynotifytransactionspaymentidpost) | **POST** /api/system/wechat-pay/notify/transactions/{paymentId} | 支付成功回调  示例：/wechatpay/notify/transactions/1|
|[**wechatpayNotifyTransactionsPaymentIdPost**](#wechatpaynotifytransactionspaymentidpost) | **POST** /wechatpay/notify/transactions/{paymentId} | 支付成功回调  示例：/wechatpay/notify/transactions/1|

# **apiSystemWechatPayNotifyTransactionsPaymentIdPost**
> apiSystemWechatPayNotifyTransactionsPaymentIdPost()


### Example

```typescript
import {
    WeChatPayNotifyApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new WeChatPayNotifyApi(configuration);

let paymentId: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemWechatPayNotifyTransactionsPaymentIdPost(
    paymentId
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **paymentId** | [**number**] |  | defaults to undefined|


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

# **wechatpayNotifyTransactionsPaymentIdPost**
> wechatpayNotifyTransactionsPaymentIdPost()


### Example

```typescript
import {
    WeChatPayNotifyApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new WeChatPayNotifyApi(configuration);

let paymentId: number; // (default to undefined)

const { status, data } = await apiInstance.wechatpayNotifyTransactionsPaymentIdPost(
    paymentId
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **paymentId** | [**number**] |  | defaults to undefined|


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

