# PasswordResetDto


## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**codeKey** | **string** |  | [default to undefined]
**codeValue** | **string** |  | [default to undefined]
**method** | **number** |  | [default to undefined]
**phone** | **string** |  | [optional] [default to undefined]
**email** | **string** |  | [optional] [default to undefined]
**newPassword** | **string** |  | [default to undefined]
**confirmPassword** | **string** |  | [default to undefined]

## Example

```typescript
import { PasswordResetDto } from './api';

const instance: PasswordResetDto = {
    codeKey,
    codeValue,
    method,
    phone,
    email,
    newPassword,
    confirmPassword,
};
```

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)
