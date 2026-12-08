using AmazonHealthimaging.Core;
using AmazonHealthimaging.Core.Authentication;
using AmazonHealthimaging.Core.Authentication.ApiKey;

namespace AmazonHealthimaging;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonHealthimagingClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_HEALTHIMAGING_SIGV4"));
    }
}
