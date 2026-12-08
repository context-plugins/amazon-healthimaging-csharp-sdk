using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;
using AmazonHealthimaging.Models.Enums;

namespace AmazonHealthimaging.Models;

public record DatastoreSummary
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
    /// The data store name.
    /// </summary>
    [JsonPropertyName("datastoreName")]
    public required string DatastoreName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data store status.
    /// </summary>
    [JsonPropertyName("datastoreStatus")]
    public required DatastoreStatus DatastoreStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datastoreArn")]
    public string? DatastoreArn { get; init; }

    /// <summary>
    /// The timestamp when the data store was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the data store was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
