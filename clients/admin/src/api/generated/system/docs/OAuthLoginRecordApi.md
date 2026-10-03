# OAuthLoginRecordApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**adminSiteOauthLoginDelete**](#adminsiteoauthlogindelete) | **DELETE** /admin/site/oauth/login | 批量删除记录(级联数据)  示例：/admin/site/oauth/login?ids&#x3D;1,2,3|
|[**adminSiteOauthLoginGet**](#adminsiteoauthloginget) | **GET** /admin/site/oauth/login | 获取分页列表  示例：/admin/site/oauth/login?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**adminSiteOauthLoginIdDelete**](#adminsiteoauthloginiddelete) | **DELETE** /admin/site/oauth/login/{id} | 删除一条记录  示例：/admin/site/oauth/login/1|
|[**apiSystemSiteOauthLoginsDelete**](#apisystemsiteoauthloginsdelete) | **DELETE** /api/system/site-oauth-logins | 批量删除记录(级联数据)  示例：/admin/site/oauth/login?ids&#x3D;1,2,3|
|[**apiSystemSiteOauthLoginsGet**](#apisystemsiteoauthloginsget) | **GET** /api/system/site-oauth-logins | 获取分页列表  示例：/admin/site/oauth/login?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**apiSystemSiteOauthLoginsIdDelete**](#apisystemsiteoauthloginsiddelete) | **DELETE** /api/system/site-oauth-logins/{id} | 删除一条记录  示例：/admin/site/oauth/login/1|

# **adminSiteOauthLoginDelete**
> adminSiteOauthLoginDelete()


### Example

```typescript
import {
    OAuthLoginRecordApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthLoginRecordApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteOauthLoginDelete(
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

# **adminSiteOauthLoginGet**
> adminSiteOauthLoginGet()


### Example

```typescript
import {
    OAuthLoginRecordApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthLoginRecordApi(configuration);

let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminSiteOauthLoginGet(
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

# **adminSiteOauthLoginIdDelete**
> adminSiteOauthLoginIdDelete()


### Example

```typescript
import {
    OAuthLoginRecordApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthLoginRecordApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.adminSiteOauthLoginIdDelete(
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

# **apiSystemSiteOauthLoginsDelete**
> apiSystemSiteOauthLoginsDelete()


### Example

```typescript
import {
    OAuthLoginRecordApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthLoginRecordApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSiteOauthLoginsDelete(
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

# **apiSystemSiteOauthLoginsGet**
> apiSystemSiteOauthLoginsGet()


### Example

```typescript
import {
    OAuthLoginRecordApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthLoginRecordApi(configuration);

let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemSiteOauthLoginsGet(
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

# **apiSystemSiteOauthLoginsIdDelete**
> apiSystemSiteOauthLoginsIdDelete()


### Example

```typescript
import {
    OAuthLoginRecordApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthLoginRecordApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemSiteOauthLoginsIdDelete(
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

