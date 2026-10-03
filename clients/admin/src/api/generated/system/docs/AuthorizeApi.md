# AuthorizeApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiSystemAuthLoginPhonePost**](#apisystemauthloginphonepost) | **POST** /api/system/auth/login/phone | 手机验证码登录（使用短信验证码直接获取访问令牌）|
|[**apiSystemAuthLoginPost**](#apisystemauthloginpost) | **POST** /api/system/auth/login | 用户名密码登录（支持用户名/邮箱/手机号 + 密码）|
|[**apiSystemAuthLogoutPost**](#apisystemauthlogoutpost) | **POST** /api/system/auth/logout | 注销登录（清除服务器端登录状态）|
|[**apiSystemAuthResetPost**](#apisystemauthresetpost) | **POST** /api/system/auth/reset | 重设登录密码（通过手机或邮箱验证码）|
|[**apiSystemAuthRetokenPost**](#apisystemauthretokenpost) | **POST** /api/system/auth/retoken | 使用RefreshToken刷新访问令牌|
|[**authLoginPhonePost**](#authloginphonepost) | **POST** /auth/login/phone | 手机验证码登录（使用短信验证码直接获取访问令牌）|
|[**authLoginPost**](#authloginpost) | **POST** /auth/login | 用户名密码登录（支持用户名/邮箱/手机号 + 密码）|
|[**authLogoutPost**](#authlogoutpost) | **POST** /auth/logout | 注销登录（清除服务器端登录状态）|
|[**authResetPost**](#authresetpost) | **POST** /auth/reset | 重设登录密码（通过手机或邮箱验证码）|
|[**authRetokenPost**](#authretokenpost) | **POST** /auth/retoken | 使用RefreshToken刷新访问令牌|

# **apiSystemAuthLoginPhonePost**
> apiSystemAuthLoginPhonePost()


### Example

```typescript
import {
    AuthorizeApi,
    Configuration,
    LoginPhoneDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AuthorizeApi(configuration);

let loginPhoneDto: LoginPhoneDto; // (optional)

const { status, data } = await apiInstance.apiSystemAuthLoginPhonePost(
    loginPhoneDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **loginPhoneDto** | **LoginPhoneDto**|  | |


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

# **apiSystemAuthLoginPost**
> apiSystemAuthLoginPost()


### Example

```typescript
import {
    AuthorizeApi,
    Configuration,
    LoginDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AuthorizeApi(configuration);

let loginDto: LoginDto; // (optional)

const { status, data } = await apiInstance.apiSystemAuthLoginPost(
    loginDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **loginDto** | **LoginDto**|  | |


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

# **apiSystemAuthLogoutPost**
> apiSystemAuthLogoutPost()


### Example

```typescript
import {
    AuthorizeApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AuthorizeApi(configuration);

const { status, data } = await apiInstance.apiSystemAuthLogoutPost();
```

### Parameters
This endpoint does not have any parameters.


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

# **apiSystemAuthResetPost**
> apiSystemAuthResetPost()


### Example

```typescript
import {
    AuthorizeApi,
    Configuration,
    PasswordResetDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AuthorizeApi(configuration);

let passwordResetDto: PasswordResetDto; // (optional)

const { status, data } = await apiInstance.apiSystemAuthResetPost(
    passwordResetDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **passwordResetDto** | **PasswordResetDto**|  | |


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

# **apiSystemAuthRetokenPost**
> apiSystemAuthRetokenPost()


### Example

```typescript
import {
    AuthorizeApi,
    Configuration,
    Tokens
} from './api';

const configuration = new Configuration();
const apiInstance = new AuthorizeApi(configuration);

let tokens: Tokens; // (optional)

const { status, data } = await apiInstance.apiSystemAuthRetokenPost(
    tokens
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **tokens** | **Tokens**|  | |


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

# **authLoginPhonePost**
> authLoginPhonePost()


### Example

```typescript
import {
    AuthorizeApi,
    Configuration,
    LoginPhoneDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AuthorizeApi(configuration);

let loginPhoneDto: LoginPhoneDto; // (optional)

const { status, data } = await apiInstance.authLoginPhonePost(
    loginPhoneDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **loginPhoneDto** | **LoginPhoneDto**|  | |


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

# **authLoginPost**
> authLoginPost()


### Example

```typescript
import {
    AuthorizeApi,
    Configuration,
    LoginDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AuthorizeApi(configuration);

let loginDto: LoginDto; // (optional)

const { status, data } = await apiInstance.authLoginPost(
    loginDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **loginDto** | **LoginDto**|  | |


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

# **authLogoutPost**
> authLogoutPost()


### Example

```typescript
import {
    AuthorizeApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new AuthorizeApi(configuration);

const { status, data } = await apiInstance.authLogoutPost();
```

### Parameters
This endpoint does not have any parameters.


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

# **authResetPost**
> authResetPost()


### Example

```typescript
import {
    AuthorizeApi,
    Configuration,
    PasswordResetDto
} from './api';

const configuration = new Configuration();
const apiInstance = new AuthorizeApi(configuration);

let passwordResetDto: PasswordResetDto; // (optional)

const { status, data } = await apiInstance.authResetPost(
    passwordResetDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **passwordResetDto** | **PasswordResetDto**|  | |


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

# **authRetokenPost**
> authRetokenPost()


### Example

```typescript
import {
    AuthorizeApi,
    Configuration,
    Tokens
} from './api';

const configuration = new Configuration();
const apiInstance = new AuthorizeApi(configuration);

let tokens: Tokens; // (optional)

const { status, data } = await apiInstance.authRetokenPost(
    tokens
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **tokens** | **Tokens**|  | |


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

