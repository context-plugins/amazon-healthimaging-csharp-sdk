using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Models;
using AmazonHealthimaging.Models.Enums;

namespace AmazonHealthimaging.Models;

public record Sort
{
    /// <summary>
    /// The sort order for search criteria.
    /// </summary>
    [JsonPropertyName("sortOrder")]
    public required SortOrder SortOrder
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The sort field for search criteria.
    /// </summary>
    [JsonPropertyName("sortField")]
    public required SortField SortField
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
