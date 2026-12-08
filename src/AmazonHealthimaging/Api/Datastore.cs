using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonHealthimaging.Core;
using AmazonHealthimaging.Core.Exceptions;
using AmazonHealthimaging.Core.Models;
using AmazonHealthimaging.Core.Request;
using AmazonHealthimaging.Core.Response;
using AmazonHealthimaging.Errors;
using AmazonHealthimaging.Models;
using AmazonHealthimaging.Requests.Datastore;

namespace AmazonHealthimaging.Api;

public sealed class Datastore
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Datastore(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Copy Image Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CopyImageSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CopyImageSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Copy an image set.
    /// </remarks>
    public Task<CopyImageSetResponse> CopyImageSet(CopyImageSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datastore/{datastoreId}/imageSet/{sourceImageSetId}/copyImageSet"),
            [
                new TemplateParam("datastoreId", request.DatastoreId),
                new TemplateParam("sourceImageSetId", request.SourceImageSetId),
            ],
            [new Param("force", request.Force), new Param("promoteToPrimary", request.PromoteToPrimary)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CopyImageSetResponse>(),
            CopyImageSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Datastore
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDatastoreResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDatastoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a data store.
    /// </remarks>
    public Task<CreateDatastoreResponse> CreateDatastore(CreateDatastoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datastore"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDatastoreResponse>(),
            CreateDatastoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Datastore
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDatastoreResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDatastoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a data store. Before a data store can be deleted, you must first delete all image sets within it.
    /// </remarks>
    public Task<DeleteDatastoreResponse> DeleteDatastore(DeleteDatastoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datastore/{datastoreId}"),
            [new TemplateParam("datastoreId", request.DatastoreId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDatastoreResponse>(),
            DeleteDatastoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Image Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteImageSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteImageSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an image set.
    /// </remarks>
    public Task<DeleteImageSetResponse> DeleteImageSet(DeleteImageSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datastore/{datastoreId}/imageSet/{imageSetId}/deleteImageSet"),
            [
                new TemplateParam("datastoreId", request.DatastoreId),
                new TemplateParam("imageSetId", request.ImageSetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteImageSetResponse>(),
            DeleteImageSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Datastore
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDatastoreResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDatastoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get data store properties.
    /// </remarks>
    public Task<GetDatastoreResponse> GetDatastore(GetDatastoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datastore/{datastoreId}"),
            [new TemplateParam("datastoreId", request.DatastoreId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDatastoreResponse>(),
            GetDatastoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Image Frame
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetImageFrameResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetImageFrameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get an image frame (pixel data) for an image set.
    /// </remarks>
    public Task<GetImageFrameResponse> GetImageFrame(GetImageFrameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datastore/{datastoreId}/imageSet/{imageSetId}/getImageFrame"),
            [
                new TemplateParam("datastoreId", request.DatastoreId),
                new TemplateParam("imageSetId", request.ImageSetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetImageFrameResponse>(),
            GetImageFrameError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Image Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetImageSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetImageSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get image set properties.
    /// </remarks>
    public Task<GetImageSetResponse> GetImageSet(GetImageSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datastore/{datastoreId}/imageSet/{imageSetId}/getImageSet"),
            [
                new TemplateParam("datastoreId", request.DatastoreId),
                new TemplateParam("imageSetId", request.ImageSetId),
            ],
            [new Param("version", request.Version)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetImageSetResponse>(),
            GetImageSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Image Set Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetImageSetMetadataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetImageSetMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get metadata attributes for an image set.
    /// </remarks>
    public Task<GetImageSetMetadataResponse> GetImageSetMetadata(GetImageSetMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datastore/{datastoreId}/imageSet/{imageSetId}/getImageSetMetadata"),
            [
                new TemplateParam("datastoreId", request.DatastoreId),
                new TemplateParam("imageSetId", request.ImageSetId),
            ],
            [new Param("version", request.Version)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetImageSetMetadataResponse>(),
            GetImageSetMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Datastores
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDatastoresResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDatastoresError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List data stores.
    /// </remarks>
    public Task<ListDatastoresResponse> ListDatastores(ListDatastoresRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datastore"),
            [],
            [
                new Param("datastoreStatus", request.DatastoreStatus),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDatastoresResponse>(),
            ListDatastoresError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Image Set Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListImageSetVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListImageSetVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List image set versions.
    /// </remarks>
    public Task<ListImageSetVersionsResponse> ListImageSetVersions(ListImageSetVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datastore/{datastoreId}/imageSet/{imageSetId}/listImageSetVersions"),
            [
                new TemplateParam("datastoreId", request.DatastoreId),
                new TemplateParam("imageSetId", request.ImageSetId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListImageSetVersionsResponse>(),
            ListImageSetVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Image Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchImageSetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchImageSetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search image sets based on defined input attributes. SearchImageSets accepts a single search query parameter and returns a paginated response of all image sets that have the matching criteria. All date range queries must be input as (lowerBound, upperBound). By default, SearchImageSets uses the updatedAt field for sorting in descending order from newest to oldest.
    /// </remarks>
    public Task<SearchImageSetsResponse> SearchImageSets(SearchImageSetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datastore/{datastoreId}/searchImageSets"),
            [new TemplateParam("datastoreId", request.DatastoreId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchImageSetsResponse>(),
            SearchImageSetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Image Set Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateImageSetMetadataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateImageSetMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update image set metadata attributes.
    /// </remarks>
    public Task<UpdateImageSetMetadataResponse> UpdateImageSetMetadata(UpdateImageSetMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/datastore/{datastoreId}/imageSet/{imageSetId}/updateImageSetMetadata"),
            [
                new TemplateParam("datastoreId", request.DatastoreId),
                new TemplateParam("imageSetId", request.ImageSetId),
            ],
            [
                new Param("latestVersion", request.LatestVersion),
                new Param("force", request.Force),
                new Param("includeStudyImageSets", request.IncludeStudyImageSets),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateImageSetMetadataResponse>(),
            UpdateImageSetMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
