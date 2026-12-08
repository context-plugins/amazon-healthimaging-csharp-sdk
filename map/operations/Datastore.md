<!-- Generated file — do not edit; regenerated with the SDK. -->

# Datastore — operations

Accessor: `client.Datastore` · Source: `src/AmazonHealthimaging/Api/Datastore.cs` · 12 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CopyImageSet

- **Auth**: `options.Sigv4`
- **Signature**: `CopyImageSet(CopyImageSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatastoreId`, `SourceImageSetId`
- **Query params (wire ← C#)**: `force` ← `Force`, `promoteToPrimary` ← `PromoteToPrimary`
- **Returns**: `CopyImageSetResponse`
- **Error**: `ApiException<CopyImageSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CopyImageSetRequest` | `src/AmazonHealthimaging/Requests/Datastore/CopyImageSetRequest.cs` |
| `CopyImageSetInformation` | `src/AmazonHealthimaging/Models/CopyImageSetInformation.cs` |
| `CopyImageSetResponse` | `src/AmazonHealthimaging/Models/CopyImageSetResponse.cs` |
| `CopyImageSetError` | `src/AmazonHealthimaging/Errors/CopyImageSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthimaging/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthimaging/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

### CreateDatastore

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDatastore(CreateDatastoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDatastoreResponse`
- **Error**: `ApiException<CreateDatastoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDatastoreRequest` | `src/AmazonHealthimaging/Requests/Datastore/CreateDatastoreRequest.cs` |
| `DatastoreRequest` | `src/AmazonHealthimaging/Models/DatastoreRequest.cs` |
| `CreateDatastoreResponse` | `src/AmazonHealthimaging/Models/CreateDatastoreResponse.cs` |
| `CreateDatastoreError` | `src/AmazonHealthimaging/Errors/CreateDatastoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthimaging/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthimaging/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

### DeleteDatastore

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDatastore(DeleteDatastoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatastoreId`
- **Returns**: `DeleteDatastoreResponse`
- **Error**: `ApiException<DeleteDatastoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDatastoreRequest` | `src/AmazonHealthimaging/Requests/Datastore/DeleteDatastoreRequest.cs` |
| `DeleteDatastoreResponse` | `src/AmazonHealthimaging/Models/DeleteDatastoreResponse.cs` |
| `DeleteDatastoreError` | `src/AmazonHealthimaging/Errors/DeleteDatastoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthimaging/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

### DeleteImageSet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteImageSet(DeleteImageSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatastoreId`, `ImageSetId`
- **Returns**: `DeleteImageSetResponse`
- **Error**: `ApiException<DeleteImageSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteImageSetRequest` | `src/AmazonHealthimaging/Requests/Datastore/DeleteImageSetRequest.cs` |
| `DeleteImageSetResponse` | `src/AmazonHealthimaging/Models/DeleteImageSetResponse.cs` |
| `DeleteImageSetError` | `src/AmazonHealthimaging/Errors/DeleteImageSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthimaging/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

### GetDatastore

- **Auth**: `options.Sigv4`
- **Signature**: `GetDatastore(GetDatastoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatastoreId`
- **Returns**: `GetDatastoreResponse`
- **Error**: `ApiException<GetDatastoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDatastoreRequest` | `src/AmazonHealthimaging/Requests/Datastore/GetDatastoreRequest.cs` |
| `GetDatastoreResponse` | `src/AmazonHealthimaging/Models/GetDatastoreResponse.cs` |
| `GetDatastoreError` | `src/AmazonHealthimaging/Errors/GetDatastoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

### GetImageFrame

- **Auth**: `options.Sigv4`
- **Signature**: `GetImageFrame(GetImageFrameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatastoreId`, `ImageSetId`
- **Returns**: `GetImageFrameResponse`
- **Error**: `ApiException<GetImageFrameError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetNotAcceptableException([NotNullWhen(true)] out NotAcceptableException? value)` [406] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetImageFrameRequest` | `src/AmazonHealthimaging/Requests/Datastore/GetImageFrameRequest.cs` |
| `ImageFrameInformation` | `src/AmazonHealthimaging/Models/ImageFrameInformation.cs` |
| `GetImageFrameResponse` | `src/AmazonHealthimaging/Models/GetImageFrameResponse.cs` |
| `GetImageFrameError` | `src/AmazonHealthimaging/Errors/GetImageFrameError.cs` |
| `BadRequestException` | `src/AmazonHealthimaging/Models/BadRequestException.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `NotAcceptableException` | `src/AmazonHealthimaging/Models/NotAcceptableException.cs` |
| `ConflictException` | `src/AmazonHealthimaging/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

### GetImageSet

- **Auth**: `options.Sigv4`
- **Signature**: `GetImageSet(GetImageSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatastoreId`, `ImageSetId`
- **Query params (wire ← C#)**: `version` ← `Version`
- **Returns**: `GetImageSetResponse`
- **Error**: `ApiException<GetImageSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetImageSetRequest` | `src/AmazonHealthimaging/Requests/Datastore/GetImageSetRequest.cs` |
| `GetImageSetResponse` | `src/AmazonHealthimaging/Models/GetImageSetResponse.cs` |
| `GetImageSetError` | `src/AmazonHealthimaging/Errors/GetImageSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthimaging/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

### GetImageSetMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `GetImageSetMetadata(GetImageSetMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatastoreId`, `ImageSetId`
- **Query params (wire ← C#)**: `version` ← `Version`
- **Returns**: `GetImageSetMetadataResponse`
- **Error**: `ApiException<GetImageSetMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetImageSetMetadataRequest` | `src/AmazonHealthimaging/Requests/Datastore/GetImageSetMetadataRequest.cs` |
| `GetImageSetMetadataResponse` | `src/AmazonHealthimaging/Models/GetImageSetMetadataResponse.cs` |
| `GetImageSetMetadataError` | `src/AmazonHealthimaging/Errors/GetImageSetMetadataError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthimaging/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

### ListDatastores

- **Auth**: `options.Sigv4`
- **Signature**: `ListDatastores(ListDatastoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `datastoreStatus` ← `DatastoreStatus`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDatastoresResponse`
- **Error**: `ApiException<ListDatastoresError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDatastoresRequest` | `src/AmazonHealthimaging/Requests/Datastore/ListDatastoresRequest.cs` |
| `DatastoreStatusListDatastores` | `src/AmazonHealthimaging/Models/Enums/DatastoreStatusListDatastores.cs` |
| `ListDatastoresResponse` | `src/AmazonHealthimaging/Models/ListDatastoresResponse.cs` |
| `ListDatastoresError` | `src/AmazonHealthimaging/Errors/ListDatastoresError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

### ListImageSetVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListImageSetVersions(ListImageSetVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatastoreId`, `ImageSetId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListImageSetVersionsResponse`
- **Error**: `ApiException<ListImageSetVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListImageSetVersionsRequest` | `src/AmazonHealthimaging/Requests/Datastore/ListImageSetVersionsRequest.cs` |
| `ListImageSetVersionsResponse` | `src/AmazonHealthimaging/Models/ListImageSetVersionsResponse.cs` |
| `ListImageSetVersionsError` | `src/AmazonHealthimaging/Errors/ListImageSetVersionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthimaging/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

### SearchImageSets

- **Auth**: `options.Sigv4`
- **Signature**: `SearchImageSets(SearchImageSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatastoreId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `SearchImageSetsResponse`
- **Error**: `ApiException<SearchImageSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchImageSetsRequest` | `src/AmazonHealthimaging/Requests/Datastore/SearchImageSetsRequest.cs` |
| `SearchCriteria` | `src/AmazonHealthimaging/Models/SearchCriteria.cs` |
| `SearchImageSetsResponse` | `src/AmazonHealthimaging/Models/SearchImageSetsResponse.cs` |
| `SearchImageSetsError` | `src/AmazonHealthimaging/Errors/SearchImageSetsError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthimaging/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

### UpdateImageSetMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateImageSetMetadata(UpdateImageSetMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatastoreId`, `ImageSetId`, `LatestVersion`
- **Query params (wire ← C#)**: `latestVersion` ← `LatestVersion`, `force` ← `Force`, `includeStudyImageSets` ← `IncludeStudyImageSets`
- **Returns**: `UpdateImageSetMetadataResponse`
- **Error**: `ApiException<UpdateImageSetMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateImageSetMetadataRequest` | `src/AmazonHealthimaging/Requests/Datastore/UpdateImageSetMetadataRequest.cs` |
| `MetadataUpdates` | `src/AmazonHealthimaging/Models/MetadataUpdates.cs` |
| `UpdateImageSetMetadataResponse` | `src/AmazonHealthimaging/Models/UpdateImageSetMetadataResponse.cs` |
| `UpdateImageSetMetadataError` | `src/AmazonHealthimaging/Errors/UpdateImageSetMetadataError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthimaging/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthimaging/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

