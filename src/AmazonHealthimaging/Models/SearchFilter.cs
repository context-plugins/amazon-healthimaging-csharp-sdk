using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Extensions;
using AmazonHealthimaging.Core.Models;
using AmazonHealthimaging.Models.Enums;

namespace AmazonHealthimaging.Models;

public record SearchFilter
{
    /// <summary>
    /// The search filter values.
    /// </summary>
    [JsonPropertyName("values")]
    public required IReadOnlyList<SearchByAttributeValue> Values
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The search filter operator for imageSetDateTime.
    /// </summary>
    [JsonPropertyName("operator")]
    public required Operator Operator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Values.ValueEquals(other.Values)
            && Operator.ValueEquals(other.Operator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Values);
        hash.AddValue(Operator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
