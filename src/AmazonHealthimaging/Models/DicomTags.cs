using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record DicomTags
{
    /// <summary>
    /// The unique identifier for a patient in a DICOM Study.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMPatientId")]
    public string? DicomPatientId { get; init; }

    /// <summary>
    /// The patient name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMPatientName")]
    public string? DicomPatientName { get; init; }

    /// <summary>
    /// The patient birth date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMPatientBirthDate")]
    public string? DicomPatientBirthDate { get; init; }

    /// <summary>
    /// The patient sex.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMPatientSex")]
    public string? DicomPatientSex { get; init; }

    /// <summary>
    /// The DICOM provided identifier for the Study Instance UID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMStudyInstanceUID")]
    public string? DicomStudyInstanceUid { get; init; }

    /// <summary>
    /// The DICOM provided identifier for the Study ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMStudyId")]
    public string? DicomStudyId { get; init; }

    /// <summary>
    /// The DICOM provided Study Description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMStudyDescription")]
    public string? DicomStudyDescription { get; init; }

    /// <summary>
    /// The total number of series in the DICOM study.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMNumberOfStudyRelatedSeries")]
    public int? DicomNumberOfStudyRelatedSeries { get; init; }

    /// <summary>
    /// The total number of instances in the DICOM study.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMNumberOfStudyRelatedInstances")]
    public int? DicomNumberOfStudyRelatedInstances { get; init; }

    /// <summary>
    /// The accession number for the DICOM study.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMAccessionNumber")]
    public string? DicomAccessionNumber { get; init; }

    /// <summary>
    /// The DICOM provided identifier for the Series Instance UID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMSeriesInstanceUID")]
    public string? DicomSeriesInstanceUid { get; init; }

    /// <summary>
    /// The DICOM provided identifier for the series Modality.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMSeriesModality")]
    public string? DicomSeriesModality { get; init; }

    /// <summary>
    /// The DICOM provided identifier for the series Body Part Examined.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMSeriesBodyPart")]
    public string? DicomSeriesBodyPart { get; init; }

    /// <summary>
    /// The DICOM provided identifier for the Series Number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMSeriesNumber")]
    public int? DicomSeriesNumber { get; init; }

    /// <summary>
    /// The study date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMStudyDate")]
    public string? DicomStudyDate { get; init; }

    /// <summary>
    /// The study time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DICOMStudyTime")]
    public string? DicomStudyTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
