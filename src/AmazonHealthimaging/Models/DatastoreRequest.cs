using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Extensions;
using AmazonHealthimaging.Core.Models;
using AmazonHealthimaging.Models.Enums;

namespace AmazonHealthimaging.Models;

public record DatastoreRequest
{
    /// <summary>
    /// The data store name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datastoreName")]
    public string? DatastoreName { get; init; }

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
    /// The tags provided when creating a data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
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
    /// The lossless storage format for the datastore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("losslessStorageFormat")]
    public LosslessStorageFormatDatastoreRequest? LosslessStorageFormat { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DatastoreRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatastoreName.ValueEquals(other.DatastoreName)
            && ClientToken.ValueEquals(other.ClientToken)
            && Tags.ValueEquals(other.Tags)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && LambdaAuthorizerArn.ValueEquals(other.LambdaAuthorizerArn)
            && LosslessStorageFormat.ValueEquals(other.LosslessStorageFormat)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatastoreName);
        hash.AddValue(ClientToken);
        hash.AddValue(Tags);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(LambdaAuthorizerArn);
        hash.AddValue(LosslessStorageFormat);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
