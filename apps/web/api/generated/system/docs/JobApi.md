# JobApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiSystemJobsGet**](#apisystemjobsget) | **GET** /api/system/jobs | 分页查询任务列表（对象化查询参数）|
|[**apiSystemJobsIdGet**](#apisystemjobsidget) | **GET** /api/system/jobs/{id} | 任务详情（不含明细）|
|[**apiSystemJobsIdItemsGet**](#apisystemjobsiditemsget) | **GET** /api/system/jobs/{id}/items | 任务明细分页|
|[**apiSystemJobsItemsItemIdPatch**](#apisystemjobsitemsitemidpatch) | **PATCH** /api/system/jobs/items/{itemId} | 人工修正任务明细（仅修改 ResultJson/IssuesJson）|
|[**systemJobsGet**](#systemjobsget) | **GET** /system/jobs | 分页查询任务列表（对象化查询参数）|
|[**systemJobsIdGet**](#systemjobsidget) | **GET** /system/jobs/{id} | 任务详情（不含明细）|
|[**systemJobsIdItemsGet**](#systemjobsiditemsget) | **GET** /system/jobs/{id}/items | 任务明细分页|
|[**systemJobsItemsItemIdPatch**](#systemjobsitemsitemidpatch) | **PATCH** /system/jobs/items/{itemId} | 人工修正任务明细（仅修改 ResultJson/IssuesJson）|

# **apiSystemJobsGet**
> apiSystemJobsGet()


### Example

```typescript
import {
    JobApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new JobApi(configuration);

let category: string; // (optional) (default to undefined)
let startedAtStart: string; // (optional) (default to undefined)
let startedAtEnd: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemJobsGet(
    category,
    startedAtStart,
    startedAtEnd,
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
| **category** | [**string**] |  | (optional) defaults to undefined|
| **startedAtStart** | [**string**] |  | (optional) defaults to undefined|
| **startedAtEnd** | [**string**] |  | (optional) defaults to undefined|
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

# **apiSystemJobsIdGet**
> Job apiSystemJobsIdGet()


### Example

```typescript
import {
    JobApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new JobApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemJobsIdGet(
    id
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **id** | [**number**] |  | defaults to undefined|


### Return type

**Job**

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

# **apiSystemJobsIdItemsGet**
> apiSystemJobsIdItemsGet()


### Example

```typescript
import {
    JobApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new JobApi(configuration);

let id: number; // (default to undefined)
let finishedTimeStart: string; // (optional) (default to undefined)
let finishedTimeEnd: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemJobsIdItemsGet(
    id,
    finishedTimeStart,
    finishedTimeEnd,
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
| **id** | [**number**] |  | defaults to undefined|
| **finishedTimeStart** | [**string**] |  | (optional) defaults to undefined|
| **finishedTimeEnd** | [**string**] |  | (optional) defaults to undefined|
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

# **apiSystemJobsItemsItemIdPatch**
> apiSystemJobsItemsItemIdPatch()


### Example

```typescript
import {
    JobApi,
    Configuration,
    UpdateJobItemPartialDto
} from './api';

const configuration = new Configuration();
const apiInstance = new JobApi(configuration);

let itemId: number; // (default to undefined)
let updateJobItemPartialDto: UpdateJobItemPartialDto; // (optional)

const { status, data } = await apiInstance.apiSystemJobsItemsItemIdPatch(
    itemId,
    updateJobItemPartialDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **updateJobItemPartialDto** | **UpdateJobItemPartialDto**|  | |
| **itemId** | [**number**] |  | defaults to undefined|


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

# **systemJobsGet**
> systemJobsGet()


### Example

```typescript
import {
    JobApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new JobApi(configuration);

let category: string; // (optional) (default to undefined)
let startedAtStart: string; // (optional) (default to undefined)
let startedAtEnd: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.systemJobsGet(
    category,
    startedAtStart,
    startedAtEnd,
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
| **category** | [**string**] |  | (optional) defaults to undefined|
| **startedAtStart** | [**string**] |  | (optional) defaults to undefined|
| **startedAtEnd** | [**string**] |  | (optional) defaults to undefined|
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

# **systemJobsIdGet**
> Job systemJobsIdGet()


### Example

```typescript
import {
    JobApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new JobApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.systemJobsIdGet(
    id
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **id** | [**number**] |  | defaults to undefined|


### Return type

**Job**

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

# **systemJobsIdItemsGet**
> systemJobsIdItemsGet()


### Example

```typescript
import {
    JobApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new JobApi(configuration);

let id: number; // (default to undefined)
let finishedTimeStart: string; // (optional) (default to undefined)
let finishedTimeEnd: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.systemJobsIdItemsGet(
    id,
    finishedTimeStart,
    finishedTimeEnd,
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
| **id** | [**number**] |  | defaults to undefined|
| **finishedTimeStart** | [**string**] |  | (optional) defaults to undefined|
| **finishedTimeEnd** | [**string**] |  | (optional) defaults to undefined|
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

# **systemJobsItemsItemIdPatch**
> systemJobsItemsItemIdPatch()


### Example

```typescript
import {
    JobApi,
    Configuration,
    UpdateJobItemPartialDto
} from './api';

const configuration = new Configuration();
const apiInstance = new JobApi(configuration);

let itemId: number; // (default to undefined)
let updateJobItemPartialDto: UpdateJobItemPartialDto; // (optional)

const { status, data } = await apiInstance.systemJobsItemsItemIdPatch(
    itemId,
    updateJobItemPartialDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **updateJobItemPartialDto** | **UpdateJobItemPartialDto**|  | |
| **itemId** | [**number**] |  | defaults to undefined|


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

