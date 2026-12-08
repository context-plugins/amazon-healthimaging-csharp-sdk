<!-- Generated file — do not edit; regenerated with the SDK. -->

# ListDicomImportJobs — operations

Accessor: `client.ListDicomImportJobs` · Source: `src/AmazonHealthimaging/Api/ListDicomImportJobs.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListDicomImportJobsInvoke

- **Auth**: `options.Sigv4`
- **Signature**: `ListDicomImportJobsInvoke(ListDicomImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatastoreId`
- **Query params (wire ← C#)**: `jobStatus` ← `JobStatus`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDicomImportJobsResponse`
- **Error**: `ApiException<ListDicomImportJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDicomImportJobsRequest` | `src/AmazonHealthimaging/Requests/ListDicomImportJobs/ListDicomImportJobsRequest.cs` |
| `JobStatusListDicomImportJobs` | `src/AmazonHealthimaging/Models/Enums/JobStatusListDicomImportJobs.cs` |
| `ListDicomImportJobsResponse` | `src/AmazonHealthimaging/Models/ListDicomImportJobsResponse.cs` |
| `ListDicomImportJobsError` | `src/AmazonHealthimaging/Errors/ListDicomImportJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthimaging/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

