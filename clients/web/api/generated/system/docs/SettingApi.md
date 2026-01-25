# SettingApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**adminSettingCenterConfigGet**](#adminsettingcenterconfigget) | **GET** /admin/setting/center/config | 获取系统管理配置(缓存)  示例：/admin/setting/center/config|
|[**adminSettingMemberconfigPut**](#adminsettingmemberconfigput) | **PUT** /admin/setting/memberconfig | 修改会员配置  示例：/admin/setting/memberconfig|
|[**adminSettingSmsAccountTestPost**](#adminsettingsmsaccounttestpost) | **POST** /admin/setting/sms/account/test | 测试发送短信  示例：/admin/setting/sms/account/test|
|[**adminSettingSysconfigPatch**](#adminsettingsysconfigpatch) | **PATCH** /admin/setting/sysconfig | 局部更新系统配置（仅更新提交的字段）  示例：PATCH /admin/setting/sysconfig  Body（JSON Patch，RFC 6902）：   [    { \&quot;op\&quot;: \&quot;replace\&quot;, \&quot;path\&quot;: \&quot;/webName\&quot;, \&quot;value\&quot;: \&quot;新名称\&quot; },    { \&quot;op\&quot;: \&quot;replace\&quot;, \&quot;path\&quot;: \&quot;/emailPort\&quot;, \&quot;value\&quot;: 25 }  ]  说明：  - 这里使用的是 JSON Patch（RFC 6902 标准），不是传统的部分字段 JSON。  - 前端按“操作(op)+路径(path)+值(value)”构造一个操作列表，后端按序应用到 DTO 上。  - 我们仅使用 replace 操作，避免 remove/move/copy 等高风险操作（可在服务端限制）。|
|[**adminSettingSysconfigPut**](#adminsettingsysconfigput) | **PUT** /admin/setting/sysconfig | 修改系统配置  示例：/admin/setting/sysconfig|
|[**adminSettingTypeGet**](#adminsettingtypeget) | **GET** /admin/setting/{type} | 获取系统配置  示例：/admin/setting/sysconfig|
|[**apiSystemSettingsCenterConfigGet**](#apisystemsettingscenterconfigget) | **GET** /api/system/settings/center/config | 获取系统管理配置(缓存)  示例：/admin/setting/center/config|
|[**apiSystemSettingsMemberconfigPut**](#apisystemsettingsmemberconfigput) | **PUT** /api/system/settings/memberconfig | 修改会员配置  示例：/admin/setting/memberconfig|
|[**apiSystemSettingsSmsAccountTestPost**](#apisystemsettingssmsaccounttestpost) | **POST** /api/system/settings/sms/account/test | 测试发送短信  示例：/admin/setting/sms/account/test|
|[**apiSystemSettingsSysconfigPatch**](#apisystemsettingssysconfigpatch) | **PATCH** /api/system/settings/sysconfig | 局部更新系统配置（仅更新提交的字段）  示例：PATCH /admin/setting/sysconfig  Body（JSON Patch，RFC 6902）：   [    { \&quot;op\&quot;: \&quot;replace\&quot;, \&quot;path\&quot;: \&quot;/webName\&quot;, \&quot;value\&quot;: \&quot;新名称\&quot; },    { \&quot;op\&quot;: \&quot;replace\&quot;, \&quot;path\&quot;: \&quot;/emailPort\&quot;, \&quot;value\&quot;: 25 }  ]  说明：  - 这里使用的是 JSON Patch（RFC 6902 标准），不是传统的部分字段 JSON。  - 前端按“操作(op)+路径(path)+值(value)”构造一个操作列表，后端按序应用到 DTO 上。  - 我们仅使用 replace 操作，避免 remove/move/copy 等高风险操作（可在服务端限制）。|
|[**apiSystemSettingsSysconfigPut**](#apisystemsettingssysconfigput) | **PUT** /api/system/settings/sysconfig | 修改系统配置  示例：/admin/setting/sysconfig|
|[**apiSystemSettingsTypeGet**](#apisystemsettingstypeget) | **GET** /api/system/settings/{type} | 获取系统配置  示例：/admin/setting/sysconfig|
|[**clientSettingTypeGet**](#clientsettingtypeget) | **GET** /client/setting/{type} | 获取系统基本配置(缓存)  示例：/client/setting/sysconfig|

# **adminSettingCenterConfigGet**
> adminSettingCenterConfigGet()


### Example

```typescript
import {
    SettingApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SettingApi(configuration);

const { status, data } = await apiInstance.adminSettingCenterConfigGet();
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

# **adminSettingMemberconfigPut**
> adminSettingMemberconfigPut()


### Example

```typescript
import {
    SettingApi,
    Configuration,
    MemberConfigDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SettingApi(configuration);

let memberConfigDto: MemberConfigDto; // (optional)

const { status, data } = await apiInstance.adminSettingMemberconfigPut(
    memberConfigDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **memberConfigDto** | **MemberConfigDto**|  | |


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

# **adminSettingSmsAccountTestPost**
> adminSettingSmsAccountTestPost()


### Example

```typescript
import {
    SettingApi,
    Configuration,
    SmsMessageDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SettingApi(configuration);

let smsMessageDto: SmsMessageDto; // (optional)

const { status, data } = await apiInstance.adminSettingSmsAccountTestPost(
    smsMessageDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **smsMessageDto** | **SmsMessageDto**|  | |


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

# **adminSettingSysconfigPatch**
> adminSettingSysconfigPatch()


### Example

```typescript
import {
    SettingApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SettingApi(configuration);

let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.adminSettingSysconfigPatch(
    operation
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **operation** | **Array<Operation>**|  | |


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

# **adminSettingSysconfigPut**
> adminSettingSysconfigPut()


### Example

```typescript
import {
    SettingApi,
    Configuration,
    SysConfigDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SettingApi(configuration);

let sysConfigDto: SysConfigDto; // (optional)

const { status, data } = await apiInstance.adminSettingSysconfigPut(
    sysConfigDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sysConfigDto** | **SysConfigDto**|  | |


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

# **adminSettingTypeGet**
> adminSettingTypeGet()


### Example

```typescript
import {
    SettingApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SettingApi(configuration);

let type: ConfigType; // (default to undefined)

const { status, data } = await apiInstance.adminSettingTypeGet(
    type
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **type** | **ConfigType** |  | defaults to undefined|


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

# **apiSystemSettingsCenterConfigGet**
> apiSystemSettingsCenterConfigGet()


### Example

```typescript
import {
    SettingApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SettingApi(configuration);

const { status, data } = await apiInstance.apiSystemSettingsCenterConfigGet();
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

# **apiSystemSettingsMemberconfigPut**
> apiSystemSettingsMemberconfigPut()


### Example

```typescript
import {
    SettingApi,
    Configuration,
    MemberConfigDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SettingApi(configuration);

let memberConfigDto: MemberConfigDto; // (optional)

const { status, data } = await apiInstance.apiSystemSettingsMemberconfigPut(
    memberConfigDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **memberConfigDto** | **MemberConfigDto**|  | |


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

# **apiSystemSettingsSmsAccountTestPost**
> apiSystemSettingsSmsAccountTestPost()


### Example

```typescript
import {
    SettingApi,
    Configuration,
    SmsMessageDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SettingApi(configuration);

let smsMessageDto: SmsMessageDto; // (optional)

const { status, data } = await apiInstance.apiSystemSettingsSmsAccountTestPost(
    smsMessageDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **smsMessageDto** | **SmsMessageDto**|  | |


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

# **apiSystemSettingsSysconfigPatch**
> apiSystemSettingsSysconfigPatch()


### Example

```typescript
import {
    SettingApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SettingApi(configuration);

let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.apiSystemSettingsSysconfigPatch(
    operation
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **operation** | **Array<Operation>**|  | |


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

# **apiSystemSettingsSysconfigPut**
> apiSystemSettingsSysconfigPut()


### Example

```typescript
import {
    SettingApi,
    Configuration,
    SysConfigDto
} from './api';

const configuration = new Configuration();
const apiInstance = new SettingApi(configuration);

let sysConfigDto: SysConfigDto; // (optional)

const { status, data } = await apiInstance.apiSystemSettingsSysconfigPut(
    sysConfigDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **sysConfigDto** | **SysConfigDto**|  | |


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

# **apiSystemSettingsTypeGet**
> apiSystemSettingsTypeGet()


### Example

```typescript
import {
    SettingApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SettingApi(configuration);

let type: ConfigType; // (default to undefined)

const { status, data } = await apiInstance.apiSystemSettingsTypeGet(
    type
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **type** | **ConfigType** |  | defaults to undefined|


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

# **clientSettingTypeGet**
> clientSettingTypeGet()


### Example

```typescript
import {
    SettingApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new SettingApi(configuration);

let type: ConfigType; // (default to undefined)

const { status, data } = await apiInstance.clientSettingTypeGet(
    type
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **type** | **ConfigType** |  | defaults to undefined|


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

