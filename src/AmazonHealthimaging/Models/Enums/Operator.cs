using System;
using System.Text.Json.Serialization;
using AmazonHealthimaging.Core.Enum;

namespace AmazonHealthimaging.Models.Enums;

/// <summary>
/// The search filter operator for imageSetDateTime.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Operator>))]
public sealed class Operator : OpenStringEnum<Operator>
{
    private Operator(string value) : base(value)
    {
    }

    public static readonly Operator Equal = new("EQUAL");

    public static readonly Operator Between = new("BETWEEN");

    public TResult Match<TResult>(Func<TResult> onEqual, Func<TResult> onBetween, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Equal => onEqual(),
            _ when this == Between => onBetween(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqual, Action onBetween, Action<string> otherwise)
    {
        if (this == Equal) onEqual();
        else if (this == Between) onBetween();
        else otherwise(Value);
    }
}
