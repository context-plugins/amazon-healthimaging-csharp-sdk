using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Enum;

namespace AmazonHealthimaging.Models.Enums;

/// <summary>
/// The image set workflow status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImageSetWorkflowStatusVariantYxjkpu>))]
public sealed class ImageSetWorkflowStatusVariantYxjkpu : OpenStringEnum<ImageSetWorkflowStatusVariantYxjkpu>
{
    private ImageSetWorkflowStatusVariantYxjkpu(string value) : base(value)
    {
    }

    public static readonly ImageSetWorkflowStatusVariantYxjkpu Created = new("CREATED");

    public static readonly ImageSetWorkflowStatusVariantYxjkpu Copied = new("COPIED");

    public static readonly ImageSetWorkflowStatusVariantYxjkpu Copying = new("COPYING");

    public static readonly ImageSetWorkflowStatusVariantYxjkpu CopyingWithReadOnlyAccess = new(
        "COPYING_WITH_READ_ONLY_ACCESS");

    public static readonly ImageSetWorkflowStatusVariantYxjkpu CopyFailed = new("COPY_FAILED");

    public static readonly ImageSetWorkflowStatusVariantYxjkpu Updating = new("UPDATING");

    public static readonly ImageSetWorkflowStatusVariantYxjkpu UpdatingForStudyConsistency = new(
        "UPDATING_FOR_STUDY_CONSISTENCY");

    public static readonly ImageSetWorkflowStatusVariantYxjkpu Updated = new("UPDATED");

    public static readonly ImageSetWorkflowStatusVariantYxjkpu UpdateFailed = new("UPDATE_FAILED");

    public static readonly ImageSetWorkflowStatusVariantYxjkpu Deleting = new("DELETING");

    public static readonly ImageSetWorkflowStatusVariantYxjkpu Deleted = new("DELETED");

    public static readonly ImageSetWorkflowStatusVariantYxjkpu Importing = new("IMPORTING");

    public static readonly ImageSetWorkflowStatusVariantYxjkpu Imported = new("IMPORTED");

    public static readonly ImageSetWorkflowStatusVariantYxjkpu ImportFailed = new("IMPORT_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onCopied,
        Func<TResult> onCopying,
        Func<TResult> onCopyingWithReadOnlyAccess,
        Func<TResult> onCopyFailed,
        Func<TResult> onUpdating,
        Func<TResult> onUpdatingForStudyConsistency,
        Func<TResult> onUpdated,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onImporting,
        Func<TResult> onImported,
        Func<TResult> onImportFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Copied => onCopied(),
            _ when this == Copying => onCopying(),
            _ when this == CopyingWithReadOnlyAccess => onCopyingWithReadOnlyAccess(),
            _ when this == CopyFailed => onCopyFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdatingForStudyConsistency => onUpdatingForStudyConsistency(),
            _ when this == Updated => onUpdated(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Importing => onImporting(),
            _ when this == Imported => onImported(),
            _ when this == ImportFailed => onImportFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onCopied,
        Action onCopying,
        Action onCopyingWithReadOnlyAccess,
        Action onCopyFailed,
        Action onUpdating,
        Action onUpdatingForStudyConsistency,
        Action onUpdated,
        Action onUpdateFailed,
        Action onDeleting,
        Action onDeleted,
        Action onImporting,
        Action onImported,
        Action onImportFailed,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Copied) onCopied();
        else if (this == Copying) onCopying();
        else if (this == CopyingWithReadOnlyAccess) onCopyingWithReadOnlyAccess();
        else if (this == CopyFailed) onCopyFailed();
        else if (this == Updating) onUpdating();
        else if (this == UpdatingForStudyConsistency) onUpdatingForStudyConsistency();
        else if (this == Updated) onUpdated();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Importing) onImporting();
        else if (this == Imported) onImported();
        else if (this == ImportFailed) onImportFailed();
        else otherwise(Value);
    }
}
