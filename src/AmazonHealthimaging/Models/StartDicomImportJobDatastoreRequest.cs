using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record StartDicomImportJobDatastoreRequest
{
    /// <summary>
    /// The import job name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobName")]
    public string? JobName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that grants permission to access medical imaging resources.
    /// </summary>
    [JsonPropertyName("dataAccessRoleArn")]
    public required string DataAccessRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for API idempotency.
    /// </summary>
    [JsonPropertyName("clientToken")]
    public required string ClientToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The input prefix path for the S3 bucket that contains the DICOM files to be imported.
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
    /// The account ID of the source S3 bucket owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputOwnerAccountId")]
    public string? InputOwnerAccountId { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importConfiguration")]
    public ImportConfiguration? ImportConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
