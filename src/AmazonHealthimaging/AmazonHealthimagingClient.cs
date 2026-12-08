using System.Net.Http;
using AmazonHealthimaging.Api;
using AmazonHealthimaging.Core;
using AmazonHealthimaging.Core.Configuration;
using AmazonHealthimaging.Core.Logging;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Health Imaging. 12 operation(s).
/// </summary>
public sealed class AmazonHealthimagingClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonHealthimagingClient(HttpClient httpClient, AmazonHealthimagingClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonHealthimagingClient/2023-07-19 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2023-07-19"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_HEALTHIMAGING_LOG"),
            "AmazonHealthimagingClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Datastore Datastore => field ??= new Datastore(_rawClient, _server, _auth);

    public GetDicomImportJob GetDicomImportJob => field ??= new GetDicomImportJob(_rawClient, _server, _auth);

    public ListDicomImportJobs ListDicomImportJobs => field ??= new ListDicomImportJobs(_rawClient, _server, _auth);

    public StartDicomImportJob StartDicomImportJob => field ??= new StartDicomImportJob(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
