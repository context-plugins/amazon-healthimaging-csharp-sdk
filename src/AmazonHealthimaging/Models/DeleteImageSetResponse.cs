using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;
using AmazonHealthimaging.Models.Enums;

namespace AmazonHealthimaging.Models;

public record DeleteImageSetResponse
{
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
    /// The image set identifier.
    /// </summary>
    [JsonPropertyName("imageSetId")]
    public required string ImageSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The image set state.
    /// </summary>
    [JsonPropertyName("imageSetState")]
    public required ImageSetStateVariantEsibld ImageSetState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The image set workflow status.
    /// </summary>
    [JsonPropertyName("imageSetWorkflowStatus")]
    public required ImageSetWorkflowStatusVariantYxjkpu ImageSetWorkflowStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
