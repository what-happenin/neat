# SysAppApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiSystemSysAppsDelete**](#apisystemsysappsdelete) | **DELETE** /api/system/sys-apps | 批量删除应用  说明：物理删除（硬删）|
|[**apiSystemSysAppsGet**](#apisystemsysappsget) | **GET** /api/system/sys-apps | 获取应用列表（分页 + 对象化查询参数）  支持启用状态（IsActive）、拥有者（OwnerUserId）、关键字（Keyword）；可自定义排序（OrderBy 如：\&quot;SortOrder,-Id\&quot;）|
|[**apiSystemSysAppsIdDelete**](#apisystemsysappsiddelete) | **DELETE** /api/system/sys-apps/{id} | 删除应用（支持单个）  说明：物理删除（硬删），直接从数据库移除记录|
|[**apiSystemSysAppsIdGet**](#apisystemsysappsidget) | **GET** /api/system/sys-apps/{id} | 根据ID获取单个应用|
|[**apiSystemSysAppsIdPatch**](#apisystemsysappsidpatch) | **PATCH** /api/system/sys-apps/{id} | 局部更新字段（JSON Patch）|
|[**apiSystemSysAppsIdPut**](#apisystemsysappsidput) | **PUT** /api/system/sys-apps/{id} | 修改应用|
|[**apiSystemSysAppsOptionsGet**](#apisystemsysappsoptionsget) | **GET** /api/system/sys-apps/options | 应用下拉/选择（轻量，不分页，受 limit 约束）|
|[**apiSystemSysAppsPost**](#apisystemsysappspost) | **POST** /api/system/sys-apps | 新增应用|

# **apiSystemSysAppsDelete**
> apiSystemSysAppsDelete()


### Example

```typescript
import {
    SysAppApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SysAppApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSysAppsDelete(
    ids
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **ids** | [**string**] |  | (optional) defaults to undefined|


### Return type

void (empty response body)

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**204** | No Content |  -  |
|**400** | Bad Request |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **apiSystemSysAppsGet**
> Array<SysAppDto> apiSystemSysAppsGet()


### Example

```typescript
import {
    SysAppApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SysAppApi(configuration);

let isActive: boolean; // (optional) (default to undefined)
let ownerUserId: number; // (optional) (default to undefined)
let limit: number; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSysAppsGet(
    isActive,
    ownerUserId,
    limit,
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
| **isActive** | [**boolean**] |  | (optional) defaults to undefined|
| **ownerUserId** | [**number**] |  | (optional) defaults to undefined|
| **limit** | [**number**] |  | (optional) defaults to undefined|
| **siteId** | [**number**] |  | (optional) defaults to undefined|
| **keyword** | [**string**] |  | (optional) defaults to undefined|
| **status** | [**number**] |  | (optional) defaults to undefined|
| **orderBy** | [**string**] |  | (optional) defaults to undefined|
| **fields** | [**string**] |  | (optional) defaults to undefined|
| **format** | [**string**] |  | (optional) defaults to undefined|
| **pageIndex** | [**number**] |  | (optional) defaults to undefined|
| **pageSize** | [**number**] |  | (optional) defaults to undefined|


### Return type

**Array<SysAppDto>**

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **apiSystemSysAppsIdDelete**
> apiSystemSysAppsIdDelete()


### Example

```typescript
import {
    SysAppApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SysAppApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemSysAppsIdDelete(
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
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**204** | No Content |  -  |
|**404** | Not Found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **apiSystemSysAppsIdGet**
> SysAppDto apiSystemSysAppsIdGet()


### Example

```typescript
import {
    SysAppApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SysAppApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemSysAppsIdGet(
    id
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **id** | [**number**] |  | defaults to undefined|


### Return type

**SysAppDto**

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |
|**404** | Not Found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **apiSystemSysAppsIdPatch**
> apiSystemSysAppsIdPatch()


### Example

```typescript
import {
    SysAppApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SysAppApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.apiSystemSysAppsIdPatch(
    id,
    operation
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **operation** | **Array<Operation>**|  | |
| **id** | [**number**] |  | defaults to undefined|


### Return type

void (empty response body)

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: application/json-patch+json, application/json, text/json, application/*+json, application/xml, text/xml, application/*+xml
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**204** | No Content |  -  |
|**400** | Bad Request |  -  |
|**404** | Not Found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **apiSystemSysAppsIdPut**
> apiSystemSysAppsIdPut()


### Example

```typescript
import {
    SysAppApi,
    Configuration,
    SysAppReqDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SysAppApi(configuration);

let id: number; // (default to undefined)
let sysAppReqDto: SysAppReqDto; // (optional)

const { status, data } = await apiInstance.apiSystemSysAppsIdPut(
    id,
    sysAppReqDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sysAppReqDto** | **SysAppReqDto**|  | |
| **id** | [**number**] |  | defaults to undefined|


### Return type

void (empty response body)

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: application/json-patch+json, application/json, text/json, application/*+json, application/xml, text/xml, application/*+xml
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**204** | No Content |  -  |
|**400** | Bad Request |  -  |
|**404** | Not Found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **apiSystemSysAppsOptionsGet**
> apiSystemSysAppsOptionsGet()


### Example

```typescript
import {
    SysAppApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SysAppApi(configuration);

let isActive: boolean; // (optional) (default to undefined)
let ownerUserId: number; // (optional) (default to undefined)
let limit: number; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSysAppsOptionsGet(
    isActive,
    ownerUserId,
    limit,
    siteId,
    keyword,
    status,
    orderBy,
    fields,
    format
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **isActive** | [**boolean**] |  | (optional) defaults to undefined|
| **ownerUserId** | [**number**] |  | (optional) defaults to undefined|
| **limit** | [**number**] |  | (optional) defaults to undefined|
| **siteId** | [**number**] |  | (optional) defaults to undefined|
| **keyword** | [**string**] |  | (optional) defaults to undefined|
| **status** | [**number**] |  | (optional) defaults to undefined|
| **orderBy** | [**string**] |  | (optional) defaults to undefined|
| **fields** | [**string**] |  | (optional) defaults to undefined|
| **format** | [**string**] |  | (optional) defaults to undefined|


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

# **apiSystemSysAppsPost**
> SysAppDto apiSystemSysAppsPost()


### Example

```typescript
import {
    SysAppApi,
    Configuration,
    SysAppReqDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SysAppApi(configuration);

let sysAppReqDto: SysAppReqDto; // (optional)

const { status, data } = await apiInstance.apiSystemSysAppsPost(
    sysAppReqDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sysAppReqDto** | **SysAppReqDto**|  | |


### Return type

**SysAppDto**

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: application/json-patch+json, application/json, text/json, application/*+json, application/xml, text/xml, application/*+xml
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**201** | Created |  -  |
|**400** | Bad Request |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

