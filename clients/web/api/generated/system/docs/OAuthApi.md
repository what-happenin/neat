# OAuthApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiSystemOauthLoginPost**](#apisystemoauthloginpost) | **POST** /api/system/oauth/login | 第三方授权登录|
|[**apiSystemOauthRedirectGet**](#apisystemoauthredirectget) | **GET** /api/system/oauth/redirect | OAuth2生成授权跳转链接|
|[**oAuthLoginPost**](#oauthloginpost) | **POST** /OAuth/login | 第三方授权登录|
|[**oAuthRedirectGet**](#oauthredirectget) | **GET** /OAuth/redirect | OAuth2生成授权跳转链接|

# **apiSystemOauthLoginPost**
> apiSystemOauthLoginPost()


### Example

```typescript
import {
    OAuthApi,
    Configuration,
    LoginOAuthDto
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthApi(configuration);

let loginOAuthDto: LoginOAuthDto; // (optional)

const { status, data } = await apiInstance.apiSystemOauthLoginPost(
    loginOAuthDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **loginOAuthDto** | **LoginOAuthDto**|  | |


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

# **apiSystemOauthRedirectGet**
> apiSystemOauthRedirectGet()


### Example

```typescript
import {
    OAuthApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthApi(configuration);

let siteId: number; // (optional) (default to undefined)
let provider: string; // (optional) (default to undefined)
let type: string; // (optional) (default to undefined)
let redirectUri: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemOauthRedirectGet(
    siteId,
    provider,
    type,
    redirectUri
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **siteId** | [**number**] |  | (optional) defaults to undefined|
| **provider** | [**string**] |  | (optional) defaults to undefined|
| **type** | [**string**] |  | (optional) defaults to undefined|
| **redirectUri** | [**string**] |  | (optional) defaults to undefined|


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

# **oAuthLoginPost**
> oAuthLoginPost()


### Example

```typescript
import {
    OAuthApi,
    Configuration,
    LoginOAuthDto
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthApi(configuration);

let loginOAuthDto: LoginOAuthDto; // (optional)

const { status, data } = await apiInstance.oAuthLoginPost(
    loginOAuthDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **loginOAuthDto** | **LoginOAuthDto**|  | |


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

# **oAuthRedirectGet**
> oAuthRedirectGet()


### Example

```typescript
import {
    OAuthApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new OAuthApi(configuration);

let siteId: number; // (optional) (default to undefined)
let provider: string; // (optional) (default to undefined)
let type: string; // (optional) (default to undefined)
let redirectUri: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.oAuthRedirectGet(
    siteId,
    provider,
    type,
    redirectUri
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **siteId** | [**number**] |  | (optional) defaults to undefined|
| **provider** | [**string**] |  | (optional) defaults to undefined|
| **type** | [**string**] |  | (optional) defaults to undefined|
| **redirectUri** | [**string**] |  | (optional) defaults to undefined|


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

