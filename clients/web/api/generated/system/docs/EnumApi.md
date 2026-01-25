# EnumApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiCommonEnumsBatchGet**](#apicommonenumsbatchget) | **GET** /api/common/enums/batch | 批量获取枚举|
|[**apiCommonEnumsNameGet**](#apicommonenumsnameget) | **GET** /api/common/enums/{name} | 获取单个枚举列表|
|[**apiSystemEnumsBatchGet**](#apisystemenumsbatchget) | **GET** /api/system/enums/batch | 批量获取枚举|
|[**apiSystemEnumsNameGet**](#apisystemenumsnameget) | **GET** /api/system/enums/{name} | 获取单个枚举列表|

# **apiCommonEnumsBatchGet**
> apiCommonEnumsBatchGet()


### Example

```typescript
import {
    EnumApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new EnumApi(configuration);

let names: string; //逗号分隔的枚举名称 (optional) (default to undefined)

const { status, data } = await apiInstance.apiCommonEnumsBatchGet(
    names
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **names** | [**string**] | 逗号分隔的枚举名称 | (optional) defaults to undefined|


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

# **apiCommonEnumsNameGet**
> apiCommonEnumsNameGet()


### Example

```typescript
import {
    EnumApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new EnumApi(configuration);

let name: string; //枚举名称 (e.g. QuestionType) (default to undefined)

const { status, data } = await apiInstance.apiCommonEnumsNameGet(
    name
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **name** | [**string**] | 枚举名称 (e.g. QuestionType) | defaults to undefined|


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

# **apiSystemEnumsBatchGet**
> apiSystemEnumsBatchGet()


### Example

```typescript
import {
    EnumApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new EnumApi(configuration);

let names: string; //逗号分隔的枚举名称 (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemEnumsBatchGet(
    names
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **names** | [**string**] | 逗号分隔的枚举名称 | (optional) defaults to undefined|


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

# **apiSystemEnumsNameGet**
> apiSystemEnumsNameGet()


### Example

```typescript
import {
    EnumApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new EnumApi(configuration);

let name: string; //枚举名称 (e.g. QuestionType) (default to undefined)

const { status, data } = await apiInstance.apiSystemEnumsNameGet(
    name
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **name** | [**string**] | 枚举名称 (e.g. QuestionType) | defaults to undefined|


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

