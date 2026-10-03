# SiteChannelsEditDto


## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**siteId** | **number** |  | [optional] [default to undefined]
**name** | **string** |  | [default to undefined]
**title** | **string** |  | [default to undefined]
**isComment** | **boolean** |  | [optional] [default to undefined]
**isAlbum** | **boolean** |  | [optional] [default to undefined]
**isAttach** | **boolean** |  | [optional] [default to undefined]
**isContribute** | **boolean** |  | [optional] [default to undefined]
**sortOrder** | **number** |  | [optional] [default to undefined]
**status** | [**EnableStatus**](EnableStatus.md) |  | [optional] [default to undefined]
**fields** | [**Array&lt;SiteChannelFieldsDto&gt;**](SiteChannelFieldsDto.md) |  | [optional] [default to undefined]

## Example

```typescript
import { SiteChannelsEditDto } from './api';

const instance: SiteChannelsEditDto = {
    siteId,
    name,
    title,
    isComment,
    isAlbum,
    isAttach,
    isContribute,
    sortOrder,
    status,
    fields,
};
```

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)
