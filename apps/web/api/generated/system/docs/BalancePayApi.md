# BalancePayApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiSystemBalancePayPost**](#apisystembalancepaypost) | **POST** /api/system/balance-pay | 余额支付统一下单  示例：/balancepay|
|[**balancePayPost**](#balancepaypost) | **POST** /BalancePay | 余额支付统一下单  示例：/balancepay|

# **apiSystemBalancePayPost**
> apiSystemBalancePayPost()


### Example

```typescript
import {
    BalancePayApi,
    Configuration,
    BalancePayDto
} from './api';

const configuration = new Configuration();
const apiInstance = new BalancePayApi(configuration);

let balancePayDto: BalancePayDto; // (optional)

const { status, data } = await apiInstance.apiSystemBalancePayPost(
    balancePayDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **balancePayDto** | **BalancePayDto**|  | |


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

# **balancePayPost**
> balancePayPost()


### Example

```typescript
import {
    BalancePayApi,
    Configuration,
    BalancePayDto
} from './api';

const configuration = new Configuration();
const apiInstance = new BalancePayApi(configuration);

let balancePayDto: BalancePayDto; // (optional)

const { status, data } = await apiInstance.balancePayPost(
    balancePayDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **balancePayDto** | **BalancePayDto**|  | |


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

