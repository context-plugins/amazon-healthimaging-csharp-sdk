using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Enum;

namespace AmazonHealthimaging.Models.Enums;

/// <summary>
/// The storage tier of the image set.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageTier>))]
public sealed class StorageTier : OpenStringEnum<StorageTier>
{
    private StorageTier(string value) : base(value)
    {
    }

    public static readonly StorageTier FrequentAccess = new("FREQUENT_ACCESS");

    public static readonly StorageTier ArchiveInstantAccess = new("ARCHIVE_INSTANT_ACCESS");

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
