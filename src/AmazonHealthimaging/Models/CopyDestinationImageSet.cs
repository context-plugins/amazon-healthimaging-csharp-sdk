using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record CopyDestinationImageSet
{
    /// <summary>
    /// The image set identifier for the destination image set.
    /// </summary>
    [JsonPropertyName("imageSetId")]
    public required string ImageSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The latest version identifier for the destination image set.
    /// </summary>
    [JsonPropertyName("latestVersionId")]
    public required string LatestVersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
