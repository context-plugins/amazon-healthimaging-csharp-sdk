using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Enum;

namespace AmazonHealthimaging.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DatastoreStatusListDatastores>))]
public sealed class DatastoreStatusListDatastores : OpenStringEnum<DatastoreStatusListDatastores>
{
    private DatastoreStatusListDatastores(string value) : base(value)
    {
    }

    public static readonly DatastoreStatusListDatastores Creating = new("CREATING");

    public static readonly DatastoreStatusListDatastores CreateFailed = new("CREATE_FAILED");

    public static readonly DatastoreStatusListDatastores Active = new("ACTIVE");

    public static readonly DatastoreStatusListDatastores Deleting = new("DELETING");

    public static readonly DatastoreStatusListDatastores Deleted = new("DELETED");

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
