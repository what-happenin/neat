# OAuthProviderApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**adminSiteOauthDelete**](#adminsiteoauthdelete) | **DELETE** /admin/site/oauth | 批量删除记录(级联数据)  示例：/admin/site/oauth?ids&#x3D;1,2,3|
|[**adminSiteOauthGet**](#adminsiteoauthget) | **GET** /admin/site/oauth | 获取分页列表  示例：/admin/site/oauth?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**adminSiteOauthIdDelete**](#adminsiteoauthiddelete) | **DELETE** /admin/site/oauth/{id} | 删除一条记录  示例：/admin/site/oauth/1|
|[**adminSiteOauthIdGet**](#adminsiteoauthidget) | **GET** /admin/site/oauth/{id} | 根据ID获取数据  示例：/admin/site/oauth/1|
|[**adminSiteOauthIdPatch**](#adminsiteoauthidpatch) | **PATCH** /admin/site/oauth/{id} | 局部更新一条记录  示例：/admin/site/oauth/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**adminSiteOauthIdPut**](#adminsiteoauthidput) | **PUT** /admin/site/oauth/{id} | 修改一条记录  示例：/admin/site/oauth/1|
|[**adminSiteOauthPost**](#adminsiteoauthpost) | **POST** /admin/site/oauth | 添加一条记录  示例：/admin/site/oauth/|
|[**adminSiteOauthViewTopGet**](#adminsiteoauthviewtopget) | **GET** /admin/site/oauth/view/{top} | 获取指定数量列表  示例：/admin/site/oauth/view/10|
|[**apiSystemSiteOauthsDelete**](#apisystemsiteoauthsdelete) | **DELETE** /api/system/site-oauths | 批量删除记录(级联数据)  示例：/admin/site/oauth?ids&#x3D;1,2,3|
|[**apiSystemSiteOauthsGet**](#apisystemsiteoauthsget) | **GET** /api/system/site-oauths | 获取分页列表  示例：/admin/site/oauth?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**apiSystemSiteOauthsIdDelete**](#apisystemsiteoauthsiddelete) | **DELETE** /api/system/site-oauths/{id} | 删除一条记录  示例：/admin/site/oauth/1|
|[**apiSystemSiteOauthsIdGet**](#apisystemsiteoauthsidget) | **GET** /api/system/site-oauths/{id} | 根据ID获取数据  示例：/admin/site/oauth/1|
|[**apiSystemSiteOauthsIdPatch**](#apisystemsiteoauthsidpatch) | **PATCH** /api/system/site-oauths/{id} | 局部更新一条记录  示例：/admin/site/oauth/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**apiSystemSiteOauthsIdPut**](#apisystemsiteoauthsidput) | **PUT** /api/system/site-oauths/{id} | 修改一条记录  示例：/admin/site/oauth/1|
|[**apiSystemSiteOauthsPost**](#apisystemsiteoauthspost) | **POST** /api/system/site-oauths | 添加一条记录  示例：/admin/site/oauth/|
|[**apiSystemSiteOauthsViewTopGet**](#apisystemsiteoauthsviewtopget) | **GET** /api/system/site-oauths/view/{top} | 获取指定数量列表  示例：/admin/site/oauth/view/10|
|[**clientSiteOauthViewTopGet**](#clientsiteoauthviewtopget) | **GET** /client/site/oauth/view/{top} | 获取指定数量列表(缓存)  示例：/client/site/oauth/view/10|

# **adminSiteOauthDelete**
> adminSiteOauthDelete()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteOauthDelete(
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

# **adminSiteOauthGet**
> adminSiteOauthGet()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteOauthGet(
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

# **adminSiteOauthIdDelete**
> adminSiteOauthIdDelete()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.adminSiteOauthIdDelete(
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

# **adminSiteOauthIdGet**
> adminSiteOauthIdGet()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let id: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteOauthIdGet(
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

# **adminSiteOauthIdPatch**
> adminSiteOauthIdPatch()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.adminSiteOauthIdPatch(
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

# **adminSiteOauthIdPut**
> adminSiteOauthIdPut()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration,
    OAuthProvidersEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let id: number; // (default to undefined)
let oAuthProvidersEditDto: OAuthProvidersEditDto; // (optional)

const { status, data } = await apiInstance.adminSiteOauthIdPut(
    id,
    oAuthProvidersEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **oAuthProvidersEditDto** | **OAuthProvidersEditDto**|  | |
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

# **adminSiteOauthPost**
> adminSiteOauthPost()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration,
    OAuthProvidersEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let oAuthProvidersEditDto: OAuthProvidersEditDto; // (optional)

const { status, data } = await apiInstance.adminSiteOauthPost(
    oAuthProvidersEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **oAuthProvidersEditDto** | **OAuthProvidersEditDto**|  | |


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

# **adminSiteOauthViewTopGet**
> adminSiteOauthViewTopGet()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let top: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteOauthViewTopGet(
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

# **apiSystemSiteOauthsDelete**
> apiSystemSiteOauthsDelete()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSiteOauthsDelete(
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

# **apiSystemSiteOauthsGet**
> apiSystemSiteOauthsGet()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSiteOauthsGet(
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

# **apiSystemSiteOauthsIdDelete**
> apiSystemSiteOauthsIdDelete()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemSiteOauthsIdDelete(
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

# **apiSystemSiteOauthsIdGet**
> apiSystemSiteOauthsIdGet()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let id: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSiteOauthsIdGet(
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

# **apiSystemSiteOauthsIdPatch**
> apiSystemSiteOauthsIdPatch()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.apiSystemSiteOauthsIdPatch(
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

# **apiSystemSiteOauthsIdPut**
> apiSystemSiteOauthsIdPut()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration,
    OAuthProvidersEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let id: number; // (default to undefined)
let oAuthProvidersEditDto: OAuthProvidersEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemSiteOauthsIdPut(
    id,
    oAuthProvidersEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **oAuthProvidersEditDto** | **OAuthProvidersEditDto**|  | |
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

# **apiSystemSiteOauthsPost**
> apiSystemSiteOauthsPost()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration,
    OAuthProvidersEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let oAuthProvidersEditDto: OAuthProvidersEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemSiteOauthsPost(
    oAuthProvidersEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **oAuthProvidersEditDto** | **OAuthProvidersEditDto**|  | |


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

# **apiSystemSiteOauthsViewTopGet**
> apiSystemSiteOauthsViewTopGet()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let top: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSiteOauthsViewTopGet(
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

# **clientSiteOauthViewTopGet**
> clientSiteOauthViewTopGet()


### Example

```typescript
import {
    OAuthProviderApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthProviderApi(configuration);

let top: number; // (default to undefined)
let types: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.clientSiteOauthViewTopGet(
    top,
    types,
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
| **types** | [**string**] |  | (optional) defaults to undefined|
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

