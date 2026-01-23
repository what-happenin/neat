# FileAssetApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**apiSystemFileAssetsDelete**](#apisystemfileassetsdelete) | **DELETE** /api/system/file-assets | |
|[**apiSystemFileAssetsGet**](#apisystemfileassetsget) | **GET** /api/system/file-assets | |
|[**apiSystemFileAssetsIdDelete**](#apisystemfileassetsiddelete) | **DELETE** /api/system/file-assets/{id} | |
|[**apiSystemFileAssetsIdGet**](#apisystemfileassetsidget) | **GET** /api/system/file-assets/{id} | |
|[**apiSystemFileAssetsPost**](#apisystemfileassetspost) | **POST** /api/system/file-assets | 创建文件资产记录|
|[**systemFileAssetsDelete**](#systemfileassetsdelete) | **DELETE** /system/file-assets | |
|[**systemFileAssetsGet**](#systemfileassetsget) | **GET** /system/file-assets | |
|[**systemFileAssetsIdDelete**](#systemfileassetsiddelete) | **DELETE** /system/file-assets/{id} | |
|[**systemFileAssetsIdGet**](#systemfileassetsidget) | **GET** /system/file-assets/{id} | |
|[**systemFileAssetsPost**](#systemfileassetspost) | **POST** /system/file-assets | 创建文件资产记录|

# **apiSystemFileAssetsDelete**
> apiSystemFileAssetsDelete()


### Example

```typescript
import {
    FileAssetApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new FileAssetApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemFileAssetsDelete(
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

# **apiSystemFileAssetsGet**
> apiSystemFileAssetsGet()


### Example

```typescript
import {
    FileAssetApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new FileAssetApi(configuration);

let storageProvider: string; // (optional) (default to undefined)
let sha256: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemFileAssetsGet(
    storageProvider,
    sha256,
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
| **storageProvider** | [**string**] |  | (optional) defaults to undefined|
| **sha256** | [**string**] |  | (optional) defaults to undefined|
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

# **apiSystemFileAssetsIdDelete**
> apiSystemFileAssetsIdDelete()


### Example

```typescript
import {
    FileAssetApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new FileAssetApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemFileAssetsIdDelete(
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

# **apiSystemFileAssetsIdGet**
> apiSystemFileAssetsIdGet()


### Example

```typescript
import {
    FileAssetApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new FileAssetApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemFileAssetsIdGet(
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

# **apiSystemFileAssetsPost**
> FileAssetDto apiSystemFileAssetsPost()


### Example

```typescript
import {
    FileAssetApi,
    Configuration,
    CreateFileAssetDto
} from './api';

const configuration = new Configuration();
const apiInstance = new FileAssetApi(configuration);

let createFileAssetDto: CreateFileAssetDto; // (optional)

const { status, data } = await apiInstance.apiSystemFileAssetsPost(
    createFileAssetDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **createFileAssetDto** | **CreateFileAssetDto**|  | |


### Return type

**FileAssetDto**

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: application/json-patch+json, application/json, text/json, application/*+json, application/xml, text/xml, application/*+xml
 - **Accept**: text/plain, application/json, text/json, application/xml, text/xml


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **systemFileAssetsDelete**
> systemFileAssetsDelete()


### Example

```typescript
import {
    FileAssetApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new FileAssetApi(configuration);

let ids: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.systemFileAssetsDelete(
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

# **systemFileAssetsGet**
> systemFileAssetsGet()


### Example

```typescript
import {
    FileAssetApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new FileAssetApi(configuration);

let storageProvider: string; // (optional) (default to undefined)
let sha256: string; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.systemFileAssetsGet(
    storageProvider,
    sha256,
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
| **storageProvider** | [**string**] |  | (optional) defaults to undefined|
| **sha256** | [**string**] |  | (optional) defaults to undefined|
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

# **systemFileAssetsIdDelete**
> systemFileAssetsIdDelete()


### Example

```typescript
import {
    FileAssetApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new FileAssetApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.systemFileAssetsIdDelete(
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

# **systemFileAssetsIdGet**
> systemFileAssetsIdGet()


### Example

```typescript
import {
    FileAssetApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new FileAssetApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.systemFileAssetsIdGet(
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

# **systemFileAssetsPost**
> FileAssetDto systemFileAssetsPost()


### Example

```typescript
import {
    FileAssetApi,
    Configuration,
    CreateFileAssetDto
} from './api';

const configuration = new Configuration();
const apiInstance = new FileAssetApi(configuration);

let createFileAssetDto: CreateFileAssetDto; // (optional)

const { status, data } = await apiInstance.systemFileAssetsPost(
    createFileAssetDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **createFileAssetDto** | **CreateFileAssetDto**|  | |


### Return type

**FileAssetDto**

### Authorization

[Bearer](../README.md#Bearer)

### HTTP request headers

 - **Content-Type**: application/json-patch+json, application/json, text/json, application/*+json, application/xml, text/xml, application/*+xml
 - **Accept**: text/plain, application/json, text/json, application/xml, text/xml


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
|**200** | Success |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

