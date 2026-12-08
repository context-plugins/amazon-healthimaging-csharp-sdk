using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Enum;

namespace AmazonHealthimaging.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<JobStatusListDicomImportJobs>))]
public sealed class JobStatusListDicomImportJobs : OpenStringEnum<JobStatusListDicomImportJobs>
{
    private JobStatusListDicomImportJobs(string value) : base(value)
    {
    }

    public static readonly JobStatusListDicomImportJobs Submitted = new("SUBMITTED");

    public static readonly JobStatusListDicomImportJobs InProgress = new("IN_PROGRESS");

    public static readonly JobStatusListDicomImportJobs Completed = new("COMPLETED");

    public static readonly JobStatusListDicomImportJobs Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
