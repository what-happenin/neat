# VerifyCodeApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiSystemVerifyCodesEmailEmailGet**](#apisystemverifycodesemailemailget) | **GET** /api/system/verify-codes/email/{email} | 发送邮箱验证码  示例：/verifycode/email/test@qq.com|
|[**apiSystemVerifyCodesGet**](#apisystemverifycodesget) | **GET** /api/system/verify-codes | 获取图形验证码  示例：/verifycode|
|[**apiSystemVerifyCodesMobileMobileGet**](#apisystemverifycodesmobilemobileget) | **GET** /api/system/verify-codes/mobile/{mobile} | 发送手机验证码  示例：/verifycode/mobile/13800138000|
|[**apiSystemVerifyCodesPost**](#apisystemverifycodespost) | **POST** /api/system/verify-codes | 验证普通验证码  示例：/verifycode|
|[**verifyCodeEmailEmailGet**](#verifycodeemailemailget) | **GET** /VerifyCode/email/{email} | 发送邮箱验证码  示例：/verifycode/email/test@qq.com|
|[**verifyCodeGet**](#verifycodeget) | **GET** /VerifyCode | 获取图形验证码  示例：/verifycode|
|[**verifyCodeMobileMobileGet**](#verifycodemobilemobileget) | **GET** /VerifyCode/mobile/{mobile} | 发送手机验证码  示例：/verifycode/mobile/13800138000|
|[**verifyCodePost**](#verifycodepost) | **POST** /VerifyCode | 验证普通验证码  示例：/verifycode|

# **apiSystemVerifyCodesEmailEmailGet**
> apiSystemVerifyCodesEmailEmailGet()


### Example

```typescript
import {
    VerifyCodeApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new VerifyCodeApi(configuration);

let email: string; // (default to undefined)
let check: number; // (optional) (default to 1)

const { status, data } = await apiInstance.apiSystemVerifyCodesEmailEmailGet(
    email,
    check
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **email** | [**string**] |  | defaults to undefined|
| **check** | [**number**] |  | (optional) defaults to 1|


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

# **apiSystemVerifyCodesGet**
> apiSystemVerifyCodesGet()


### Example

```typescript
import {
    VerifyCodeApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new VerifyCodeApi(configuration);

const { status, data } = await apiInstance.apiSystemVerifyCodesGet();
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

# **apiSystemVerifyCodesMobileMobileGet**
> apiSystemVerifyCodesMobileMobileGet()


### Example

```typescript
import {
    VerifyCodeApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new VerifyCodeApi(configuration);

let mobile: string; // (default to undefined)
let check: number; // (optional) (default to 1)

const { status, data } = await apiInstance.apiSystemVerifyCodesMobileMobileGet(
    mobile,
    check
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **mobile** | [**string**] |  | defaults to undefined|
| **check** | [**number**] |  | (optional) defaults to 1|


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

# **apiSystemVerifyCodesPost**
> apiSystemVerifyCodesPost()


### Example

```typescript
import {
    VerifyCodeApi,
    Configuration,
    VerifyCode
} from './api';

const configuration = new Configuration();
const apiInstance = new VerifyCodeApi(configuration);

let verifyCode: VerifyCode; // (optional)

const { status, data } = await apiInstance.apiSystemVerifyCodesPost(
    verifyCode
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **verifyCode** | **VerifyCode**|  | |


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

# **verifyCodeEmailEmailGet**
> verifyCodeEmailEmailGet()


### Example

```typescript
import {
    VerifyCodeApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new VerifyCodeApi(configuration);

let email: string; // (default to undefined)
let check: number; // (optional) (default to 1)

const { status, data } = await apiInstance.verifyCodeEmailEmailGet(
    email,
    check
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **email** | [**string**] |  | defaults to undefined|
| **check** | [**number**] |  | (optional) defaults to 1|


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

# **verifyCodeGet**
> verifyCodeGet()


### Example

```typescript
import {
    VerifyCodeApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new VerifyCodeApi(configuration);

const { status, data } = await apiInstance.verifyCodeGet();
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

# **verifyCodeMobileMobileGet**
> verifyCodeMobileMobileGet()


### Example

```typescript
import {
    VerifyCodeApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new VerifyCodeApi(configuration);

let mobile: string; // (default to undefined)
let check: number; // (optional) (default to 1)

const { status, data } = await apiInstance.verifyCodeMobileMobileGet(
    mobile,
    check
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **mobile** | [**string**] |  | defaults to undefined|
| **check** | [**number**] |  | (optional) defaults to 1|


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

# **verifyCodePost**
> verifyCodePost()


### Example

```typescript
import {
    VerifyCodeApi,
    Configuration,
    VerifyCode
} from './api';

const configuration = new Configuration();
const apiInstance = new VerifyCodeApi(configuration);

let verifyCode: VerifyCode; // (optional)

const { status, data } = await apiInstance.verifyCodePost(
    verifyCode
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **verifyCode** | **VerifyCode**|  | |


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

