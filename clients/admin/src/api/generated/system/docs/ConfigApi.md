# ConfigApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiConfigEmailGet**](#apiconfigemailget) | **GET** /api/config/email | 获取邮件配置|
|[**apiConfigEmailPost**](#apiconfigemailpost) | **POST** /api/config/email | 保存邮件配置|
|[**apiConfigMemberGet**](#apiconfigmemberget) | **GET** /api/config/member | 获取会员配置|
|[**apiConfigMemberPost**](#apiconfigmemberpost) | **POST** /api/config/member | 保存会员配置|
|[**apiConfigSiteBaseGet**](#apiconfigsitebaseget) | **GET** /api/config/site-base | 获取基础站点配置|
|[**apiConfigSiteBasePost**](#apiconfigsitebasepost) | **POST** /api/config/site-base | 保存基础站点配置|
|[**apiConfigSmsGet**](#apiconfigsmsget) | **GET** /api/config/sms | 获取短信配置|
|[**apiConfigSmsPost**](#apiconfigsmspost) | **POST** /api/config/sms | 保存短信配置|
|[**apiConfigStorageGet**](#apiconfigstorageget) | **GET** /api/config/storage | 获取存储配置|
|[**apiConfigStoragePost**](#apiconfigstoragepost) | **POST** /api/config/storage | 保存存储配置|

# **apiConfigEmailGet**
> apiConfigEmailGet()


### Example

```typescript
import {
    ConfigApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ConfigApi(configuration);

const { status, data } = await apiInstance.apiConfigEmailGet();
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

# **apiConfigEmailPost**
> apiConfigEmailPost()


### Example

```typescript
import {
    ConfigApi,
    Configuration,
    EmailConfig
} from './api';

const configuration = new Configuration();
const apiInstance = new ConfigApi(configuration);

let emailConfig: EmailConfig; // (optional)

const { status, data } = await apiInstance.apiConfigEmailPost(
    emailConfig
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **emailConfig** | **EmailConfig**|  | |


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

# **apiConfigMemberGet**
> apiConfigMemberGet()


### Example

```typescript
import {
    ConfigApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ConfigApi(configuration);

const { status, data } = await apiInstance.apiConfigMemberGet();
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

# **apiConfigMemberPost**
> apiConfigMemberPost()


### Example

```typescript
import {
    ConfigApi,
    Configuration,
    MemberConfig
} from './api';

const configuration = new Configuration();
const apiInstance = new ConfigApi(configuration);

let memberConfig: MemberConfig; // (optional)

const { status, data } = await apiInstance.apiConfigMemberPost(
    memberConfig
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **memberConfig** | **MemberConfig**|  | |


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

# **apiConfigSiteBaseGet**
> apiConfigSiteBaseGet()


### Example

```typescript
import {
    ConfigApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ConfigApi(configuration);

const { status, data } = await apiInstance.apiConfigSiteBaseGet();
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

# **apiConfigSiteBasePost**
> apiConfigSiteBasePost()


### Example

```typescript
import {
    ConfigApi,
    Configuration,
    SiteBaseConfig
} from './api';

const configuration = new Configuration();
const apiInstance = new ConfigApi(configuration);

let siteBaseConfig: SiteBaseConfig; // (optional)

const { status, data } = await apiInstance.apiConfigSiteBasePost(
    siteBaseConfig
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **siteBaseConfig** | **SiteBaseConfig**|  | |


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

# **apiConfigSmsGet**
> apiConfigSmsGet()


### Example

```typescript
import {
    ConfigApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ConfigApi(configuration);

const { status, data } = await apiInstance.apiConfigSmsGet();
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

# **apiConfigSmsPost**
> apiConfigSmsPost()


### Example

```typescript
import {
    ConfigApi,
    Configuration,
    SmsConfig
} from './api';

const configuration = new Configuration();
const apiInstance = new ConfigApi(configuration);

let smsConfig: SmsConfig; // (optional)

const { status, data } = await apiInstance.apiConfigSmsPost(
    smsConfig
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **smsConfig** | **SmsConfig**|  | |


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

# **apiConfigStorageGet**
> apiConfigStorageGet()


### Example

```typescript
import {
    ConfigApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ConfigApi(configuration);

const { status, data } = await apiInstance.apiConfigStorageGet();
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

# **apiConfigStoragePost**
> apiConfigStoragePost()


### Example

```typescript
import {
    ConfigApi,
    Configuration,
    StorageConfig
} from './api';

const configuration = new Configuration();
const apiInstance = new ConfigApi(configuration);

let storageConfig: StorageConfig; // (optional)

const { status, data } = await apiInstance.apiConfigStoragePost(
    storageConfig
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **storageConfig** | **StorageConfig**|  | |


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

