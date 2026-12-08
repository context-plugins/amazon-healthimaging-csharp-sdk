using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Enum;

namespace AmazonHealthimaging.Models.Enums;

/// <summary>
/// The image set's storage tier.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageTierImageSetsMetadataSummary>))]
public sealed class StorageTierImageSetsMetadataSummary : OpenStringEnum<StorageTierImageSetsMetadataSummary>
{
    private StorageTierImageSetsMetadataSummary(string value) : base(value)
    {
    }

    public static readonly StorageTierImageSetsMetadataSummary FrequentAccess = new("FREQUENT_ACCESS");

    public static readonly StorageTierImageSetsMetadataSummary ArchiveInstantAccess = new("ARCHIVE_INSTANT_ACCESS");

    public TResult Match<TResult>(Func<TResult> onFrequentAccess,
        Func<TResult> onArchiveInstantAccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FrequentAccess => onFrequentAccess(),
            _ when this == ArchiveInstantAccess => onArchiveInstantAccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onFrequentAccess, Action onArchiveInstantAccess, Action<string> otherwise)
    {
        if (this == FrequentAccess) onFrequentAccess();
        else if (this == ArchiveInstantAccess) onArchiveInstantAccess();
        else otherwise(Value);
    }
}
