using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status of the completed occurrence.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OccurrenceStatus>))]
public sealed class OccurrenceStatus : OpenStringEnum<OccurrenceStatus>
{
    private OccurrenceStatus(string value) : base(value)
    {
    }

    public static readonly OccurrenceStatus Pending = new("pending");

    public static readonly OccurrenceStatus Failed = new("failed");

    public static readonly OccurrenceStatus Completed = new("completed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onFailed, Action onCompleted, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
