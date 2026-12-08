using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Enum;

namespace AmazonHealthimaging.Models.Enums;

/// <summary>
/// The data store status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DatastoreStatus>))]
public sealed class DatastoreStatus : OpenStringEnum<DatastoreStatus>
{
    private DatastoreStatus(string value) : base(value)
    {
    }

    public static readonly DatastoreStatus Creating = new("CREATING");

    public static readonly DatastoreStatus CreateFailed = new("CREATE_FAILED");

    public static readonly DatastoreStatus Active = new("ACTIVE");

    public static readonly DatastoreStatus Deleting = new("DELETING");

    public static readonly DatastoreStatus Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreateFailed,
        Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreateFailed,
        Action onActive,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
