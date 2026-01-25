# SysOrgApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiSystemSysOrgIdDelete**](#apisystemsysorgiddelete) | **DELETE** /api/system/SysOrg/{id} | 删除组织|
|[**apiSystemSysOrgIdGet**](#apisystemsysorgidget) | **GET** /api/system/SysOrg/{id} | 获取单个组织详情|
|[**apiSystemSysOrgIdPatch**](#apisystemsysorgidpatch) | **PATCH** /api/system/SysOrg/{id} | 局部更新组织 (支持 SortOrder, IsActive 等)|
|[**apiSystemSysOrgIdPut**](#apisystemsysorgidput) | **PUT** /api/system/SysOrg/{id} | 更新组织|
|[**apiSystemSysOrgOptionsGet**](#apisystemsysorgoptionsget) | **GET** /api/system/SysOrg/options | 获取轻量级选项树（用于下拉选择器）|
|[**apiSystemSysOrgPost**](#apisystemsysorgpost) | **POST** /api/system/SysOrg | 创建组织|
|[**apiSystemSysOrgTreeGet**](#apisystemsysorgtreeget) | **GET** /api/system/SysOrg/tree | 获取组织树|

# **apiSystemSysOrgIdDelete**
> apiSystemSysOrgIdDelete()


### Example

```typescript
import {
    SysOrgApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SysOrgApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemSysOrgIdDelete(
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

# **apiSystemSysOrgIdGet**
> apiSystemSysOrgIdGet()


### Example

```typescript
import {
    SysOrgApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SysOrgApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemSysOrgIdGet(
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

# **apiSystemSysOrgIdPatch**
> apiSystemSysOrgIdPatch()


### Example

```typescript
import {
    SysOrgApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SysOrgApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.apiSystemSysOrgIdPatch(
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
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **apiSystemSysOrgIdPut**
> apiSystemSysOrgIdPut()


### Example

```typescript
import {
    SysOrgApi,
    Configuration,
    SysOrgReqDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SysOrgApi(configuration);

let id: number; // (default to undefined)
let sysOrgReqDto: SysOrgReqDto; // (optional)

const { status, data } = await apiInstance.apiSystemSysOrgIdPut(
    id,
    sysOrgReqDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sysOrgReqDto** | **SysOrgReqDto**|  | |
| **id** | [**number**] |  | defaults to undefined|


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

# **apiSystemSysOrgOptionsGet**
> apiSystemSysOrgOptionsGet()


### Example

```typescript
import {
    SysOrgApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SysOrgApi(configuration);

let keyword: string; // (optional) (default to undefined)
let parentId: number; // (optional) (default to undefined)
let isActive: boolean; // (optional) (default to undefined)
let limit: number; // (optional) (default to 500)

const { status, data } = await apiInstance.apiSystemSysOrgOptionsGet(
    keyword,
    parentId,
    isActive,
    limit
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **keyword** | [**string**] |  | (optional) defaults to undefined|
| **parentId** | [**number**] |  | (optional) defaults to undefined|
| **isActive** | [**boolean**] |  | (optional) defaults to undefined|
| **limit** | [**number**] |  | (optional) defaults to 500|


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

# **apiSystemSysOrgPost**
> apiSystemSysOrgPost()


### Example

```typescript
import {
    SysOrgApi,
    Configuration,
    SysOrgReqDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SysOrgApi(configuration);

let sysOrgReqDto: SysOrgReqDto; // (optional)

const { status, data } = await apiInstance.apiSystemSysOrgPost(
    sysOrgReqDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sysOrgReqDto** | **SysOrgReqDto**|  | |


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

# **apiSystemSysOrgTreeGet**
> apiSystemSysOrgTreeGet()


### Example

```typescript
import {
    SysOrgApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SysOrgApi(configuration);

let keyword: string; //关键字查询 (名称/编码) (optional) (default to undefined)
let isActive: boolean; //状态过滤 (optional) (default to undefined)
let parentId: number; //父节点过滤 (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSysOrgTreeGet(
    keyword,
    isActive,
    parentId
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **keyword** | [**string**] | 关键字查询 (名称/编码) | (optional) defaults to undefined|
| **isActive** | [**boolean**] | 状态过滤 | (optional) defaults to undefined|
| **parentId** | [**number**] | 父节点过滤 | (optional) defaults to undefined|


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

