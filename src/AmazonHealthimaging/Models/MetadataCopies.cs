using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record MetadataCopies
{
    /// <summary>
    /// The JSON string used to specify a subset of SOP Instances to copy from source to destination image set.
    /// </summary>
    [JsonPropertyName("copiableAttributes")]
    public required string CopiableAttributes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
