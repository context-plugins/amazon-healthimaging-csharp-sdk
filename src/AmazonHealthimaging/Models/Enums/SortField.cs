using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Enum;

namespace AmazonHealthimaging.Models.Enums;

/// <summary>
/// The sort field for search criteria.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortField>))]
public sealed class SortField : OpenStringEnum<SortField>
{
    private SortField(string value) : base(value)
    {
    }

    public static readonly SortField UpdatedAt = new("updatedAt");

    public static readonly SortField CreatedAt = new("createdAt");

    public static readonly SortField DicomStudyDateAndTime = new("DICOMStudyDateAndTime");

    public TResult Match<TResult>(Func<TResult> onUpdatedAt,
        Func<TResult> onCreatedAt,
        Func<TResult> onDicomStudyDateAndTime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UpdatedAt => onUpdatedAt(),
            _ when this == CreatedAt => onCreatedAt(),
            _ when this == DicomStudyDateAndTime => onDicomStudyDateAndTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpdatedAt, Action onCreatedAt, Action onDicomStudyDateAndTime, Action<string> otherwise)
    {
        if (this == UpdatedAt) onUpdatedAt();
        else if (this == CreatedAt) onCreatedAt();
        else if (this == DicomStudyDateAndTime) onDicomStudyDateAndTime();
        else otherwise(Value);
    }
}
