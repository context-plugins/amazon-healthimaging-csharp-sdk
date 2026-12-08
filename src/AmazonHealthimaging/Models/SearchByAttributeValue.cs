using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record SearchByAttributeValue
{
    /// <summary>
    /// The patient ID input for search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMPatientId")]
    public string? DicomPatientId { get; init; }

    /// <summary>
    /// The DICOM accession number for search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMAccessionNumber")]
    public string? DicomAccessionNumber { get; init; }

    /// <summary>
    /// The DICOM study ID for search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMStudyId")]
    public string? DicomStudyId { get; init; }

    /// <summary>
    /// The DICOM study instance UID for search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMStudyInstanceUID")]
    public string? DicomStudyInstanceUid { get; init; }

    /// <summary>
    /// The Series Instance UID input for search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMSeriesInstanceUID")]
    public string? DicomSeriesInstanceUid { get; init; }

    /// <summary>
    /// The created at time of the image set provided for search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp input for search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMStudyDateAndTime")]
    public DicomStudyDateAndTime? DicomStudyDateAndTime { get; init; }

    /// <summary>
    /// The primary image set flag provided for search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPrimary")]
    public bool? IsPrimary { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
