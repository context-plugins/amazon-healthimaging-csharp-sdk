using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record ImageFrameInformation
{
    /// <summary>
    /// The image frame (pixel data) identifier.
    /// </summary>
    [JsonPropertyName("imageFrameId")]
    public required string ImageFrameId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
