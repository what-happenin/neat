# LoginOAuthDto


## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**siteId** | **number** |  | [default to undefined]
**provider** | **string** |  | [default to undefined]
**type** | **string** |  | [optional] [default to undefined]
**code** | **string** |  | [optional] [default to undefined]
**redirectUri** | **string** |  | [optional] [default to undefined]
**realName** | **string** |  | [optional] [default to undefined]
**avatar** | **string** |  | [optional] [default to undefined]
**isMobile** | **number** |  | [optional] [default to undefined]
**encryptedData** | **string** |  | [optional] [default to undefined]
**encryptIv** | **string** |  | [optional] [default to undefined]

## Example

```typescript
import { LoginOAuthDto } from './api';

const instance: LoginOAuthDto = {
    siteId,
    provider,
    type,
    code,
    redirectUri,
    realName,
    avatar,
    isMobile,
    encryptedData,
    encryptIv,
};
```

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)
