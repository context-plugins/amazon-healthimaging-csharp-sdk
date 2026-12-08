using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Extensions;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record SearchCriteria
{
    /// <summary>
    /// The filters for the search criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public IReadOnlyList<SearchFilter>? Filters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sort")]
    public Sort? Sort { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Filters.ValueEquals(other.Filters)
            && Sort.ValueEquals(other.Sort)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Filters);
        hash.AddValue(Sort);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
