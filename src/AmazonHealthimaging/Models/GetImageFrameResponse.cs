using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record GetImageFrameResponse
{
    /// <summary>
    /// The blob containing the aggregated image frame information.
    /// </summary>
    [JsonPropertyName("imageFrameBlob")]
    public required string ImageFrameBlob
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format in which the image frame information is returned to the customer. Default is application/octet-stream. If the stored transfer syntax is 1.2.840.10008.1.2.1, the returned contentType is application/octet-stream. If the stored transfer syntax is 1.2.840.10008.1.2.4.50, the returned contentType is image/jpeg. If the stored transfer syntax is 1.2.840.10008.1.2.4.91, the returned contentType is image/j2c. If the stored transfer syntax is MPEG2, 1.2.840.10008.1.2.4.100, 1.2.840.10008.1.2.4.100.1, 1.2.840.10008.1.2.4.101, or 1.2.840.10008.1.2.4.101.1, the returned contentType is video/mpeg
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentType")]
    public string? ContentType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
