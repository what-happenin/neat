# RealtimeApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiSystemRealtimeNotifyPost**](#apisystemrealtimenotifypost) | **POST** /api/system/realtime/notify | 发送实时通知|
|[**apiSystemRealtimeStatsGet**](#apisystemrealtimestatsget) | **GET** /api/system/realtime/stats | 获取实时服务连接统计信息|
|[**apiSystemRealtimeTestPost**](#apisystemrealtimetestpost) | **POST** /api/system/realtime/test | 发送测试事件（仅开发环境可用）|

# **apiSystemRealtimeNotifyPost**
> apiSystemRealtimeNotifyPost()


### Example

```typescript
import {
    RealtimeApi,
    Configuration,
    RealtimeEventDto
} from './api';

const configuration = new Configuration();
const apiInstance = new RealtimeApi(configuration);

let userId: string; //可选：指定接收用户的ID，不传则广播 (optional) (default to undefined)
let realtimeEventDto: RealtimeEventDto; //消息内容 (optional)

const { status, data } = await apiInstance.apiSystemRealtimeNotifyPost(
    userId,
    realtimeEventDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **realtimeEventDto** | **RealtimeEventDto**| 消息内容 | |
| **userId** | [**string**] | 可选：指定接收用户的ID，不传则广播 | (optional) defaults to undefined|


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

# **apiSystemRealtimeStatsGet**
> RealtimeStatsDto apiSystemRealtimeStatsGet()


### Example

```typescript
import {
    RealtimeApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new RealtimeApi(configuration);

const { status, data } = await apiInstance.apiSystemRealtimeStatsGet();
```

### Parameters
This endpoint does not have any parameters.


### Return type

**RealtimeStatsDto**

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: text/plain, application/json, text/json, application/xml, text/xml


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **apiSystemRealtimeTestPost**
> apiSystemRealtimeTestPost()


### Example

```typescript
import {
    RealtimeApi,
    Configuration,
    RealtimeEventDto
} from './api';

const configuration = new Configuration();
const apiInstance = new RealtimeApi(configuration);

let realtimeEventDto: RealtimeEventDto; //事件数据 (optional)

const { status, data } = await apiInstance.apiSystemRealtimeTestPost(
    realtimeEventDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **realtimeEventDto** | **RealtimeEventDto**| 事件数据 | |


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

