# SitePaymentsApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**adminSitePaymentDelete**](#adminsitepaymentdelete) | **DELETE** /admin/site/payment | 批量删除记录  示例：//admin/site/payment?ids&#x3D;1,2,3|
|[**adminSitePaymentGet**](#adminsitepaymentget) | **GET** /admin/site/payment | 获取分页列表  示例：/admin/site/payment?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**adminSitePaymentIdDelete**](#adminsitepaymentiddelete) | **DELETE** /admin/site/payment/{id} | 删除一条记录  示例：/admin/site/payment/1|
|[**adminSitePaymentIdGet**](#adminsitepaymentidget) | **GET** /admin/site/payment/{id} | 根据ID获取数据  示例：/admin/site/payment/1|
|[**adminSitePaymentIdPatch**](#adminsitepaymentidpatch) | **PATCH** /admin/site/payment/{id} | 局部更新一条记录  示例：/admin/site/payment/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**adminSitePaymentIdPut**](#adminsitepaymentidput) | **PUT** /admin/site/payment/{id} | 修改一条记录  示例：/admin/site/payment/1|
|[**adminSitePaymentPost**](#adminsitepaymentpost) | **POST** /admin/site/payment | 添加一条记录  示例：/admin/site/payment|
|[**adminSitePaymentViewTopGet**](#adminsitepaymentviewtopget) | **GET** /admin/site/payment/view/{top} | 获取列表  示例：/admin/site/payment/view/10|
|[**apiSystemSitePaymentsDelete**](#apisystemsitepaymentsdelete) | **DELETE** /api/system/site-payments | 批量删除记录  示例：//admin/site/payment?ids&#x3D;1,2,3|
|[**apiSystemSitePaymentsGet**](#apisystemsitepaymentsget) | **GET** /api/system/site-payments | 获取分页列表  示例：/admin/site/payment?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**apiSystemSitePaymentsIdDelete**](#apisystemsitepaymentsiddelete) | **DELETE** /api/system/site-payments/{id} | 删除一条记录  示例：/admin/site/payment/1|
|[**apiSystemSitePaymentsIdGet**](#apisystemsitepaymentsidget) | **GET** /api/system/site-payments/{id} | 根据ID获取数据  示例：/admin/site/payment/1|
|[**apiSystemSitePaymentsIdPatch**](#apisystemsitepaymentsidpatch) | **PATCH** /api/system/site-payments/{id} | 局部更新一条记录  示例：/admin/site/payment/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**apiSystemSitePaymentsIdPut**](#apisystemsitepaymentsidput) | **PUT** /api/system/site-payments/{id} | 修改一条记录  示例：/admin/site/payment/1|
|[**apiSystemSitePaymentsPost**](#apisystemsitepaymentspost) | **POST** /api/system/site-payments | 添加一条记录  示例：/admin/site/payment|
|[**apiSystemSitePaymentsViewTopGet**](#apisystemsitepaymentsviewtopget) | **GET** /api/system/site-payments/view/{top} | 获取列表  示例：/admin/site/payment/view/10|
|[**clientPaymentViewTopGet**](#clientpaymentviewtopget) | **GET** /client/payment/view/{top} | 获取列表(缓存)  示例：/client/payment/view/10|

# **adminSitePaymentDelete**
> adminSitePaymentDelete()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSitePaymentDelete(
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

# **adminSitePaymentGet**
> adminSitePaymentGet()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let types: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSitePaymentGet(
    types,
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
| **types** | [**string**] |  | (optional) defaults to undefined|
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

# **adminSitePaymentIdDelete**
> adminSitePaymentIdDelete()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.adminSitePaymentIdDelete(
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

# **adminSitePaymentIdGet**
> adminSitePaymentIdGet()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let id: number; // (default to undefined)
let types: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSitePaymentIdGet(
    id,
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
| **id** | [**number**] |  | defaults to undefined|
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

# **adminSitePaymentIdPatch**
> adminSitePaymentIdPatch()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.adminSitePaymentIdPatch(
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

# **adminSitePaymentIdPut**
> adminSitePaymentIdPut()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration,
    SitePaymentsEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let id: number; // (default to undefined)
let sitePaymentsEditDto: SitePaymentsEditDto; // (optional)

const { status, data } = await apiInstance.adminSitePaymentIdPut(
    id,
    sitePaymentsEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sitePaymentsEditDto** | **SitePaymentsEditDto**|  | |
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

# **adminSitePaymentPost**
> adminSitePaymentPost()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration,
    SitePaymentsEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let sitePaymentsEditDto: SitePaymentsEditDto; // (optional)

const { status, data } = await apiInstance.adminSitePaymentPost(
    sitePaymentsEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sitePaymentsEditDto** | **SitePaymentsEditDto**|  | |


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

# **adminSitePaymentViewTopGet**
> adminSitePaymentViewTopGet()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let top: number; // (default to undefined)
let types: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSitePaymentViewTopGet(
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

# **apiSystemSitePaymentsDelete**
> apiSystemSitePaymentsDelete()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSitePaymentsDelete(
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

# **apiSystemSitePaymentsGet**
> apiSystemSitePaymentsGet()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let types: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSitePaymentsGet(
    types,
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
| **types** | [**string**] |  | (optional) defaults to undefined|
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

# **apiSystemSitePaymentsIdDelete**
> apiSystemSitePaymentsIdDelete()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemSitePaymentsIdDelete(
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

# **apiSystemSitePaymentsIdGet**
> apiSystemSitePaymentsIdGet()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let id: number; // (default to undefined)
let types: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSitePaymentsIdGet(
    id,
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
| **id** | [**number**] |  | defaults to undefined|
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

# **apiSystemSitePaymentsIdPatch**
> apiSystemSitePaymentsIdPatch()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.apiSystemSitePaymentsIdPatch(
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

# **apiSystemSitePaymentsIdPut**
> apiSystemSitePaymentsIdPut()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration,
    SitePaymentsEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let id: number; // (default to undefined)
let sitePaymentsEditDto: SitePaymentsEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemSitePaymentsIdPut(
    id,
    sitePaymentsEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sitePaymentsEditDto** | **SitePaymentsEditDto**|  | |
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

# **apiSystemSitePaymentsPost**
> apiSystemSitePaymentsPost()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration,
    SitePaymentsEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let sitePaymentsEditDto: SitePaymentsEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemSitePaymentsPost(
    sitePaymentsEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sitePaymentsEditDto** | **SitePaymentsEditDto**|  | |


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

# **apiSystemSitePaymentsViewTopGet**
> apiSystemSitePaymentsViewTopGet()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let top: number; // (default to undefined)
let types: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSitePaymentsViewTopGet(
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

# **clientPaymentViewTopGet**
> clientPaymentViewTopGet()


### Example

```typescript
import {
    SitePaymentsApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SitePaymentsApi(configuration);

let top: number; // (default to undefined)
let types: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.clientPaymentViewTopGet(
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

