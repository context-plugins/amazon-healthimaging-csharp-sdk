using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Enum;

namespace AmazonHealthimaging.Models.Enums;

/// <summary>
/// The import job status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobStatusAwsHealthImagingStartDicomImportJobApi>))]
public sealed class JobStatusAwsHealthImagingStartDicomImportJobApi : OpenStringEnum<JobStatusAwsHealthImagingStartDicomImportJobApi>
{
    private JobStatusAwsHealthImagingStartDicomImportJobApi(string value) : base(value)
    {
    }

    public static readonly JobStatusAwsHealthImagingStartDicomImportJobApi Submitted = new("SUBMITTED");

    public static readonly JobStatusAwsHealthImagingStartDicomImportJobApi InProgress = new("IN_PROGRESS");

    public static readonly JobStatusAwsHealthImagingStartDicomImportJobApi Completed = new("COMPLETED");

    public static readonly JobStatusAwsHealthImagingStartDicomImportJobApi Failed = new("FAILED");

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
