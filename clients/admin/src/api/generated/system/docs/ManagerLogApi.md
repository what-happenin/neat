# ManagerLogApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**adminManagerLogDelete**](#adminmanagerlogdelete) | **DELETE** /admin/manager/log | 批量删除记录  示例：/admin/manager/log|
|[**adminManagerLogGet**](#adminmanagerlogget) | **GET** /admin/manager/log | 获取分页列表  示例：/admin/manager/log?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**adminManagerLogIdGet**](#adminmanagerlogidget) | **GET** /admin/manager/log/{id} | 获取日志详情|
|[**apiSystemManagerLogsDelete**](#apisystemmanagerlogsdelete) | **DELETE** /api/system/manager-logs | 批量删除记录  示例：/admin/manager/log|
|[**apiSystemManagerLogsGet**](#apisystemmanagerlogsget) | **GET** /api/system/manager-logs | 获取分页列表  示例：/admin/manager/log?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**apiSystemManagerLogsIdGet**](#apisystemmanagerlogsidget) | **GET** /api/system/manager-logs/{id} | 获取日志详情|

# **adminManagerLogDelete**
> adminManagerLogDelete()


### Example

```typescript
import {
    ManagerLogApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerLogApi(configuration);

const { status, data } = await apiInstance.adminManagerLogDelete();
```

### Parameters
This endpoint does not have any parameters.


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

# **adminManagerLogGet**
> adminManagerLogGet()


### Example

```typescript
import {
    ManagerLogApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerLogApi(configuration);

let startTime: string; // (optional) (default to undefined)
let endTime: string; // (optional) (default to undefined)
let logStatus: string; // (optional) (default to undefined)
let statusCode: string; // (optional) (default to undefined)
let controllerName: string; // (optional) (default to undefined)
let iP: string; // (optional) (default to undefined)
let method: string; // (optional) (default to undefined)
let browserInfo: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminManagerLogGet(
    startTime,
    endTime,
    logStatus,
    statusCode,
    controllerName,
    iP,
    method,
    browserInfo,
    siteId,
    keyword,
    status,
    orderBy,
    fields,
    format,
    pageIndex,
    pageSize
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **startTime** | [**string**] |  | (optional) defaults to undefined|
| **endTime** | [**string**] |  | (optional) defaults to undefined|
| **logStatus** | [**string**] |  | (optional) defaults to undefined|
| **statusCode** | [**string**] |  | (optional) defaults to undefined|
| **controllerName** | [**string**] |  | (optional) defaults to undefined|
| **iP** | [**string**] |  | (optional) defaults to undefined|
| **method** | [**string**] |  | (optional) defaults to undefined|
| **browserInfo** | [**string**] |  | (optional) defaults to undefined|
| **siteId** | [**number**] |  | (optional) defaults to undefined|
| **keyword** | [**string**] |  | (optional) defaults to undefined|
| **status** | [**number**] |  | (optional) defaults to undefined|
| **orderBy** | [**string**] |  | (optional) defaults to undefined|
| **fields** | [**string**] |  | (optional) defaults to undefined|
| **format** | [**string**] |  | (optional) defaults to undefined|
| **pageIndex** | [**number**] |  | (optional) defaults to undefined|
| **pageSize** | [**number**] |  | (optional) defaults to undefined|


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

# **adminManagerLogIdGet**
> adminManagerLogIdGet()


### Example

```typescript
import {
    ManagerLogApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerLogApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.adminManagerLogIdGet(
    id
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **id** | [**number**] |  | defaults to undefined|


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

# **apiSystemManagerLogsDelete**
> apiSystemManagerLogsDelete()


### Example

```typescript
import {
    ManagerLogApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerLogApi(configuration);

const { status, data } = await apiInstance.apiSystemManagerLogsDelete();
```

### Parameters
This endpoint does not have any parameters.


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

# **apiSystemManagerLogsGet**
> apiSystemManagerLogsGet()


### Example

```typescript
import {
    ManagerLogApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerLogApi(configuration);

let startTime: string; // (optional) (default to undefined)
let endTime: string; // (optional) (default to undefined)
let logStatus: string; // (optional) (default to undefined)
let statusCode: string; // (optional) (default to undefined)
let controllerName: string; // (optional) (default to undefined)
let iP: string; // (optional) (default to undefined)
let method: string; // (optional) (default to undefined)
let browserInfo: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemManagerLogsGet(
    startTime,
    endTime,
    logStatus,
    statusCode,
    controllerName,
    iP,
    method,
    browserInfo,
    siteId,
    keyword,
    status,
    orderBy,
    fields,
    format,
    pageIndex,
    pageSize
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **startTime** | [**string**] |  | (optional) defaults to undefined|
| **endTime** | [**string**] |  | (optional) defaults to undefined|
| **logStatus** | [**string**] |  | (optional) defaults to undefined|
| **statusCode** | [**string**] |  | (optional) defaults to undefined|
| **controllerName** | [**string**] |  | (optional) defaults to undefined|
| **iP** | [**string**] |  | (optional) defaults to undefined|
| **method** | [**string**] |  | (optional) defaults to undefined|
| **browserInfo** | [**string**] |  | (optional) defaults to undefined|
| **siteId** | [**number**] |  | (optional) defaults to undefined|
| **keyword** | [**string**] |  | (optional) defaults to undefined|
| **status** | [**number**] |  | (optional) defaults to undefined|
| **orderBy** | [**string**] |  | (optional) defaults to undefined|
| **fields** | [**string**] |  | (optional) defaults to undefined|
| **format** | [**string**] |  | (optional) defaults to undefined|
| **pageIndex** | [**number**] |  | (optional) defaults to undefined|
| **pageSize** | [**number**] |  | (optional) defaults to undefined|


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

# **apiSystemManagerLogsIdGet**
> apiSystemManagerLogsIdGet()


### Example

```typescript
import {
    ManagerLogApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerLogApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemManagerLogsIdGet(
    id
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **id** | [**number**] |  | defaults to undefined|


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

