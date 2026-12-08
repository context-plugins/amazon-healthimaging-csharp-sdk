using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Extensions;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Models;

public record DicomJsonMetadataImportConfiguration
{
    /// <summary>
    /// Maps DCM files to their metadata.
    /// </summary>
    [JsonPropertyName("dicomMetadataMappings")]
    public required IReadOnlyList<DicomMetadataMapping> DicomMetadataMappings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DicomJsonMetadataImportConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DicomMetadataMappings.ValueEquals(other.DicomMetadataMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DicomMetadataMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
