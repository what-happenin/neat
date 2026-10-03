# ManagerRolesEditDto


## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**name** | **string** |  | [default to undefined]
**title** | **string** |  | [default to undefined]
**isSystem** | **number** |  | [optional] [default to undefined]
**isActive** | **boolean** |  | [optional] [default to undefined]
**sortOrder** | **number** |  | [optional] [default to undefined]
**description** | **string** |  | [optional] [default to undefined]
**dataScope** | [**DataScopeMode**](DataScopeMode.md) |  | [optional] [default to undefined]

## Example

```typescript
import { ManagerRolesEditDto } from './api';

const instance: ManagerRolesEditDto = {
    name,
    title,
    isSystem,
    isActive,
    sortOrder,
    description,
    dataScope,
};
```

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)
