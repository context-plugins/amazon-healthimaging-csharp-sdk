using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record DicomUpdates
{
    /// <summary>
    /// The DICOM tags to be removed from ImageSetMetadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("removableAttributes")]
    public string? RemovableAttributes { get; init; }

    /// <summary>
    /// The DICOM tags that need to be updated in ImageSetMetadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatableAttributes")]
    public string? UpdatableAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
