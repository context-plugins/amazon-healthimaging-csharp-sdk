<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonHealthimaging/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceResponse`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonHealthimaging/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonHealthimaging/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonHealthimaging/Errors/ListTagsForResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonHealthimaging/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonHealthimaging/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonHealthimaging/Errors/TagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonHealthimaging/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonHealthimaging/Errors/UntagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthimaging/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthimaging/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthimaging/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthimaging/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthimaging/Models/InternalServerException.cs` |

