# ManagerMenuApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**accountManagerMenuGet**](#accountmanagermenuget) | **GET** /account/manager/menu | 获取管理员导航树目录列表  示例：/account/manager/menu|
|[**adminManagerMenuDelete**](#adminmanagermenudelete) | **DELETE** /admin/manager/menu | 批量删除记录(级联数据)  示例：/admin/manager/menu?ids&#x3D;1,2,3|
|[**adminManagerMenuGet**](#adminmanagermenuget) | **GET** /admin/manager/menu | 获取导航树目录列表  示例：/admin/manager/menu|
|[**adminManagerMenuNavIdDelete**](#adminmanagermenunaviddelete) | **DELETE** /admin/manager/menu/{navId} | 删除一条记录  示例：/admin/manager/menu/1|
|[**adminManagerMenuNavIdGet**](#adminmanagermenunavidget) | **GET** /admin/manager/menu/{navId} | 根据ID获取导航  示例：/admin/manager/menu/1|
|[**adminManagerMenuNavIdPatch**](#adminmanagermenunavidpatch) | **PATCH** /admin/manager/menu/{navId} | 局部更新一条记录  示例：/admin/manager/menu/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**adminManagerMenuNavIdPut**](#adminmanagermenunavidput) | **PUT** /admin/manager/menu/{navId} | 修改一条记录  示例：/admin/manager/menu/1|
|[**adminManagerMenuPost**](#adminmanagermenupost) | **POST** /admin/manager/menu | 添加一条记录  示例：/admin/manager/menu|
|[**apiSystemManagerMenusDelete**](#apisystemmanagermenusdelete) | **DELETE** /api/system/manager-menus | 批量删除记录(级联数据)  示例：/admin/manager/menu?ids&#x3D;1,2,3|
|[**apiSystemManagerMenusGet**](#apisystemmanagermenusget) | **GET** /api/system/manager-menus | 获取导航树目录列表  示例：/admin/manager/menu|
|[**apiSystemManagerMenusNavIdDelete**](#apisystemmanagermenusnaviddelete) | **DELETE** /api/system/manager-menus/{navId} | 删除一条记录  示例：/admin/manager/menu/1|
|[**apiSystemManagerMenusNavIdGet**](#apisystemmanagermenusnavidget) | **GET** /api/system/manager-menus/{navId} | 根据ID获取导航  示例：/admin/manager/menu/1|
|[**apiSystemManagerMenusNavIdPatch**](#apisystemmanagermenusnavidpatch) | **PATCH** /api/system/manager-menus/{navId} | 局部更新一条记录  示例：/admin/manager/menu/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**apiSystemManagerMenusNavIdPut**](#apisystemmanagermenusnavidput) | **PUT** /api/system/manager-menus/{navId} | 修改一条记录  示例：/admin/manager/menu/1|
|[**apiSystemManagerMenusPost**](#apisystemmanagermenuspost) | **POST** /api/system/manager-menus | 添加一条记录  示例：/admin/manager/menu|

# **accountManagerMenuGet**
> accountManagerMenuGet()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.accountManagerMenuGet(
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

# **adminManagerMenuDelete**
> adminManagerMenuDelete()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminManagerMenuDelete(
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

# **adminManagerMenuGet**
> adminManagerMenuGet()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let parentId: number; // (optional) (default to undefined)
let isIncludeHidden: boolean; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminManagerMenuGet(
    parentId,
    isIncludeHidden,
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
| **parentId** | [**number**] |  | (optional) defaults to undefined|
| **isIncludeHidden** | [**boolean**] |  | (optional) defaults to undefined|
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

# **adminManagerMenuNavIdDelete**
> adminManagerMenuNavIdDelete()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let navId: number; // (default to undefined)

const { status, data } = await apiInstance.adminManagerMenuNavIdDelete(
    navId
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **navId** | [**number**] |  | defaults to undefined|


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

# **adminManagerMenuNavIdGet**
> adminManagerMenuNavIdGet()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let navId: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminManagerMenuNavIdGet(
    navId,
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
| **navId** | [**number**] |  | defaults to undefined|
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

# **adminManagerMenuNavIdPatch**
> adminManagerMenuNavIdPatch()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let navId: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.adminManagerMenuNavIdPatch(
    navId,
    operation
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **operation** | **Array<Operation>**|  | |
| **navId** | [**number**] |  | defaults to undefined|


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

# **adminManagerMenuNavIdPut**
> adminManagerMenuNavIdPut()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration,
    ManagerMenusEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let navId: number; // (default to undefined)
let managerMenusEditDto: ManagerMenusEditDto; // (optional)

const { status, data } = await apiInstance.adminManagerMenuNavIdPut(
    navId,
    managerMenusEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managerMenusEditDto** | **ManagerMenusEditDto**|  | |
| **navId** | [**number**] |  | defaults to undefined|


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

# **adminManagerMenuPost**
> adminManagerMenuPost()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration,
    ManagerMenusEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let managerMenusEditDto: ManagerMenusEditDto; // (optional)

const { status, data } = await apiInstance.adminManagerMenuPost(
    managerMenusEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managerMenusEditDto** | **ManagerMenusEditDto**|  | |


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

# **apiSystemManagerMenusDelete**
> apiSystemManagerMenusDelete()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemManagerMenusDelete(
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

# **apiSystemManagerMenusGet**
> apiSystemManagerMenusGet()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let parentId: number; // (optional) (default to undefined)
let isIncludeHidden: boolean; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemManagerMenusGet(
    parentId,
    isIncludeHidden,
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
| **parentId** | [**number**] |  | (optional) defaults to undefined|
| **isIncludeHidden** | [**boolean**] |  | (optional) defaults to undefined|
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

# **apiSystemManagerMenusNavIdDelete**
> apiSystemManagerMenusNavIdDelete()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let navId: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemManagerMenusNavIdDelete(
    navId
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **navId** | [**number**] |  | defaults to undefined|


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

# **apiSystemManagerMenusNavIdGet**
> apiSystemManagerMenusNavIdGet()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let navId: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemManagerMenusNavIdGet(
    navId,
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
| **navId** | [**number**] |  | defaults to undefined|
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

# **apiSystemManagerMenusNavIdPatch**
> apiSystemManagerMenusNavIdPatch()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let navId: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.apiSystemManagerMenusNavIdPatch(
    navId,
    operation
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **operation** | **Array<Operation>**|  | |
| **navId** | [**number**] |  | defaults to undefined|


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

# **apiSystemManagerMenusNavIdPut**
> apiSystemManagerMenusNavIdPut()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration,
    ManagerMenusEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let navId: number; // (default to undefined)
let managerMenusEditDto: ManagerMenusEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemManagerMenusNavIdPut(
    navId,
    managerMenusEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managerMenusEditDto** | **ManagerMenusEditDto**|  | |
| **navId** | [**number**] |  | defaults to undefined|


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

# **apiSystemManagerMenusPost**
> apiSystemManagerMenusPost()


### Example

```typescript
import {
    ManagerMenuApi,
    Configuration,
    ManagerMenusEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerMenuApi(configuration);

let managerMenusEditDto: ManagerMenusEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemManagerMenusPost(
    managerMenusEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managerMenusEditDto** | **ManagerMenusEditDto**|  | |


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

