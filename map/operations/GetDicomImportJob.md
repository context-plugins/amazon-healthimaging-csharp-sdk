<!-- Generated file — do not edit; regenerated with the SDK. -->

# GetDicomImportJob — operations

Accessor: `client.GetDicomImportJob` · Source: `src/AmazonHealthimaging/Api/GetDicomImportJob.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetDicomImportJobInvoke

- **Auth**: `options.Sigv4`
- **Signature**: `GetDicomImportJobInvoke(GetDicomImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatastoreId`, `JobId`
- **Returns**: `GetDicomImportJobResponse`
- **Error**: `ApiException<GetDicomImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDicomImportJobRequest` | `src/AmazonHealthimaging/Requests/GetDicomImportJob/GetDicomImportJobRequest.cs` |
| `GetDicomImportJobResponse` | `src/AmazonHealthimaging/Models/GetDicomImportJobResponse.cs` |
| `GetDicomImportJobError` | `src/AmazonHealthimaging/Errors/GetDicomImportJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthimaging/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

