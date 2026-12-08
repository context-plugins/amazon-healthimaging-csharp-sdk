using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;
using AmazonHealthimaging.Models.Enums;

namespace AmazonHealthimaging.Models;

public record DatastoreProperties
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
    /// The Amazon Resource Name (ARN) assigned to the Key Management Service (KMS) key for accessing encrypted data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    /// <summary>
    /// The ARN of the authorizer's Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaAuthorizerArn")]
    public string? LambdaAuthorizerArn { get; init; }

    /// <summary>
    /// The datastore's lossless storage format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("losslessStorageFormat")]
    public LosslessStorageFormat? LosslessStorageFormat { get; init; }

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
