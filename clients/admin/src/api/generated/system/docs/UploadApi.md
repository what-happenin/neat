# UploadApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiSystemUploadsDelete**](#apisystemuploadsdelete) | **DELETE** /api/system/uploads | 删除文件|
|[**apiSystemUploadsOssCallbackPost**](#apisystemuploadsosscallbackpost) | **POST** /api/system/uploads/oss/callback | 上传完成回调|
|[**apiSystemUploadsOssPolicyGet**](#apisystemuploadsosspolicyget) | **GET** /api/system/uploads/oss/policy | 获取OSS上传签名 (Policy)|
|[**apiSystemUploadsPost**](#apisystemuploadspost) | **POST** /api/system/uploads | 文件上传|
|[**apiSystemUploadsRemoteGet**](#apisystemuploadsremoteget) | **GET** /api/system/uploads/remote | 加载远程图片返回Base64|
|[**uploadDelete**](#uploaddelete) | **DELETE** /Upload | 删除文件|
|[**uploadOssCallbackPost**](#uploadosscallbackpost) | **POST** /Upload/oss/callback | 上传完成回调|
|[**uploadOssPolicyGet**](#uploadosspolicyget) | **GET** /Upload/oss/policy | 获取OSS上传签名 (Policy)|
|[**uploadPost**](#uploadpost) | **POST** /Upload | 文件上传|
|[**uploadRemoteGet**](#uploadremoteget) | **GET** /Upload/remote | 加载远程图片返回Base64|

# **apiSystemUploadsDelete**
> apiSystemUploadsDelete()


### Example

```typescript
import {
    UploadApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new UploadApi(configuration);

let fileUri: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemUploadsDelete(
    fileUri
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **fileUri** | [**string**] |  | (optional) defaults to undefined|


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

# **apiSystemUploadsOssCallbackPost**
> apiSystemUploadsOssCallbackPost()


### Example

```typescript
import {
    UploadApi,
    Configuration,
    OssCallbackDto
} from './api';

const configuration = new Configuration();
const apiInstance = new UploadApi(configuration);

let ossCallbackDto: OssCallbackDto; //回调参数 (optional)

const { status, data } = await apiInstance.apiSystemUploadsOssCallbackPost(
    ossCallbackDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **ossCallbackDto** | **OssCallbackDto**| 回调参数 | |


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

# **apiSystemUploadsOssPolicyGet**
> apiSystemUploadsOssPolicyGet()


### Example

```typescript
import {
    UploadApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new UploadApi(configuration);

let fileName: string; //文件名 (用于生成后缀) (optional) (default to undefined)
let dirType: string; //目录类型 (e.g. upload, avatar, document) (optional) (default to 'upload')

const { status, data } = await apiInstance.apiSystemUploadsOssPolicyGet(
    fileName,
    dirType
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **fileName** | [**string**] | 文件名 (用于生成后缀) | (optional) defaults to undefined|
| **dirType** | [**string**] | 目录类型 (e.g. upload, avatar, document) | (optional) defaults to 'upload'|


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

# **apiSystemUploadsPost**
> apiSystemUploadsPost()


### Example

```typescript
import {
    UploadApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new UploadApi(configuration);

let water: number; // (optional) (default to undefined)
let thumb: number; // (optional) (default to undefined)
let tWidth: number; // (optional) (default to undefined)
let tHeight: number; // (optional) (default to undefined)
let formCollection: Array<StringStringValuesKeyValuePair>; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemUploadsPost(
    water,
    thumb,
    tWidth,
    tHeight,
    formCollection
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **water** | [**number**] |  | (optional) defaults to undefined|
| **thumb** | [**number**] |  | (optional) defaults to undefined|
| **tWidth** | [**number**] |  | (optional) defaults to undefined|
| **tHeight** | [**number**] |  | (optional) defaults to undefined|
| **formCollection** | **Array&lt;StringStringValuesKeyValuePair&gt;** |  | (optional) defaults to undefined|


### Return type

void (empty response body)

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: multipart/form-data
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **apiSystemUploadsRemoteGet**
> apiSystemUploadsRemoteGet()


### Example

```typescript
import {
    UploadApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new UploadApi(configuration);

let uri: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemUploadsRemoteGet(
    uri
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **uri** | [**string**] |  | (optional) defaults to undefined|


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

# **uploadDelete**
> uploadDelete()


### Example

```typescript
import {
    UploadApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new UploadApi(configuration);

let fileUri: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.uploadDelete(
    fileUri
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **fileUri** | [**string**] |  | (optional) defaults to undefined|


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

# **uploadOssCallbackPost**
> uploadOssCallbackPost()


### Example

```typescript
import {
    UploadApi,
    Configuration,
    OssCallbackDto
} from './api';

const configuration = new Configuration();
const apiInstance = new UploadApi(configuration);

let ossCallbackDto: OssCallbackDto; //回调参数 (optional)

const { status, data } = await apiInstance.uploadOssCallbackPost(
    ossCallbackDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **ossCallbackDto** | **OssCallbackDto**| 回调参数 | |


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

# **uploadOssPolicyGet**
> uploadOssPolicyGet()


### Example

```typescript
import {
    UploadApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new UploadApi(configuration);

let fileName: string; //文件名 (用于生成后缀) (optional) (default to undefined)
let dirType: string; //目录类型 (e.g. upload, avatar, document) (optional) (default to 'upload')

const { status, data } = await apiInstance.uploadOssPolicyGet(
    fileName,
    dirType
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **fileName** | [**string**] | 文件名 (用于生成后缀) | (optional) defaults to undefined|
| **dirType** | [**string**] | 目录类型 (e.g. upload, avatar, document) | (optional) defaults to 'upload'|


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

# **uploadPost**
> uploadPost()


### Example

```typescript
import {
    UploadApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new UploadApi(configuration);

let water: number; // (optional) (default to undefined)
let thumb: number; // (optional) (default to undefined)
let tWidth: number; // (optional) (default to undefined)
let tHeight: number; // (optional) (default to undefined)
let formCollection: Array<StringStringValuesKeyValuePair>; // (optional) (default to undefined)

const { status, data } = await apiInstance.uploadPost(
    water,
    thumb,
    tWidth,
    tHeight,
    formCollection
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **water** | [**number**] |  | (optional) defaults to undefined|
| **thumb** | [**number**] |  | (optional) defaults to undefined|
| **tWidth** | [**number**] |  | (optional) defaults to undefined|
| **tHeight** | [**number**] |  | (optional) defaults to undefined|
| **formCollection** | **Array&lt;StringStringValuesKeyValuePair&gt;** |  | (optional) defaults to undefined|


### Return type

void (empty response body)

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: multipart/form-data
 - **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **uploadRemoteGet**
> uploadRemoteGet()


### Example

```typescript
import {
    UploadApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new UploadApi(configuration);

let uri: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.uploadRemoteGet(
    uri
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **uri** | [**string**] |  | (optional) defaults to undefined|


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

