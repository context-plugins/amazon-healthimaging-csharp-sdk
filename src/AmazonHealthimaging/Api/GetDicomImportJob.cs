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
using AmazonHealthimaging.Requests.GetDicomImportJob;

namespace AmazonHealthimaging.Api;

public sealed class GetDicomImportJob
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal GetDicomImportJob(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get DICOMImport Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDicomImportJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDicomImportJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the import job properties to learn more about the job or job progress. The jobStatus refers to the execution of the import job. Therefore, an import job can return a jobStatus as COMPLETED even if validation issues are discovered during the import process. If a jobStatus returns as COMPLETED, we still recommend you review the output manifests written to S3, as they provide details on the success or failure of individual P10 object imports.
    /// </remarks>
    public Task<GetDicomImportJobResponse> GetDicomImportJobInvoke(GetDicomImportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/getDICOMImportJob/datastore/{datastoreId}/job/{jobId}"),
            [new TemplateParam("datastoreId", request.DatastoreId), new TemplateParam("jobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDicomImportJobResponse>(),
            GetDicomImportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
