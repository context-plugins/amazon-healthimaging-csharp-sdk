using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ImportConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dicomJsonMetadataImportConfiguration")]
    public DicomJsonMetadataImportConfiguration? DicomJsonMetadataImportConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
