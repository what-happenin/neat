# ManagerApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**accountManagerForgotPasswordPost**](#accountmanagerforgotpasswordpost) | **POST** /account/manager/forgot-password | 通过邮箱发起找回密码（直接提示邮箱是否存在，使用模板发送）  示例：POST /account/manager/forgot-password|
|[**accountManagerInfoGet**](#accountmanagerinfoget) | **GET** /account/manager/info | 获取当前管理员信息  示例：/account/manager/info|
|[**accountManagerPasswordPut**](#accountmanagerpasswordput) | **PUT** /account/manager/password | 当前管理员修改密码  示例：/account/manager/password|
|[**accountManagerRegisterPost**](#accountmanagerregisterpost) | **POST** /account/manager/register | 管理员注册（当前阶段仅注册教师角色）  示例：POST /account/manager/register  Body: { \&quot;userName\&quot;:\&quot;teacher01\&quot;, \&quot;password\&quot;:\&quot;P@ssw0rd!\&quot; }|
|[**accountManagerResetPasswordPut**](#accountmanagerresetpasswordput) | **PUT** /account/manager/reset-password | 通过邮箱Token重置密码  示例：PUT /account/manager/reset-password|
|[**adminManagerBatchDelete**](#adminmanagerbatchdelete) | **DELETE** /admin/manager/batch | 批量删除记录(级联数据)  示例：/admin/manager?ids&#x3D;1&amp;ids&#x3D;2|
|[**adminManagerExportGet**](#adminmanagerexportget) | **GET** /admin/manager/export | 导出管理员列表|
|[**adminManagerGet**](#adminmanagerget) | **GET** /admin/manager | 获取分页列表  示例：/admin/manager?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**adminManagerIdDelete**](#adminmanageriddelete) | **DELETE** /admin/manager/{id} | 删除一条记录  示例：/admin/manager/1|
|[**adminManagerIdGet**](#adminmanageridget) | **GET** /admin/manager/{id} | 根据ID获取数据  示例：/admin/manager/1|
|[**adminManagerIdPatch**](#adminmanageridpatch) | **PATCH** /admin/manager/{id} | 局部更新一条记录  示例：/admin/manager/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**adminManagerIdPut**](#adminmanageridput) | **PUT** /admin/manager/{id} | 修改一条记录  示例：/admin/manager/1|
|[**adminManagerIdUnlockPost**](#adminmanageridunlockpost) | **POST** /admin/manager/{id}/unlock | 解锁账号|
|[**adminManagerImportPost**](#adminmanagerimportpost) | **POST** /admin/manager/import | 导入管理员数据|
|[**adminManagerImportTemplateGet**](#adminmanagerimporttemplateget) | **GET** /admin/manager/import/template | 下载导入模板|
|[**adminManagerPost**](#adminmanagerpost) | **POST** /admin/manager | 添加一条记录  示例：/admin/manager|
|[**adminManagerStatusBatchPatch**](#adminmanagerstatusbatchpatch) | **PATCH** /admin/manager/status/batch | 批量更新状态  示例：PATCH /admin/manager/status/batch  Body: { \&quot;ids\&quot;: [1, 2], \&quot;status\&quot;: 1 }|
|[**apiSystemManagersBatchDelete**](#apisystemmanagersbatchdelete) | **DELETE** /api/system/managers/batch | 批量删除记录(级联数据)  示例：/admin/manager?ids&#x3D;1&amp;ids&#x3D;2|
|[**apiSystemManagersExportGet**](#apisystemmanagersexportget) | **GET** /api/system/managers/export | 导出管理员列表|
|[**apiSystemManagersGet**](#apisystemmanagersget) | **GET** /api/system/managers | 获取分页列表  示例：/admin/manager?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**apiSystemManagersIdDelete**](#apisystemmanagersiddelete) | **DELETE** /api/system/managers/{id} | 删除一条记录  示例：/admin/manager/1|
|[**apiSystemManagersIdGet**](#apisystemmanagersidget) | **GET** /api/system/managers/{id} | 根据ID获取数据  示例：/admin/manager/1|
|[**apiSystemManagersIdPatch**](#apisystemmanagersidpatch) | **PATCH** /api/system/managers/{id} | 局部更新一条记录  示例：/admin/manager/1  Body：[{\&quot;op\&quot;:\&quot;replace\&quot;,\&quot;path\&quot;:\&quot;/title\&quot;,\&quot;value\&quot;:\&quot;new title\&quot;}]|
|[**apiSystemManagersIdPut**](#apisystemmanagersidput) | **PUT** /api/system/managers/{id} | 修改一条记录  示例：/admin/manager/1|
|[**apiSystemManagersIdUnlockPost**](#apisystemmanagersidunlockpost) | **POST** /api/system/managers/{id}/unlock | 解锁账号|
|[**apiSystemManagersImportPost**](#apisystemmanagersimportpost) | **POST** /api/system/managers/import | 导入管理员数据|
|[**apiSystemManagersImportTemplateGet**](#apisystemmanagersimporttemplateget) | **GET** /api/system/managers/import/template | 下载导入模板|
|[**apiSystemManagersPost**](#apisystemmanagerspost) | **POST** /api/system/managers | 添加一条记录  示例：/admin/manager|
|[**apiSystemManagersStatusBatchPatch**](#apisystemmanagersstatusbatchpatch) | **PATCH** /api/system/managers/status/batch | 批量更新状态  示例：PATCH /admin/manager/status/batch  Body: { \&quot;ids\&quot;: [1, 2], \&quot;status\&quot;: 1 }|

# **accountManagerForgotPasswordPost**
> accountManagerForgotPasswordPost()


### Example

```typescript
import {
    ManagerApi,
    Configuration,
    ForgotPasswordDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let forgotPasswordDto: ForgotPasswordDto; // (optional)

const { status, data } = await apiInstance.accountManagerForgotPasswordPost(
    forgotPasswordDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **forgotPasswordDto** | **ForgotPasswordDto**|  | |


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

# **accountManagerInfoGet**
> accountManagerInfoGet()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.accountManagerInfoGet(
    siteId,
    keyword,
    status,
    orderBy,
    fields,
    format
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

# **accountManagerPasswordPut**
> accountManagerPasswordPut()


### Example

```typescript
import {
    ManagerApi,
    Configuration,
    PasswordDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let passwordDto: PasswordDto; // (optional)

const { status, data } = await apiInstance.accountManagerPasswordPut(
    passwordDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **passwordDto** | **PasswordDto**|  | |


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

# **accountManagerRegisterPost**
> accountManagerRegisterPost()


### Example

```typescript
import {
    ManagerApi,
    Configuration,
    ManagerRegisterDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let managerRegisterDto: ManagerRegisterDto; // (optional)

const { status, data } = await apiInstance.accountManagerRegisterPost(
    managerRegisterDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managerRegisterDto** | **ManagerRegisterDto**|  | |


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

# **accountManagerResetPasswordPut**
> accountManagerResetPasswordPut()


### Example

```typescript
import {
    ManagerApi,
    Configuration,
    ResetPasswordByEmailDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let resetPasswordByEmailDto: ResetPasswordByEmailDto; // (optional)

const { status, data } = await apiInstance.accountManagerResetPasswordPut(
    resetPasswordByEmailDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **resetPasswordByEmailDto** | **ResetPasswordByEmailDto**|  | |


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

# **adminManagerBatchDelete**
> adminManagerBatchDelete()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let ids: Array<number>; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminManagerBatchDelete(
    ids
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **ids** | **Array&lt;number&gt;** |  | (optional) defaults to undefined|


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

# **adminManagerExportGet**
> adminManagerExportGet()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let roleId: number; // (optional) (default to undefined)
let orgId: number; // (optional) (default to undefined)
let createTimeStart: string; // (optional) (default to undefined)
let createTimeEnd: string; // (optional) (default to undefined)
let loginTimeStart: string; // (optional) (default to undefined)
let loginTimeEnd: string; // (optional) (default to undefined)
let isLocked: boolean; // (optional) (default to undefined)
let limit: number; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminManagerExportGet(
    roleId,
    orgId,
    createTimeStart,
    createTimeEnd,
    loginTimeStart,
    loginTimeEnd,
    isLocked,
    limit,
    siteId,
    keyword,
    status,
    orderBy,
    fields,
    format
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **roleId** | [**number**] |  | (optional) defaults to undefined|
| **orgId** | [**number**] |  | (optional) defaults to undefined|
| **createTimeStart** | [**string**] |  | (optional) defaults to undefined|
| **createTimeEnd** | [**string**] |  | (optional) defaults to undefined|
| **loginTimeStart** | [**string**] |  | (optional) defaults to undefined|
| **loginTimeEnd** | [**string**] |  | (optional) defaults to undefined|
| **isLocked** | [**boolean**] |  | (optional) defaults to undefined|
| **limit** | [**number**] |  | (optional) defaults to undefined|
| **siteId** | [**number**] |  | (optional) defaults to undefined|
| **keyword** | [**string**] |  | (optional) defaults to undefined|
| **status** | [**number**] |  | (optional) defaults to undefined|
| **orderBy** | [**string**] |  | (optional) defaults to undefined|
| **fields** | [**string**] |  | (optional) defaults to undefined|
| **format** | [**string**] |  | (optional) defaults to undefined|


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

# **adminManagerGet**
> adminManagerGet()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let roleId: number; // (optional) (default to undefined)
let orgId: number; // (optional) (default to undefined)
let createTimeStart: string; // (optional) (default to undefined)
let createTimeEnd: string; // (optional) (default to undefined)
let loginTimeStart: string; // (optional) (default to undefined)
let loginTimeEnd: string; // (optional) (default to undefined)
let isLocked: boolean; // (optional) (default to undefined)
let limit: number; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminManagerGet(
    roleId,
    orgId,
    createTimeStart,
    createTimeEnd,
    loginTimeStart,
    loginTimeEnd,
    isLocked,
    limit,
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
| **roleId** | [**number**] |  | (optional) defaults to undefined|
| **orgId** | [**number**] |  | (optional) defaults to undefined|
| **createTimeStart** | [**string**] |  | (optional) defaults to undefined|
| **createTimeEnd** | [**string**] |  | (optional) defaults to undefined|
| **loginTimeStart** | [**string**] |  | (optional) defaults to undefined|
| **loginTimeEnd** | [**string**] |  | (optional) defaults to undefined|
| **isLocked** | [**boolean**] |  | (optional) defaults to undefined|
| **limit** | [**number**] |  | (optional) defaults to undefined|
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

# **adminManagerIdDelete**
> adminManagerIdDelete()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.adminManagerIdDelete(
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

# **adminManagerIdGet**
> adminManagerIdGet()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let id: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminManagerIdGet(
    id,
    siteId,
    keyword,
    status,
    orderBy,
    fields,
    format
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **id** | [**number**] |  | defaults to undefined|
| **siteId** | [**number**] |  | (optional) defaults to undefined|
| **keyword** | [**string**] |  | (optional) defaults to undefined|
| **status** | [**number**] |  | (optional) defaults to undefined|
| **orderBy** | [**string**] |  | (optional) defaults to undefined|
| **fields** | [**string**] |  | (optional) defaults to undefined|
| **format** | [**string**] |  | (optional) defaults to undefined|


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

# **adminManagerIdPatch**
> adminManagerIdPatch()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.adminManagerIdPatch(
    id,
    operation
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **operation** | **Array<Operation>**|  | |
| **id** | [**number**] |  | defaults to undefined|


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

# **adminManagerIdPut**
> adminManagerIdPut()


### Example

```typescript
import {
    ManagerApi,
    Configuration,
    ManagersEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let id: number; // (default to undefined)
let managersEditDto: ManagersEditDto; // (optional)

const { status, data } = await apiInstance.adminManagerIdPut(
    id,
    managersEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managersEditDto** | **ManagersEditDto**|  | |
| **id** | [**number**] |  | defaults to undefined|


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

# **adminManagerIdUnlockPost**
> adminManagerIdUnlockPost()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.adminManagerIdUnlockPost(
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

# **adminManagerImportPost**
> adminManagerImportPost()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let file: File; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminManagerImportPost(
    file
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **file** | [**File**] |  | (optional) defaults to undefined|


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

# **adminManagerImportTemplateGet**
> adminManagerImportTemplateGet()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let format: string; // (optional) (default to 'xlsx')

const { status, data } = await apiInstance.adminManagerImportTemplateGet(
    format
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **format** | [**string**] |  | (optional) defaults to 'xlsx'|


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

# **adminManagerPost**
> adminManagerPost()


### Example

```typescript
import {
    ManagerApi,
    Configuration,
    ManagersEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let managersEditDto: ManagersEditDto; // (optional)

const { status, data } = await apiInstance.adminManagerPost(
    managersEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managersEditDto** | **ManagersEditDto**|  | |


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

# **adminManagerStatusBatchPatch**
> adminManagerStatusBatchPatch()


### Example

```typescript
import {
    ManagerApi,
    Configuration,
    BatchStatusDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let batchStatusDto: BatchStatusDto; // (optional)

const { status, data } = await apiInstance.adminManagerStatusBatchPatch(
    batchStatusDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **batchStatusDto** | **BatchStatusDto**|  | |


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

# **apiSystemManagersBatchDelete**
> apiSystemManagersBatchDelete()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let ids: Array<number>; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemManagersBatchDelete(
    ids
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **ids** | **Array&lt;number&gt;** |  | (optional) defaults to undefined|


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

# **apiSystemManagersExportGet**
> apiSystemManagersExportGet()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let roleId: number; // (optional) (default to undefined)
let orgId: number; // (optional) (default to undefined)
let createTimeStart: string; // (optional) (default to undefined)
let createTimeEnd: string; // (optional) (default to undefined)
let loginTimeStart: string; // (optional) (default to undefined)
let loginTimeEnd: string; // (optional) (default to undefined)
let isLocked: boolean; // (optional) (default to undefined)
let limit: number; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemManagersExportGet(
    roleId,
    orgId,
    createTimeStart,
    createTimeEnd,
    loginTimeStart,
    loginTimeEnd,
    isLocked,
    limit,
    siteId,
    keyword,
    status,
    orderBy,
    fields,
    format
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **roleId** | [**number**] |  | (optional) defaults to undefined|
| **orgId** | [**number**] |  | (optional) defaults to undefined|
| **createTimeStart** | [**string**] |  | (optional) defaults to undefined|
| **createTimeEnd** | [**string**] |  | (optional) defaults to undefined|
| **loginTimeStart** | [**string**] |  | (optional) defaults to undefined|
| **loginTimeEnd** | [**string**] |  | (optional) defaults to undefined|
| **isLocked** | [**boolean**] |  | (optional) defaults to undefined|
| **limit** | [**number**] |  | (optional) defaults to undefined|
| **siteId** | [**number**] |  | (optional) defaults to undefined|
| **keyword** | [**string**] |  | (optional) defaults to undefined|
| **status** | [**number**] |  | (optional) defaults to undefined|
| **orderBy** | [**string**] |  | (optional) defaults to undefined|
| **fields** | [**string**] |  | (optional) defaults to undefined|
| **format** | [**string**] |  | (optional) defaults to undefined|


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

# **apiSystemManagersGet**
> apiSystemManagersGet()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let roleId: number; // (optional) (default to undefined)
let orgId: number; // (optional) (default to undefined)
let createTimeStart: string; // (optional) (default to undefined)
let createTimeEnd: string; // (optional) (default to undefined)
let loginTimeStart: string; // (optional) (default to undefined)
let loginTimeEnd: string; // (optional) (default to undefined)
let isLocked: boolean; // (optional) (default to undefined)
let limit: number; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemManagersGet(
    roleId,
    orgId,
    createTimeStart,
    createTimeEnd,
    loginTimeStart,
    loginTimeEnd,
    isLocked,
    limit,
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
| **roleId** | [**number**] |  | (optional) defaults to undefined|
| **orgId** | [**number**] |  | (optional) defaults to undefined|
| **createTimeStart** | [**string**] |  | (optional) defaults to undefined|
| **createTimeEnd** | [**string**] |  | (optional) defaults to undefined|
| **loginTimeStart** | [**string**] |  | (optional) defaults to undefined|
| **loginTimeEnd** | [**string**] |  | (optional) defaults to undefined|
| **isLocked** | [**boolean**] |  | (optional) defaults to undefined|
| **limit** | [**number**] |  | (optional) defaults to undefined|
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

# **apiSystemManagersIdDelete**
> apiSystemManagersIdDelete()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemManagersIdDelete(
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

# **apiSystemManagersIdGet**
> apiSystemManagersIdGet()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let id: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemManagersIdGet(
    id,
    siteId,
    keyword,
    status,
    orderBy,
    fields,
    format
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **id** | [**number**] |  | defaults to undefined|
| **siteId** | [**number**] |  | (optional) defaults to undefined|
| **keyword** | [**string**] |  | (optional) defaults to undefined|
| **status** | [**number**] |  | (optional) defaults to undefined|
| **orderBy** | [**string**] |  | (optional) defaults to undefined|
| **fields** | [**string**] |  | (optional) defaults to undefined|
| **format** | [**string**] |  | (optional) defaults to undefined|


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

# **apiSystemManagersIdPatch**
> apiSystemManagersIdPatch()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.apiSystemManagersIdPatch(
    id,
    operation
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **operation** | **Array<Operation>**|  | |
| **id** | [**number**] |  | defaults to undefined|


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

# **apiSystemManagersIdPut**
> apiSystemManagersIdPut()


### Example

```typescript
import {
    ManagerApi,
    Configuration,
    ManagersEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let id: number; // (default to undefined)
let managersEditDto: ManagersEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemManagersIdPut(
    id,
    managersEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managersEditDto** | **ManagersEditDto**|  | |
| **id** | [**number**] |  | defaults to undefined|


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

# **apiSystemManagersIdUnlockPost**
> apiSystemManagersIdUnlockPost()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemManagersIdUnlockPost(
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

# **apiSystemManagersImportPost**
> apiSystemManagersImportPost()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let file: File; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemManagersImportPost(
    file
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **file** | [**File**] |  | (optional) defaults to undefined|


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

# **apiSystemManagersImportTemplateGet**
> apiSystemManagersImportTemplateGet()


### Example

```typescript
import {
    ManagerApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let format: string; // (optional) (default to 'xlsx')

const { status, data } = await apiInstance.apiSystemManagersImportTemplateGet(
    format
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **format** | [**string**] |  | (optional) defaults to 'xlsx'|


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

# **apiSystemManagersPost**
> apiSystemManagersPost()


### Example

```typescript
import {
    ManagerApi,
    Configuration,
    ManagersEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let managersEditDto: ManagersEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemManagersPost(
    managersEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managersEditDto** | **ManagersEditDto**|  | |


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

# **apiSystemManagersStatusBatchPatch**
> apiSystemManagersStatusBatchPatch()


### Example

```typescript
import {
    ManagerApi,
    Configuration,
    BatchStatusDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerApi(configuration);

let batchStatusDto: BatchStatusDto; // (optional)

const { status, data } = await apiInstance.apiSystemManagersStatusBatchPatch(
    batchStatusDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **batchStatusDto** | **BatchStatusDto**|  | |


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

