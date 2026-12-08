using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record CopyImageSetResponse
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

    [JsonPropertyName("sourceImageSetProperties")]
    public required CopySourceImageSetProperties SourceImageSetProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("destinationImageSetProperties")]
    public required CopyDestinationImageSetProperties DestinationImageSetProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
