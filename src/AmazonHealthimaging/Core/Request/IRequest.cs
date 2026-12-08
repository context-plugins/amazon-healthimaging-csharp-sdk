using System.Net.Http;

namespace AmazonHealthimaging.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
