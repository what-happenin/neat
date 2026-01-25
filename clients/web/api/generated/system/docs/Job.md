# Job


## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**id** | **number** |  | [optional] [default to undefined]
**createdTime** | **string** |  | [optional] [default to undefined]
**createdBy** | **string** |  | [optional] [default to undefined]
**createId** | **number** |  | [optional] [default to undefined]
**modifiedTime** | **string** |  | [optional] [default to undefined]
**modifiedBy** | **string** |  | [optional] [default to undefined]
**orgId** | **number** |  | [optional] [default to undefined]
**isDeleted** | **boolean** |  | [optional] [default to undefined]
**deletedTime** | **string** |  | [optional] [default to undefined]
**jobCategory** | **string** |  | [default to undefined]
**status** | [**JobStatus**](JobStatus.md) |  | [optional] [default to undefined]
**total** | **number** |  | [optional] [default to undefined]
**succeeded** | **number** |  | [optional] [default to undefined]
**failed** | **number** |  | [optional] [default to undefined]
**progress** | **number** |  | [optional] [default to undefined]
**startedAt** | **string** |  | [optional] [default to undefined]
**finishedAt** | **string** |  | [optional] [default to undefined]
**metaJson** | **string** |  | [optional] [default to undefined]

## Example

```typescript
import { Job } from './api';

const instance: Job = {
    id,
    createdTime,
    createdBy,
    createId,
    modifiedTime,
    modifiedBy,
    orgId,
    isDeleted,
    deletedTime,
    jobCategory,
    status,
    total,
    succeeded,
    failed,
    progress,
    startedAt,
    finishedAt,
    metaJson,
};
```

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)
