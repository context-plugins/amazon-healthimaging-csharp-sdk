using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record GetImageSetMetadataResponse
{
    /// <summary>
    /// The blob containing the aggregated metadata information for the image set.
    /// </summary>
    [JsonPropertyName("imageSetMetadataBlob")]
    public required string ImageSetMetadataBlob
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format in which the study metadata is returned to the customer. Default is text/plain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentType")]
    public string? ContentType { get; init; }

    /// <summary>
    /// The compression format in which image set metadata attributes are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentEncoding")]
    public string? ContentEncoding { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
