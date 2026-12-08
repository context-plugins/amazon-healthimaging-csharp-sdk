using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Enum;

namespace AmazonHealthimaging.Models.Enums;

/// <summary>
/// The image set state of the destination image set properties.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImageSetState>))]
public sealed class ImageSetState : OpenStringEnum<ImageSetState>
{
    private ImageSetState(string value) : base(value)
    {
    }

    public static readonly ImageSetState Active = new("ACTIVE");

    public static readonly ImageSetState Locked = new("LOCKED");

    public static readonly ImageSetState Deleted = new("DELETED");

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
