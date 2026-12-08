using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record GetDatastoreResponse
{
    [JsonPropertyName("datastoreProperties")]
    public required DatastoreProperties DatastoreProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
