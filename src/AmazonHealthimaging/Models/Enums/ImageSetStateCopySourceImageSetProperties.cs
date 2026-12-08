using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Enum;

namespace AmazonHealthimaging.Models.Enums;

/// <summary>
/// The image set state of the copied source image set.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImageSetStateCopySourceImageSetProperties>))]
public sealed class ImageSetStateCopySourceImageSetProperties : OpenStringEnum<ImageSetStateCopySourceImageSetProperties>
{
    private ImageSetStateCopySourceImageSetProperties(string value) : base(value)
    {
    }

    public static readonly ImageSetStateCopySourceImageSetProperties Active = new("ACTIVE");

    public static readonly ImageSetStateCopySourceImageSetProperties Locked = new("LOCKED");

    public static readonly ImageSetStateCopySourceImageSetProperties Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onLocked,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Locked => onLocked(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onLocked, Action onDeleted, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Locked) onLocked();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
