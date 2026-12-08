<!-- Generated file — do not edit; regenerated with the SDK. -->

# StartDicomImportJob — operations

Accessor: `client.StartDicomImportJob` · Source: `src/AmazonHealthimaging/Api/StartDicomImportJob.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### StartDicomImportJobInvoke

- **Auth**: `options.Sigv4`
- **Signature**: `StartDicomImportJobInvoke(StartDicomImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatastoreId`
- **Returns**: `StartDicomImportJobResponse`
- **Error**: `ApiException<StartDicomImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDicomImportJobRequest` | `src/AmazonHealthimaging/Requests/StartDicomImportJob/StartDicomImportJobRequest.cs` |
| `StartDicomImportJobDatastoreRequest` | `src/AmazonHealthimaging/Models/StartDicomImportJobDatastoreRequest.cs` |
| `StartDicomImportJobResponse` | `src/AmazonHealthimaging/Models/StartDicomImportJobResponse.cs` |
| `StartDicomImportJobError` | `src/AmazonHealthimaging/Errors/StartDicomImportJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthimaging/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthimaging/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

