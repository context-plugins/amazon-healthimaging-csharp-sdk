using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Extensions;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record ListDatastoresResponse
{
    /// <summary>
    /// The list of summaries of data stores.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datastoreSummaries")]
    public IReadOnlyList<DatastoreSummary>? DatastoreSummaries { get; init; }

    /// <summary>
    /// The pagination token used to retrieve the list of data stores on the next page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDatastoresResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatastoreSummaries.ValueEquals(other.DatastoreSummaries)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatastoreSummaries);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
