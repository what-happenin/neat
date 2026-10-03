# PaymentsEditDto


## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**title** | **string** |  | [default to undefined]
**imgUrl** | **string** |  | [optional] [default to undefined]
**remark** | **string** |  | [optional] [default to undefined]
**type** | [**PaymentType**](PaymentType.md) |  | [default to undefined]
**payUrl** | **string** |  | [optional] [default to undefined]
**notifyUrl** | **string** |  | [optional] [default to undefined]
**sortOrder** | **number** |  | [optional] [default to undefined]
**status** | [**EnableStatus**](EnableStatus.md) |  | [default to undefined]

## Example

```typescript
import { PaymentsEditDto } from './api';

const instance: PaymentsEditDto = {
    title,
    imgUrl,
    remark,
    type,
    payUrl,
    notifyUrl,
    sortOrder,
    status,
};
```

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)
