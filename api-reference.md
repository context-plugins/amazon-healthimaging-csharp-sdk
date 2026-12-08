# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonHealthimagingClient](src/AmazonHealthimaging/AmazonHealthimagingClient.cs)

## Datastore

> Source: [Datastore](src/AmazonHealthimaging/Api/Datastore.cs)

<details>
<summary><code>Task&lt;CopyImageSetResponse&gt; CopyImageSet(CopyImageSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Copy an image set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datastore.CopyImageSet(new CopyImageSetRequest
    {
        DatastoreId = "some example string",
        SourceImageSetId = "some example string",
    });
    // TODO: Handle 'response' of type CopyImageSetResponse
}
catch (ApiException<CopyImageSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CopyImageSetRequest](src/AmazonHealthimaging/Requests/Datastore/CopyImageSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CopyImageSetResponse](src/AmazonHealthimaging/Models/CopyImageSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[CopyImageSetError](src/AmazonHealthimaging/Errors/CopyImageSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateDatastoreResponse&gt; CreateDatastore(CreateDatastoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a data store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datastore.CreateDatastore(new CreateDatastoreRequest());
    // TODO: Handle 'response' of type CreateDatastoreResponse
}
catch (ApiException<CreateDatastoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDatastoreRequest](src/AmazonHealthimaging/Requests/Datastore/CreateDatastoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDatastoreResponse](src/AmazonHealthimaging/Models/CreateDatastoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[CreateDatastoreError](src/AmazonHealthimaging/Errors/CreateDatastoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDatastoreResponse&gt; DeleteDatastore(DeleteDatastoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a data store. Before a data store can be deleted, you must first delete all image sets within it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datastore.DeleteDatastore(new DeleteDatastoreRequest
    {
        DatastoreId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteDatastoreResponse
}
catch (ApiException<DeleteDatastoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDatastoreRequest](src/AmazonHealthimaging/Requests/Datastore/DeleteDatastoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDatastoreResponse](src/AmazonHealthimaging/Models/DeleteDatastoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[DeleteDatastoreError](src/AmazonHealthimaging/Errors/DeleteDatastoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteImageSetResponse&gt; DeleteImageSet(DeleteImageSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an image set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datastore.DeleteImageSet(new DeleteImageSetRequest
    {
        DatastoreId = "some example string",
        ImageSetId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteImageSetResponse
}
catch (ApiException<DeleteImageSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteImageSetRequest](src/AmazonHealthimaging/Requests/Datastore/DeleteImageSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteImageSetResponse](src/AmazonHealthimaging/Models/DeleteImageSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[DeleteImageSetError](src/AmazonHealthimaging/Errors/DeleteImageSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDatastoreResponse&gt; GetDatastore(GetDatastoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get data store properties.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datastore.GetDatastore(new GetDatastoreRequest { DatastoreId = "some example string" });
    // TODO: Handle 'response' of type GetDatastoreResponse
}
catch (ApiException<GetDatastoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDatastoreRequest](src/AmazonHealthimaging/Requests/Datastore/GetDatastoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDatastoreResponse](src/AmazonHealthimaging/Models/GetDatastoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[GetDatastoreError](src/AmazonHealthimaging/Errors/GetDatastoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetImageFrameResponse&gt; GetImageFrame(GetImageFrameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get an image frame (pixel data) for an image set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datastore.GetImageFrame(new GetImageFrameRequest
    {
        DatastoreId = "some example string",
        ImageSetId = "some example string",
    });
    // TODO: Handle 'response' of type GetImageFrameResponse
}
catch (ApiException<GetImageFrameError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetImageFrameRequest](src/AmazonHealthimaging/Requests/Datastore/GetImageFrameRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetImageFrameResponse](src/AmazonHealthimaging/Models/GetImageFrameResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[GetImageFrameError](src/AmazonHealthimaging/Errors/GetImageFrameError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetImageSetResponse&gt; GetImageSet(GetImageSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get image set properties.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datastore.GetImageSet(new GetImageSetRequest
    {
        DatastoreId = "some example string",
        ImageSetId = "some example string",
    });
    // TODO: Handle 'response' of type GetImageSetResponse
}
catch (ApiException<GetImageSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetImageSetRequest](src/AmazonHealthimaging/Requests/Datastore/GetImageSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetImageSetResponse](src/AmazonHealthimaging/Models/GetImageSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[GetImageSetError](src/AmazonHealthimaging/Errors/GetImageSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetImageSetMetadataResponse&gt; GetImageSetMetadata(GetImageSetMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get metadata attributes for an image set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datastore.GetImageSetMetadata(new GetImageSetMetadataRequest
    {
        DatastoreId = "some example string",
        ImageSetId = "some example string",
    });
    // TODO: Handle 'response' of type GetImageSetMetadataResponse
}
catch (ApiException<GetImageSetMetadataError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetImageSetMetadataRequest](src/AmazonHealthimaging/Requests/Datastore/GetImageSetMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetImageSetMetadataResponse](src/AmazonHealthimaging/Models/GetImageSetMetadataResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[GetImageSetMetadataError](src/AmazonHealthimaging/Errors/GetImageSetMetadataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDatastoresResponse&gt; ListDatastores(ListDatastoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List data stores.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datastore.ListDatastores(new ListDatastoresRequest());
    // TODO: Handle 'response' of type ListDatastoresResponse
}
catch (ApiException<ListDatastoresError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatastoresRequest](src/AmazonHealthimaging/Requests/Datastore/ListDatastoresRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDatastoresResponse](src/AmazonHealthimaging/Models/ListDatastoresResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[ListDatastoresError](src/AmazonHealthimaging/Errors/ListDatastoresError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListImageSetVersionsResponse&gt; ListImageSetVersions(ListImageSetVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List image set versions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datastore.ListImageSetVersions(new ListImageSetVersionsRequest
    {
        DatastoreId = "some example string",
        ImageSetId = "some example string",
    });
    // TODO: Handle 'response' of type ListImageSetVersionsResponse
}
catch (ApiException<ListImageSetVersionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListImageSetVersionsRequest](src/AmazonHealthimaging/Requests/Datastore/ListImageSetVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListImageSetVersionsResponse](src/AmazonHealthimaging/Models/ListImageSetVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[ListImageSetVersionsError](src/AmazonHealthimaging/Errors/ListImageSetVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchImageSetsResponse&gt; SearchImageSets(SearchImageSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search image sets based on defined input attributes. SearchImageSets accepts a single search query parameter and returns a paginated response of all image sets that have the matching criteria. All date range queries must be input as (lowerBound, upperBound). By default, SearchImageSets uses the updatedAt field for sorting in descending order from newest to oldest.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datastore.SearchImageSets(new SearchImageSetsRequest
    {
        DatastoreId = "some example string",
    });
    // TODO: Handle 'response' of type SearchImageSetsResponse
}
catch (ApiException<SearchImageSetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchImageSetsRequest](src/AmazonHealthimaging/Requests/Datastore/SearchImageSetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchImageSetsResponse](src/AmazonHealthimaging/Models/SearchImageSetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[SearchImageSetsError](src/AmazonHealthimaging/Errors/SearchImageSetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateImageSetMetadataResponse&gt; UpdateImageSetMetadata(UpdateImageSetMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update image set metadata attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datastore.UpdateImageSetMetadata(new UpdateImageSetMetadataRequest
    {
        DatastoreId = "some example string",
        ImageSetId = "some example string",
        LatestVersion = "some example string",
    });
    // TODO: Handle 'response' of type UpdateImageSetMetadataResponse
}
catch (ApiException<UpdateImageSetMetadataError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateImageSetMetadataRequest](src/AmazonHealthimaging/Requests/Datastore/UpdateImageSetMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateImageSetMetadataResponse](src/AmazonHealthimaging/Models/UpdateImageSetMetadataResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[UpdateImageSetMetadataError](src/AmazonHealthimaging/Errors/UpdateImageSetMetadataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GetDicomImportJob

> Source: [GetDicomImportJob](src/AmazonHealthimaging/Api/GetDicomImportJob.cs)

<details>
<summary><code>Task&lt;GetDicomImportJobResponse&gt; GetDicomImportJobInvoke(GetDicomImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the import job properties to learn more about the job or job progress. The jobStatus refers to the execution of the import job. Therefore, an import job can return a jobStatus as COMPLETED even if validation issues are discovered during the import process. If a jobStatus returns as COMPLETED, we still recommend you review the output manifests written to S3, as they provide details on the success or failure of individual P10 object imports.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GetDicomImportJob.GetDicomImportJobInvoke(new GetDicomImportJobRequest
    {
        DatastoreId = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type GetDicomImportJobResponse
}
catch (ApiException<GetDicomImportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDicomImportJobRequest](src/AmazonHealthimaging/Requests/GetDicomImportJob/GetDicomImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDicomImportJobResponse](src/AmazonHealthimaging/Models/GetDicomImportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[GetDicomImportJobError](src/AmazonHealthimaging/Errors/GetDicomImportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ListDicomImportJobs

> Source: [ListDicomImportJobs](src/AmazonHealthimaging/Api/ListDicomImportJobs.cs)

<details>
<summary><code>Task&lt;ListDicomImportJobsResponse&gt; ListDicomImportJobsInvoke(ListDicomImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List import jobs created for a specific data store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListDicomImportJobs.ListDicomImportJobsInvoke(new ListDicomImportJobsRequest
    {
        DatastoreId = "some example string",
    });
    // TODO: Handle 'response' of type ListDicomImportJobsResponse
}
catch (ApiException<ListDicomImportJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDicomImportJobsRequest](src/AmazonHealthimaging/Requests/ListDicomImportJobs/ListDicomImportJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDicomImportJobsResponse](src/AmazonHealthimaging/Models/ListDicomImportJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[ListDicomImportJobsError](src/AmazonHealthimaging/Errors/ListDicomImportJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StartDicomImportJob

> Source: [StartDicomImportJob](src/AmazonHealthimaging/Api/StartDicomImportJob.cs)

<details>
<summary><code>Task&lt;StartDicomImportJobResponse&gt; StartDicomImportJobInvoke(StartDicomImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Start importing bulk data into an ACTIVE data store. The import job imports DICOM P10 files or enhances existing DICOM files with JSON metadata. The importConfiguration parameter specifies the import type. The data is found in the S3 prefix specified by the inputS3Uri parameter. The import job stores processing results in the file specified by the outputS3Uri parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StartDicomImportJob.StartDicomImportJobInvoke(new StartDicomImportJobRequest
    {
        DatastoreId = "some example string",
    });
    // TODO: Handle 'response' of type StartDicomImportJobResponse
}
catch (ApiException<StartDicomImportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDicomImportJobRequest](src/AmazonHealthimaging/Requests/StartDicomImportJob/StartDicomImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartDicomImportJobResponse](src/AmazonHealthimaging/Models/StartDicomImportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[StartDicomImportJobError](src/AmazonHealthimaging/Errors/StartDicomImportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonHealthimaging/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all tags associated with a medical imaging resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonHealthimaging/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonHealthimaging/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonHealthimaging/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a user-specifed key and value tag to a medical imaging resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonHealthimaging/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonHealthimaging/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from a medical imaging resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonHealthimaging/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthimaging/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonHealthimaging/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

