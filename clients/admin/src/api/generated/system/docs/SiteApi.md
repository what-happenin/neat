# SiteApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**adminSiteDelete**](#adminsitedelete) | **DELETE** /admin/site | 批量删除记录(级联数据)  示例：/admin/site?ids&#x3D;1,2,3|
|[**adminSiteGet**](#adminsiteget) | **GET** /admin/site | 获取站点列表  示例：/admin/site?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**adminSiteIdDelete**](#adminsiteiddelete) | **DELETE** /admin/site/{id} | 删除一条记录(级联数据)  示例：/admin/site/1|
|[**adminSiteIdPatch**](#adminsiteidpatch) | **PATCH** /admin/site/{id} | 局部更新一条记录  示例：/admin/site/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**adminSiteIdPut**](#adminsiteidput) | **PUT** /admin/site/{id} | 修改一条记录  示例：/admin/site/1|
|[**adminSitePost**](#adminsitepost) | **POST** /admin/site | 添加一条记录  示例：/admin/site/|
|[**adminSiteSiteIdGet**](#adminsitesiteidget) | **GET** /admin/site/{siteId} | 根据ID获取站点  示例：/admin/site/1|
|[**adminSiteViewCountGet**](#adminsiteviewcountget) | **GET** /admin/site/view/count | 获取总记录数量  示例：/admin/site/view/count|
|[**adminSiteViewTopGet**](#adminsiteviewtopget) | **GET** /admin/site/view/{top} | 获取指定数量列表  示例：/admin/site/view/0|
|[**apiSystemSitesDelete**](#apisystemsitesdelete) | **DELETE** /api/system/sites | 批量删除记录(级联数据)  示例：/admin/site?ids&#x3D;1,2,3|
|[**apiSystemSitesGet**](#apisystemsitesget) | **GET** /api/system/sites | 获取站点列表  示例：/admin/site?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**apiSystemSitesIdDelete**](#apisystemsitesiddelete) | **DELETE** /api/system/sites/{id} | 删除一条记录(级联数据)  示例：/admin/site/1|
|[**apiSystemSitesIdPatch**](#apisystemsitesidpatch) | **PATCH** /api/system/sites/{id} | 局部更新一条记录  示例：/admin/site/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**apiSystemSitesIdPut**](#apisystemsitesidput) | **PUT** /api/system/sites/{id} | 修改一条记录  示例：/admin/site/1|
|[**apiSystemSitesPost**](#apisystemsitespost) | **POST** /api/system/sites | 添加一条记录  示例：/admin/site/|
|[**apiSystemSitesSiteIdGet**](#apisystemsitessiteidget) | **GET** /api/system/sites/{siteId} | 根据ID获取站点  示例：/admin/site/1|
|[**apiSystemSitesViewCountGet**](#apisystemsitesviewcountget) | **GET** /api/system/sites/view/count | 获取总记录数量  示例：/admin/site/view/count|
|[**apiSystemSitesViewTopGet**](#apisystemsitesviewtopget) | **GET** /api/system/sites/view/{top} | 获取指定数量列表  示例：/admin/site/view/0|
|[**clientSiteDomainGet**](#clientsitedomainget) | **GET** /client/site/domain | 根据域名获取站点信息(缓存)  示例：/client/site/domain?host&#x3D;域名|
|[**clientSiteSiteKeyGet**](#clientsitesitekeyget) | **GET** /client/site/{siteKey} | 根据ID或名称获取站点信息(缓存)  示例：/client/site/1|
|[**clientSiteViewTopGet**](#clientsiteviewtopget) | **GET** /client/site/view/{top} | 获取指定数量列表(缓存)  示例：/client/site/view/0|

# **adminSiteDelete**
> adminSiteDelete()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteDelete(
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

# **adminSiteGet**
> adminSiteGet()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteGet(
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

# **adminSiteIdDelete**
> adminSiteIdDelete()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.adminSiteIdDelete(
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

# **adminSiteIdPatch**
> adminSiteIdPatch()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.adminSiteIdPatch(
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

# **adminSiteIdPut**
> adminSiteIdPut()


### Example

```typescript
import {
    SiteApi,
    Configuration,
    SitesEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let id: number; // (default to undefined)
let sitesEditDto: SitesEditDto; // (optional)

const { status, data } = await apiInstance.adminSiteIdPut(
    id,
    sitesEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sitesEditDto** | **SitesEditDto**|  | |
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

# **adminSitePost**
> adminSitePost()


### Example

```typescript
import {
    SiteApi,
    Configuration,
    SitesEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let sitesEditDto: SitesEditDto; // (optional)

const { status, data } = await apiInstance.adminSitePost(
    sitesEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sitesEditDto** | **SitesEditDto**|  | |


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

# **adminSiteSiteIdGet**
> adminSiteSiteIdGet()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let siteId: number; // (default to undefined)
let siteId2: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteSiteIdGet(
    siteId,
    siteId2,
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
| **siteId** | [**number**] |  | defaults to undefined|
| **siteId2** | [**number**] |  | (optional) defaults to undefined|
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

# **adminSiteViewCountGet**
> adminSiteViewCountGet()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteViewCountGet(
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

# **adminSiteViewTopGet**
> adminSiteViewTopGet()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let top: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteViewTopGet(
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

# **apiSystemSitesDelete**
> apiSystemSitesDelete()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSitesDelete(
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

# **apiSystemSitesGet**
> apiSystemSitesGet()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSitesGet(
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

# **apiSystemSitesIdDelete**
> apiSystemSitesIdDelete()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemSitesIdDelete(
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

# **apiSystemSitesIdPatch**
> apiSystemSitesIdPatch()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.apiSystemSitesIdPatch(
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

# **apiSystemSitesIdPut**
> apiSystemSitesIdPut()


### Example

```typescript
import {
    SiteApi,
    Configuration,
    SitesEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let id: number; // (default to undefined)
let sitesEditDto: SitesEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemSitesIdPut(
    id,
    sitesEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sitesEditDto** | **SitesEditDto**|  | |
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

# **apiSystemSitesPost**
> apiSystemSitesPost()


### Example

```typescript
import {
    SiteApi,
    Configuration,
    SitesEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let sitesEditDto: SitesEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemSitesPost(
    sitesEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sitesEditDto** | **SitesEditDto**|  | |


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

# **apiSystemSitesSiteIdGet**
> apiSystemSitesSiteIdGet()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let siteId: number; // (default to undefined)
let siteId2: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSitesSiteIdGet(
    siteId,
    siteId2,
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
| **siteId** | [**number**] |  | defaults to undefined|
| **siteId2** | [**number**] |  | (optional) defaults to undefined|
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

# **apiSystemSitesViewCountGet**
> apiSystemSitesViewCountGet()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSitesViewCountGet(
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

# **apiSystemSitesViewTopGet**
> apiSystemSitesViewTopGet()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let top: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSitesViewTopGet(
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

# **clientSiteDomainGet**
> clientSiteDomainGet()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let host: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.clientSiteDomainGet(
    host,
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
| **host** | [**string**] |  | (optional) defaults to undefined|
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

# **clientSiteSiteKeyGet**
> clientSiteSiteKeyGet()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let siteKey: string; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.clientSiteSiteKeyGet(
    siteKey,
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
| **siteKey** | [**string**] |  | defaults to undefined|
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

# **clientSiteViewTopGet**
> clientSiteViewTopGet()


### Example

```typescript
import {
    SiteApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SiteApi(configuration);

let top: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.clientSiteViewTopGet(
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

