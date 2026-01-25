# AreaApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**adminAreaAreaIdDelete**](#adminareaareaiddelete) | **DELETE** /admin/area/{areaId} | 删除一条记录  示例：/admin/area/1|
|[**adminAreaAreaIdGet**](#adminareaareaidget) | **GET** /admin/area/{areaId} | 根据ID获取地区  示例：/admin/area/1|
|[**adminAreaAreaIdPatch**](#adminareaareaidpatch) | **PATCH** /admin/area/{areaId} | 局部更新一条记录  示例：/admin/area/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**adminAreaAreaIdPut**](#adminareaareaidput) | **PUT** /admin/area/{areaId} | 修改一条记录  示例：/admin/area/1|
|[**adminAreaDelete**](#adminareadelete) | **DELETE** /admin/area | 批量删除记录(级联数据)  示例：/admin/area?ids&#x3D;1,2,3|
|[**adminAreaGet**](#adminareaget) | **GET** /admin/area | 获取地区树目录列表  示例：/admin/area/|
|[**adminAreaImportPost**](#adminareaimportpost) | **POST** /admin/area/import | 批量导入数据  示例：/admin/area/import|
|[**adminAreaPost**](#adminareapost) | **POST** /admin/area | 添加一条记录  示例：/admin/area/|
|[**adminAreaViewTopGet**](#adminareaviewtopget) | **GET** /admin/area/view/{top} | 根据父节点获取一级列表  示例：/admin/area/view/0|
|[**apiSystemAreasAreaIdDelete**](#apisystemareasareaiddelete) | **DELETE** /api/system/areas/{areaId} | 删除一条记录  示例：/admin/area/1|
|[**apiSystemAreasAreaIdGet**](#apisystemareasareaidget) | **GET** /api/system/areas/{areaId} | 根据ID获取地区  示例：/admin/area/1|
|[**apiSystemAreasAreaIdPatch**](#apisystemareasareaidpatch) | **PATCH** /api/system/areas/{areaId} | 局部更新一条记录  示例：/admin/area/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**apiSystemAreasAreaIdPut**](#apisystemareasareaidput) | **PUT** /api/system/areas/{areaId} | 修改一条记录  示例：/admin/area/1|
|[**apiSystemAreasDelete**](#apisystemareasdelete) | **DELETE** /api/system/areas | 批量删除记录(级联数据)  示例：/admin/area?ids&#x3D;1,2,3|
|[**apiSystemAreasGet**](#apisystemareasget) | **GET** /api/system/areas | 获取地区树目录列表  示例：/admin/area/|
|[**apiSystemAreasImportPost**](#apisystemareasimportpost) | **POST** /api/system/areas/import | 批量导入数据  示例：/admin/area/import|
|[**apiSystemAreasPost**](#apisystemareaspost) | **POST** /api/system/areas | 添加一条记录  示例：/admin/area/|
|[**apiSystemAreasViewTopGet**](#apisystemareasviewtopget) | **GET** /api/system/areas/view/{top} | 根据父节点获取一级列表  示例：/admin/area/view/0|
|[**clientAreaGet**](#clientareaget) | **GET** /client/area | 获取地区树目录列表(缓存)  示例：/client/area|
|[**clientAreaViewTopGet**](#clientareaviewtopget) | **GET** /client/area/view/{top} | 根据父节点获取一级列表(缓存)  示例：/client/area/view/0|

# **adminAreaAreaIdDelete**
> adminAreaAreaIdDelete()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let areaId: number; // (default to undefined)

const { status, data } = await apiInstance.adminAreaAreaIdDelete(
    areaId
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **areaId** | [**number**] |  | defaults to undefined|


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

# **adminAreaAreaIdGet**
> adminAreaAreaIdGet()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let areaId: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminAreaAreaIdGet(
    areaId,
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
| **areaId** | [**number**] |  | defaults to undefined|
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

# **adminAreaAreaIdPatch**
> adminAreaAreaIdPatch()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let areaId: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.adminAreaAreaIdPatch(
    areaId,
    operation
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **operation** | **Array<Operation>**|  | |
| **areaId** | [**number**] |  | defaults to undefined|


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

# **adminAreaAreaIdPut**
> adminAreaAreaIdPut()


### Example

```typescript
import {
    AreaApi,
    Configuration,
    AreasEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let areaId: number; // (default to undefined)
let areasEditDto: AreasEditDto; // (optional)

const { status, data } = await apiInstance.adminAreaAreaIdPut(
    areaId,
    areasEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **areasEditDto** | **AreasEditDto**|  | |
| **areaId** | [**number**] |  | defaults to undefined|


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

# **adminAreaDelete**
> adminAreaDelete()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminAreaDelete(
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
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **adminAreaGet**
> adminAreaGet()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminAreaGet(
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

# **adminAreaImportPost**
> adminAreaImportPost()


### Example

```typescript
import {
    AreaApi,
    Configuration,
    AreasImportEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let areasImportEditDto: AreasImportEditDto; // (optional)

const { status, data } = await apiInstance.adminAreaImportPost(
    areasImportEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **areasImportEditDto** | **AreasImportEditDto**|  | |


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

# **adminAreaPost**
> adminAreaPost()


### Example

```typescript
import {
    AreaApi,
    Configuration,
    AreasEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let areasEditDto: AreasEditDto; // (optional)

const { status, data } = await apiInstance.adminAreaPost(
    areasEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **areasEditDto** | **AreasEditDto**|  | |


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

# **adminAreaViewTopGet**
> adminAreaViewTopGet()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let top: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminAreaViewTopGet(
    top,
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
| **top** | [**number**] |  | defaults to undefined|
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

# **apiSystemAreasAreaIdDelete**
> apiSystemAreasAreaIdDelete()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let areaId: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemAreasAreaIdDelete(
    areaId
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **areaId** | [**number**] |  | defaults to undefined|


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

# **apiSystemAreasAreaIdGet**
> apiSystemAreasAreaIdGet()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let areaId: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemAreasAreaIdGet(
    areaId,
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
| **areaId** | [**number**] |  | defaults to undefined|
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

# **apiSystemAreasAreaIdPatch**
> apiSystemAreasAreaIdPatch()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let areaId: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.apiSystemAreasAreaIdPatch(
    areaId,
    operation
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **operation** | **Array<Operation>**|  | |
| **areaId** | [**number**] |  | defaults to undefined|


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

# **apiSystemAreasAreaIdPut**
> apiSystemAreasAreaIdPut()


### Example

```typescript
import {
    AreaApi,
    Configuration,
    AreasEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let areaId: number; // (default to undefined)
let areasEditDto: AreasEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemAreasAreaIdPut(
    areaId,
    areasEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **areasEditDto** | **AreasEditDto**|  | |
| **areaId** | [**number**] |  | defaults to undefined|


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

# **apiSystemAreasDelete**
> apiSystemAreasDelete()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemAreasDelete(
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
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **apiSystemAreasGet**
> apiSystemAreasGet()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemAreasGet(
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

# **apiSystemAreasImportPost**
> apiSystemAreasImportPost()


### Example

```typescript
import {
    AreaApi,
    Configuration,
    AreasImportEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let areasImportEditDto: AreasImportEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemAreasImportPost(
    areasImportEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **areasImportEditDto** | **AreasImportEditDto**|  | |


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

# **apiSystemAreasPost**
> apiSystemAreasPost()


### Example

```typescript
import {
    AreaApi,
    Configuration,
    AreasEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let areasEditDto: AreasEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemAreasPost(
    areasEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **areasEditDto** | **AreasEditDto**|  | |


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

# **apiSystemAreasViewTopGet**
> apiSystemAreasViewTopGet()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let top: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemAreasViewTopGet(
    top,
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
| **top** | [**number**] |  | defaults to undefined|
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

# **clientAreaGet**
> clientAreaGet()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.clientAreaGet(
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

# **clientAreaViewTopGet**
> clientAreaViewTopGet()


### Example

```typescript
import {
    AreaApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AreaApi(configuration);

let top: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.clientAreaViewTopGet(
    top,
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
| **top** | [**number**] |  | defaults to undefined|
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

