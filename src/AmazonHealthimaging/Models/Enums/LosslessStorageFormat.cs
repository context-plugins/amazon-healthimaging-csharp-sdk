using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Enum;

namespace AmazonHealthimaging.Models.Enums;

/// <summary>
/// The datastore's lossless storage format.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LosslessStorageFormat>))]
public sealed class LosslessStorageFormat : OpenStringEnum<LosslessStorageFormat>
{
    private LosslessStorageFormat(string value) : base(value)
    {
    }

    public static readonly LosslessStorageFormat Htj2K = new("HTJ2K");

    public static readonly LosslessStorageFormat Jpeg2000Lossless = new("JPEG_2000_LOSSLESS");

    public TResult Match<TResult>(Func<TResult> onHtj2K,
        Func<TResult> onJpeg2000Lossless,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Htj2K => onHtj2K(),
            _ when this == Jpeg2000Lossless => onJpeg2000Lossless(),
            _ => otherwise(Value)
        };

    public void Match(Action onHtj2K, Action onJpeg2000Lossless, Action<string> otherwise)
    {
        if (this == Htj2K) onHtj2K();
        else if (this == Jpeg2000Lossless) onJpeg2000Lossless();
        else otherwise(Value);
    }
}
