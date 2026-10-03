# ManagerRoleApi

All URIs are relative to *http://localhost*

|Method | HTTP request | Description|
|------------- | ------------- | -------------|
|[**adminManagerRoleBatchDelete**](#adminmanagerrolebatchdelete) | **DELETE** /admin/manager/role/batch | 批量删除记录  示例：/admin/manager/role?ids&#x3D;1,2,3|
|[**adminManagerRoleGet**](#adminmanagerroleget) | **GET** /admin/manager/role | 获取分页列表  示例：/admin/manager/role?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**adminManagerRoleIdAuthorizeGet**](#adminmanagerroleidauthorizeget) | **GET** /admin/manager/role/{id}/authorize | 获取角色授权信息 (DataScope + Menu Permissions)|
|[**adminManagerRoleIdAuthorizePut**](#adminmanagerroleidauthorizeput) | **PUT** /admin/manager/role/{id}/authorize | 保存角色授权信息|
|[**adminManagerRoleIdDelete**](#adminmanagerroleiddelete) | **DELETE** /admin/manager/role/{id} | 删除一条记录  示例：/admin/manager/role/1|
|[**adminManagerRoleIdGet**](#adminmanagerroleidget) | **GET** /admin/manager/role/{id} | 根据ID获取数据  示例：/admin/manager/role/1|
|[**adminManagerRoleIdPatch**](#adminmanagerroleidpatch) | **PATCH** /admin/manager/role/{id} | 局部更新|
|[**adminManagerRoleIdPut**](#adminmanagerroleidput) | **PUT** /admin/manager/role/{id} | 修改一条记录  示例：/admin/manager/role/1|
|[**adminManagerRoleMenuTreeGet**](#adminmanagerrolemenutreeget) | **GET** /admin/manager/role/menu-tree | 根据ID获取数据  示例：/admin/manager/role/menu|
|[**adminManagerRolePost**](#adminmanagerrolepost) | **POST** /admin/manager/role | 添加一条记录  示例：/admin/manager/role|
|[**adminManagerRoleViewTopGet**](#adminmanagerroleviewtopget) | **GET** /admin/manager/role/view/{top} | 获取指定数量列表  示例：/admin/manager/role/view/10|
|[**apiManagerRoleBatchDelete**](#apimanagerrolebatchdelete) | **DELETE** /api/manager/role/batch | 批量删除记录  示例：/admin/manager/role?ids&#x3D;1,2,3|
|[**apiManagerRoleGet**](#apimanagerroleget) | **GET** /api/manager/role | 获取分页列表  示例：/admin/manager/role?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**apiManagerRoleIdAuthorizeGet**](#apimanagerroleidauthorizeget) | **GET** /api/manager/role/{id}/authorize | 获取角色授权信息 (DataScope + Menu Permissions)|
|[**apiManagerRoleIdAuthorizePut**](#apimanagerroleidauthorizeput) | **PUT** /api/manager/role/{id}/authorize | 保存角色授权信息|
|[**apiManagerRoleIdDelete**](#apimanagerroleiddelete) | **DELETE** /api/manager/role/{id} | 删除一条记录  示例：/admin/manager/role/1|
|[**apiManagerRoleIdGet**](#apimanagerroleidget) | **GET** /api/manager/role/{id} | 根据ID获取数据  示例：/admin/manager/role/1|
|[**apiManagerRoleIdPatch**](#apimanagerroleidpatch) | **PATCH** /api/manager/role/{id} | 局部更新|
|[**apiManagerRoleIdPut**](#apimanagerroleidput) | **PUT** /api/manager/role/{id} | 修改一条记录  示例：/admin/manager/role/1|
|[**apiManagerRoleMenuTreeGet**](#apimanagerrolemenutreeget) | **GET** /api/manager/role/menu-tree | 根据ID获取数据  示例：/admin/manager/role/menu|
|[**apiManagerRolePost**](#apimanagerrolepost) | **POST** /api/manager/role | 添加一条记录  示例：/admin/manager/role|
|[**apiManagerRoleViewTopGet**](#apimanagerroleviewtopget) | **GET** /api/manager/role/view/{top} | 获取指定数量列表  示例：/admin/manager/role/view/10|
|[**apiSystemManagerRolesBatchDelete**](#apisystemmanagerrolesbatchdelete) | **DELETE** /api/system/manager-roles/batch | 批量删除记录  示例：/admin/manager/role?ids&#x3D;1,2,3|
|[**apiSystemManagerRolesGet**](#apisystemmanagerrolesget) | **GET** /api/system/manager-roles | 获取分页列表  示例：/admin/manager/role?pageSize&#x3D;10&amp;pageIndex&#x3D;1|
|[**apiSystemManagerRolesIdAuthorizeGet**](#apisystemmanagerrolesidauthorizeget) | **GET** /api/system/manager-roles/{id}/authorize | 获取角色授权信息 (DataScope + Menu Permissions)|
|[**apiSystemManagerRolesIdAuthorizePut**](#apisystemmanagerrolesidauthorizeput) | **PUT** /api/system/manager-roles/{id}/authorize | 保存角色授权信息|
|[**apiSystemManagerRolesIdDelete**](#apisystemmanagerrolesiddelete) | **DELETE** /api/system/manager-roles/{id} | 删除一条记录  示例：/admin/manager/role/1|
|[**apiSystemManagerRolesIdGet**](#apisystemmanagerrolesidget) | **GET** /api/system/manager-roles/{id} | 根据ID获取数据  示例：/admin/manager/role/1|
|[**apiSystemManagerRolesIdPatch**](#apisystemmanagerrolesidpatch) | **PATCH** /api/system/manager-roles/{id} | 局部更新|
|[**apiSystemManagerRolesIdPut**](#apisystemmanagerrolesidput) | **PUT** /api/system/manager-roles/{id} | 修改一条记录  示例：/admin/manager/role/1|
|[**apiSystemManagerRolesMenuTreeGet**](#apisystemmanagerrolesmenutreeget) | **GET** /api/system/manager-roles/menu-tree | 根据ID获取数据  示例：/admin/manager/role/menu|
|[**apiSystemManagerRolesPost**](#apisystemmanagerrolespost) | **POST** /api/system/manager-roles | 添加一条记录  示例：/admin/manager/role|
|[**apiSystemManagerRolesViewTopGet**](#apisystemmanagerrolesviewtopget) | **GET** /api/system/manager-roles/view/{top} | 获取指定数量列表  示例：/admin/manager/role/view/10|

# **adminManagerRoleBatchDelete**
> adminManagerRoleBatchDelete()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let ids: Array<number>; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminManagerRoleBatchDelete(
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

# **adminManagerRoleGet**
> adminManagerRoleGet()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let isActive: boolean; // (optional) (default to undefined)
let limit: number; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminManagerRoleGet(
    isActive,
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
| **isActive** | [**boolean**] |  | (optional) defaults to undefined|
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

# **adminManagerRoleIdAuthorizeGet**
> adminManagerRoleIdAuthorizeGet()

获取角色的数据范围和已分配的菜单/API权限点。  需要 ManagerRole.View 权限。

### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.adminManagerRoleIdAuthorizeGet(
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

# **adminManagerRoleIdAuthorizePut**
> adminManagerRoleIdAuthorizePut()

更新角色的数据范围和菜单/API权限点。  需要 ManagerRole.Edit 权限。

### Example

```typescript
import {
    ManagerRoleApi,
    Configuration,
    RoleAuthorizeDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)
let roleAuthorizeDto: RoleAuthorizeDto; // (optional)

const { status, data } = await apiInstance.adminManagerRoleIdAuthorizePut(
    id,
    roleAuthorizeDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **roleAuthorizeDto** | **RoleAuthorizeDto**|  | |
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

# **adminManagerRoleIdDelete**
> adminManagerRoleIdDelete()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.adminManagerRoleIdDelete(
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

# **adminManagerRoleIdGet**
> adminManagerRoleIdGet()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminManagerRoleIdGet(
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

# **adminManagerRoleIdPatch**
> adminManagerRoleIdPatch()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.adminManagerRoleIdPatch(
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

# **adminManagerRoleIdPut**
> adminManagerRoleIdPut()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration,
    ManagerRolesEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)
let managerRolesEditDto: ManagerRolesEditDto; // (optional)

const { status, data } = await apiInstance.adminManagerRoleIdPut(
    id,
    managerRolesEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managerRolesEditDto** | **ManagerRolesEditDto**|  | |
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

# **adminManagerRoleMenuTreeGet**
> adminManagerRoleMenuTreeGet()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

const { status, data } = await apiInstance.adminManagerRoleMenuTreeGet();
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

# **adminManagerRolePost**
> adminManagerRolePost()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration,
    ManagerRolesEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let managerRolesEditDto: ManagerRolesEditDto; // (optional)

const { status, data } = await apiInstance.adminManagerRolePost(
    managerRolesEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managerRolesEditDto** | **ManagerRolesEditDto**|  | |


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

# **adminManagerRoleViewTopGet**
> adminManagerRoleViewTopGet()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let top: number; // (default to undefined)
let isActive: boolean; // (optional) (default to undefined)
let limit: number; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.adminManagerRoleViewTopGet(
    top,
    isActive,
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
| **top** | [**number**] |  | defaults to undefined|
| **isActive** | [**boolean**] |  | (optional) defaults to undefined|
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

# **apiManagerRoleBatchDelete**
> apiManagerRoleBatchDelete()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let ids: Array<number>; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiManagerRoleBatchDelete(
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

# **apiManagerRoleGet**
> apiManagerRoleGet()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let isActive: boolean; // (optional) (default to undefined)
let limit: number; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiManagerRoleGet(
    isActive,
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
| **isActive** | [**boolean**] |  | (optional) defaults to undefined|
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

# **apiManagerRoleIdAuthorizeGet**
> apiManagerRoleIdAuthorizeGet()

获取角色的数据范围和已分配的菜单/API权限点。  需要 ManagerRole.View 权限。

### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiManagerRoleIdAuthorizeGet(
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

# **apiManagerRoleIdAuthorizePut**
> apiManagerRoleIdAuthorizePut()

更新角色的数据范围和菜单/API权限点。  需要 ManagerRole.Edit 权限。

### Example

```typescript
import {
    ManagerRoleApi,
    Configuration,
    RoleAuthorizeDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)
let roleAuthorizeDto: RoleAuthorizeDto; // (optional)

const { status, data } = await apiInstance.apiManagerRoleIdAuthorizePut(
    id,
    roleAuthorizeDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **roleAuthorizeDto** | **RoleAuthorizeDto**|  | |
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

# **apiManagerRoleIdDelete**
> apiManagerRoleIdDelete()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiManagerRoleIdDelete(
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

# **apiManagerRoleIdGet**
> apiManagerRoleIdGet()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiManagerRoleIdGet(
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

# **apiManagerRoleIdPatch**
> apiManagerRoleIdPatch()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.apiManagerRoleIdPatch(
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

# **apiManagerRoleIdPut**
> apiManagerRoleIdPut()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration,
    ManagerRolesEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)
let managerRolesEditDto: ManagerRolesEditDto; // (optional)

const { status, data } = await apiInstance.apiManagerRoleIdPut(
    id,
    managerRolesEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managerRolesEditDto** | **ManagerRolesEditDto**|  | |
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

# **apiManagerRoleMenuTreeGet**
> apiManagerRoleMenuTreeGet()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

const { status, data } = await apiInstance.apiManagerRoleMenuTreeGet();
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

# **apiManagerRolePost**
> apiManagerRolePost()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration,
    ManagerRolesEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let managerRolesEditDto: ManagerRolesEditDto; // (optional)

const { status, data } = await apiInstance.apiManagerRolePost(
    managerRolesEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managerRolesEditDto** | **ManagerRolesEditDto**|  | |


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

# **apiManagerRoleViewTopGet**
> apiManagerRoleViewTopGet()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let top: number; // (default to undefined)
let isActive: boolean; // (optional) (default to undefined)
let limit: number; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiManagerRoleViewTopGet(
    top,
    isActive,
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
| **top** | [**number**] |  | defaults to undefined|
| **isActive** | [**boolean**] |  | (optional) defaults to undefined|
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

# **apiSystemManagerRolesBatchDelete**
> apiSystemManagerRolesBatchDelete()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let ids: Array<number>; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemManagerRolesBatchDelete(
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

# **apiSystemManagerRolesGet**
> apiSystemManagerRolesGet()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let isActive: boolean; // (optional) (default to undefined)
let limit: number; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)
let pageIndex: number; // (optional) (default to undefined)
let pageSize: number; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemManagerRolesGet(
    isActive,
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
| **isActive** | [**boolean**] |  | (optional) defaults to undefined|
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

# **apiSystemManagerRolesIdAuthorizeGet**
> apiSystemManagerRolesIdAuthorizeGet()

获取角色的数据范围和已分配的菜单/API权限点。  需要 ManagerRole.View 权限。

### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemManagerRolesIdAuthorizeGet(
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

# **apiSystemManagerRolesIdAuthorizePut**
> apiSystemManagerRolesIdAuthorizePut()

更新角色的数据范围和菜单/API权限点。  需要 ManagerRole.Edit 权限。

### Example

```typescript
import {
    ManagerRoleApi,
    Configuration,
    RoleAuthorizeDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)
let roleAuthorizeDto: RoleAuthorizeDto; // (optional)

const { status, data } = await apiInstance.apiSystemManagerRolesIdAuthorizePut(
    id,
    roleAuthorizeDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **roleAuthorizeDto** | **RoleAuthorizeDto**|  | |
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

# **apiSystemManagerRolesIdDelete**
> apiSystemManagerRolesIdDelete()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)

const { status, data } = await apiInstance.apiSystemManagerRolesIdDelete(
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

# **apiSystemManagerRolesIdGet**
> apiSystemManagerRolesIdGet()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemManagerRolesIdGet(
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

# **apiSystemManagerRolesIdPatch**
> apiSystemManagerRolesIdPatch()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)
let operation: Array<Operation>; // (optional)

const { status, data } = await apiInstance.apiSystemManagerRolesIdPatch(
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

# **apiSystemManagerRolesIdPut**
> apiSystemManagerRolesIdPut()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration,
    ManagerRolesEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let id: number; // (default to undefined)
let managerRolesEditDto: ManagerRolesEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemManagerRolesIdPut(
    id,
    managerRolesEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managerRolesEditDto** | **ManagerRolesEditDto**|  | |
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

# **apiSystemManagerRolesMenuTreeGet**
> apiSystemManagerRolesMenuTreeGet()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

const { status, data } = await apiInstance.apiSystemManagerRolesMenuTreeGet();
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

# **apiSystemManagerRolesPost**
> apiSystemManagerRolesPost()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration,
    ManagerRolesEditDto
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let managerRolesEditDto: ManagerRolesEditDto; // (optional)

const { status, data } = await apiInstance.apiSystemManagerRolesPost(
    managerRolesEditDto
);
```

### Parameters

|Name | Type | Description  | Notes|
|------------- | ------------- | ------------- | -------------|
| **managerRolesEditDto** | **ManagerRolesEditDto**|  | |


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

# **apiSystemManagerRolesViewTopGet**
> apiSystemManagerRolesViewTopGet()


### Example

```typescript
import {
    ManagerRoleApi,
    Configuration
} from './api';

const configuration = new Configuration();
const apiInstance = new ManagerRoleApi(configuration);

let top: number; // (default to undefined)
let isActive: boolean; // (optional) (default to undefined)
let limit: number; // (optional) (default to undefined)
let siteId: number; // (optional) (default to undefined)
let keyword: string; // (optional) (default to undefined)
let status: number; // (optional) (default to undefined)
let orderBy: string; // (optional) (default to undefined)
let fields: string; // (optional) (default to undefined)
let format: string; // (optional) (default to undefined)

const { status, data } = await apiInstance.apiSystemManagerRolesViewTopGet(
    top,
    isActive,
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
| **top** | [**number**] |  | defaults to undefined|
| **isActive** | [**boolean**] |  | (optional) defaults to undefined|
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

