using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;
using AmazonHealthimaging.Models.Enums;

namespace AmazonHealthimaging.Models;

public record DicomImportJobProperties
{
    /// <summary>
    /// The import job identifier.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The import job name.
    /// </summary>
    [JsonPropertyName("jobName")]
    public required string JobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The filters for listing import jobs based on status.
    /// </summary>
    [JsonPropertyName("jobStatus")]
    public required JobStatus JobStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data store identifier.
    /// </summary>
    [JsonPropertyName("datastoreId")]
    public required string DatastoreId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) that grants permissions to access medical imaging resources.
    /// </summary>
    [JsonPropertyName("dataAccessRoleArn")]
    public required string DataAccessRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when the import job was ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endedAt")]
    public DateTimeOffset? EndedAt { get; init; }

    /// <summary>
    /// The timestamp for when the import job was submitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submittedAt")]
    public DateTimeOffset? SubmittedAt { get; init; }

    /// <summary>
    /// The input prefix path for the S3 bucket that contains the DICOM P10 files to be imported.
    /// </summary>
    [JsonPropertyName("inputS3Uri")]
    public required string InputS3Uri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The output prefix of the S3 bucket to upload the results of the DICOM import job.
    /// </summary>
    [JsonPropertyName("outputS3Uri")]
    public required string OutputS3Uri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The error message thrown if an import job fails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importConfiguration")]
    public ImportConfiguration? ImportConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
