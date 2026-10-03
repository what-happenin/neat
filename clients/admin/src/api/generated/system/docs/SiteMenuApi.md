# SiteMenuApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**adminSiteMenuDelete**](#adminsitemenudelete) | **DELETE** /admin/site/menu | 批量删除记录(级联数据)  示例：/admin/site/menu?ids&#x3D;1,2,3|
|[**adminSiteMenuIdDelete**](#adminsitemenuiddelete) | **DELETE** /admin/site/menu/{id} | 删除一条记录  示例：/admin/site/menu/1|
|[**adminSiteMenuIdGet**](#adminsitemenuidget) | **GET** /admin/site/menu/{id} | 根据ID获取数据  示例：/admin/site/menu/1|
|[**adminSiteMenuIdPatch**](#adminsitemenuidpatch) | **PATCH** /admin/site/menu/{id} | 局部更新一条记录  示例：/admin/site/menu/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**adminSiteMenuIdPut**](#adminsitemenuidput) | **PUT** /admin/site/menu/{id} | 修改一条记录  示例：/admin/site/menu/1|
|[**adminSiteMenuOptionsGet**](#adminsitemenuoptionsget) | **GET** /admin/site/menu/options | 获取轻量级选项树（用于下拉选择器）|
|[**adminSiteMenuPost**](#adminsitemenupost) | **POST** /admin/site/menu | 添加一条记录  示例：/admin/site/menu|
|[**adminSiteMenuTreeGet**](#adminsitemenutreeget) | **GET** /admin/site/menu/tree | 获取树目录列表  示例：/admin/site/menu/tree|
|[**apiSystemSiteMenusDelete**](#apisystemsitemenusdelete) | **DELETE** /api/system/site-menus | 批量删除记录(级联数据)  示例：/admin/site/menu?ids&#x3D;1,2,3|
|[**apiSystemSiteMenusIdDelete**](#apisystemsitemenusiddelete) | **DELETE** /api/system/site-menus/{id} | 删除一条记录  示例：/admin/site/menu/1|
|[**apiSystemSiteMenusIdGet**](#apisystemsitemenusidget) | **GET** /api/system/site-menus/{id} | 根据ID获取数据  示例：/admin/site/menu/1|
|[**apiSystemSiteMenusIdPatch**](#apisystemsitemenusidpatch) | **PATCH** /api/system/site-menus/{id} | 局部更新一条记录  示例：/admin/site/menu/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**apiSystemSiteMenusIdPut**](#apisystemsitemenusidput) | **PUT** /api/system/site-menus/{id} | 修改一条记录  示例：/admin/site/menu/1|
|[**apiSystemSiteMenusOptionsGet**](#apisystemsitemenusoptionsget) | **GET** /api/system/site-menus/options | 获取轻量级选项树（用于下拉选择器）|
|[**apiSystemSiteMenusPost**](#apisystemsitemenuspost) | **POST** /api/system/site-menus | 添加一条记录  示例：/admin/site/menu|
|[**apiSystemSiteMenusTreeGet**](#apisystemsitemenustreeget) | **GET** /api/system/site-menus/tree | 获取树目录列表  示例：/admin/site/menu/tree|
|[**clientSiteMenuParentIdGet**](#clientsitemenuparentidget) | **GET** /client/site/menu/{parentId} | 获取树目录列表  示例：/client/site/menu/1|

# **adminSiteMenuDelete**
> adminSiteMenuDelete()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteMenuDelete(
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

# **adminSiteMenuIdDelete**
> adminSiteMenuIdDelete()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.adminSiteMenuIdDelete(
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

# **adminSiteMenuIdGet**
> adminSiteMenuIdGet()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let id: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteMenuIdGet(
    id,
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
| **id** | [**number**] |  | defaults to undefined|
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

# **adminSiteMenuIdPatch**
> adminSiteMenuIdPatch()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.adminSiteMenuIdPatch(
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

# **adminSiteMenuIdPut**
> adminSiteMenuIdPut()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration,
    SiteMenusEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let id: number; // (default to undefined)
let siteMenusEditDto: SiteMenusEditDto; // (optional)

const { status, data } = await apiInstance.adminSiteMenuIdPut(
    id,
    siteMenusEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **siteMenusEditDto** | **SiteMenusEditDto**|  | |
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

# **adminSiteMenuOptionsGet**
> adminSiteMenuOptionsGet()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let keyword: string; // (optional) (default to undefined)
let parentId: number; // (optional) (default to undefined)
let isActive: boolean; // (optional) (default to undefined)
let limit: number; // (optional) (default to 500)

const { status, data } = await apiInstance.adminSiteMenuOptionsGet(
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

# **adminSiteMenuPost**
> adminSiteMenuPost()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration,
    SiteMenusEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let siteMenusEditDto: SiteMenusEditDto; // (optional)

const { status, data } = await apiInstance.adminSiteMenuPost(
    siteMenusEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **siteMenusEditDto** | **SiteMenusEditDto**|  | |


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

# **adminSiteMenuTreeGet**
> adminSiteMenuTreeGet()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let keyword: string; // (optional) (default to undefined)
let isActive: boolean; // (optional) (default to undefined)
let parentId: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteMenuTreeGet(
    keyword,
    isActive,
    parentId
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **keyword** | [**string**] |  | (optional) defaults to undefined|
| **isActive** | [**boolean**] |  | (optional) defaults to undefined|
| **parentId** | [**number**] |  | (optional) defaults to undefined|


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

# **apiSystemSiteMenusDelete**
> apiSystemSiteMenusDelete()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSiteMenusDelete(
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

# **apiSystemSiteMenusIdDelete**
> apiSystemSiteMenusIdDelete()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemSiteMenusIdDelete(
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

# **apiSystemSiteMenusIdGet**
> apiSystemSiteMenusIdGet()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let id: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSiteMenusIdGet(
    id,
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
| **id** | [**number**] |  | defaults to undefined|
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

# **apiSystemSiteMenusIdPatch**
> apiSystemSiteMenusIdPatch()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.apiSystemSiteMenusIdPatch(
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

# **apiSystemSiteMenusIdPut**
> apiSystemSiteMenusIdPut()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration,
    SiteMenusEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let id: number; // (default to undefined)
let siteMenusEditDto: SiteMenusEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemSiteMenusIdPut(
    id,
    siteMenusEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **siteMenusEditDto** | **SiteMenusEditDto**|  | |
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

# **apiSystemSiteMenusOptionsGet**
> apiSystemSiteMenusOptionsGet()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let keyword: string; // (optional) (default to undefined)
let parentId: number; // (optional) (default to undefined)
let isActive: boolean; // (optional) (default to undefined)
let limit: number; // (optional) (default to 500)

const { status, data } = await apiInstance.apiSystemSiteMenusOptionsGet(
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

# **apiSystemSiteMenusPost**
> apiSystemSiteMenusPost()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration,
    SiteMenusEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let siteMenusEditDto: SiteMenusEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemSiteMenusPost(
    siteMenusEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **siteMenusEditDto** | **SiteMenusEditDto**|  | |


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

# **apiSystemSiteMenusTreeGet**
> apiSystemSiteMenusTreeGet()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let keyword: string; // (optional) (default to undefined)
let isActive: boolean; // (optional) (default to undefined)
let parentId: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSiteMenusTreeGet(
    keyword,
    isActive,
    parentId
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **keyword** | [**string**] |  | (optional) defaults to undefined|
| **isActive** | [**boolean**] |  | (optional) defaults to undefined|
| **parentId** | [**number**] |  | (optional) defaults to undefined|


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

# **clientSiteMenuParentIdGet**
> clientSiteMenuParentIdGet()


### Example

```typescript
import {
    SiteMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteMenuApi(configuration);

let parentId: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.clientSiteMenuParentIdGet(
    parentId,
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
| **parentId** | [**number**] |  | defaults to undefined|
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

