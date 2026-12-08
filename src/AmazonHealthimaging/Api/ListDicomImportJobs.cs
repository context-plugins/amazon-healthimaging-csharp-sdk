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
using AmazonHealthimaging.Requests.ListDicomImportJobs;

namespace AmazonHealthimaging.Api;

public sealed class ListDicomImportJobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ListDicomImportJobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List DICOMImport Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDicomImportJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDicomImportJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List import jobs created for a specific data store.
    /// </remarks>
    public Task<ListDicomImportJobsResponse> ListDicomImportJobsInvoke(ListDicomImportJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/listDICOMImportJobs/datastore/{datastoreId}"),
            [new TemplateParam("datastoreId", request.DatastoreId)],
            [
                new Param("jobStatus", request.JobStatus),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDicomImportJobsResponse>(),
            ListDicomImportJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
