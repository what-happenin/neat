# CodeGenApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiDevCodeGenEntitiesGet**](#apidevcodegenentitiesget) | **GET** /api/dev/CodeGen/entities | 获取所有实体列表|
|[**apiDevCodeGenGeneratePost**](#apidevcodegengeneratepost) | **POST** /api/dev/CodeGen/generate | 执行代码生成|
|[**apiDevCodeGenPreviewPost**](#apidevcodegenpreviewpost) | **POST** /api/dev/CodeGen/preview | 预览代码生成|

# **apiDevCodeGenEntitiesGet**
> apiDevCodeGenEntitiesGet()


### Example

```typescript
import {
    CodeGenApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new CodeGenApi(configuration);

const { status, data } = await apiInstance.apiDevCodeGenEntitiesGet();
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

# **apiDevCodeGenGeneratePost**
> apiDevCodeGenGeneratePost()


### Example

```typescript
import {
    CodeGenApi,
    Configuration,
    CodeGenConfigDto
} from './api';

const configuration = new Configuration();
const apiInstance = new CodeGenApi(configuration);

let codeGenConfigDto: CodeGenConfigDto; // (optional)

const { status, data } = await apiInstance.apiDevCodeGenGeneratePost(
    codeGenConfigDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **codeGenConfigDto** | **CodeGenConfigDto**|  | |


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

# **apiDevCodeGenPreviewPost**
> apiDevCodeGenPreviewPost()


### Example

```typescript
import {
    CodeGenApi,
    Configuration,
    CodeGenConfigDto
} from './api';

const configuration = new Configuration();
const apiInstance = new CodeGenApi(configuration);

let codeGenConfigDto: CodeGenConfigDto; // (optional)

const { status, data } = await apiInstance.apiDevCodeGenPreviewPost(
    codeGenConfigDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **codeGenConfigDto** | **CodeGenConfigDto**|  | |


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

