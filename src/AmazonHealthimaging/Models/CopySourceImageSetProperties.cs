using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;
using AmazonHealthimaging.Models.Enums;

namespace AmazonHealthimaging.Models;

public record CopySourceImageSetProperties
{
    /// <summary>
    /// The image set identifier for the copied source image set.
    /// </summary>
    [JsonPropertyName("imageSetId")]
    public required string ImageSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The latest version identifier for the copied source image set.
    /// </summary>
    [JsonPropertyName("latestVersionId")]
    public required string LatestVersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The image set state of the copied source image set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageSetState")]
    public ImageSetStateCopySourceImageSetProperties? ImageSetState { get; init; }

    /// <summary>
    /// The workflow status of the copied source image set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageSetWorkflowStatus")]
    public ImageSetWorkflowStatusCopySourceImageSetProperties? ImageSetWorkflowStatus { get; init; }

    /// <summary>
    /// The timestamp when the source image set properties were created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the source image set properties were updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) assigned to the source image set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageSetArn")]
    public string? ImageSetArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
