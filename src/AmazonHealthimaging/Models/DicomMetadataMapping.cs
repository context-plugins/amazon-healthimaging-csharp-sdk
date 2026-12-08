using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record DicomMetadataMapping
{
    /// <summary>
    /// The Study Instance UID that identifies the study.
    /// </summary>
    [JsonPropertyName("studyInstanceUID")]
    public required string StudyInstanceUid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Series Instance UID that identifies the series. This parameter is optional because the mapping might be at the study level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seriesInstanceUID")]
    public string? SeriesInstanceUid { get; init; }

    /// <summary>
    /// The path to the JSON metadata file relative to inputS3Uri.
    /// </summary>
    [JsonPropertyName("metadataFilePath")]
    public required string MetadataFilePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
