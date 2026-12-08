using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record DicomStudyDateAndTime
{
    /// <summary>
    /// The DICOM study date provided in yyMMdd format.
    /// </summary>
    [JsonPropertyName("DICOMStudyDate")]
    public required string DicomStudyDate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The DICOM study time provided in HHmmss.FFFFFF format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMStudyTime")]
    public string? DicomStudyTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
