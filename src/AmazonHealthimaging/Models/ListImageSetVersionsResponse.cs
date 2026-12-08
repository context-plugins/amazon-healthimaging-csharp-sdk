using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Extensions;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record ListImageSetVersionsResponse
{
    /// <summary>
    /// Lists all properties associated with an image set.
    /// </summary>
    [JsonPropertyName("imageSetPropertiesList")]
    public required IReadOnlyList<ImageSetProperties> ImageSetPropertiesList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The pagination token used to retrieve the list of image set versions on the next page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListImageSetVersionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ImageSetPropertiesList.ValueEquals(other.ImageSetPropertiesList)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ImageSetPropertiesList);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
