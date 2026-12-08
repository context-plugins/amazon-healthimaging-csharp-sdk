using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record CopySourceImageSetInformation
{
    /// <summary>
    /// The latest version identifier for the source image set.
    /// </summary>
    [JsonPropertyName("latestVersionId")]
    public required string LatestVersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMCopies")]
    public MetadataCopies? DicomCopies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
