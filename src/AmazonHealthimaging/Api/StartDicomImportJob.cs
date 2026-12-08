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
using AmazonHealthimaging.Requests.StartDicomImportJob;

namespace AmazonHealthimaging.Api;

public sealed class StartDicomImportJob
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal StartDicomImportJob(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Start DICOMImport Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartDicomImportJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartDicomImportJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Start importing bulk data into an ACTIVE data store. The import job imports DICOM P10 files or enhances existing DICOM files with JSON metadata. The importConfiguration parameter specifies the import type. The data is found in the S3 prefix specified by the inputS3Uri parameter. The import job stores processing results in the file specified by the outputS3Uri parameter.
    /// </remarks>
    public Task<StartDicomImportJobResponse> StartDicomImportJobInvoke(StartDicomImportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/startDICOMImportJob/datastore/{datastoreId}"),
            [new TemplateParam("datastoreId", request.DatastoreId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartDicomImportJobResponse>(),
            StartDicomImportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
