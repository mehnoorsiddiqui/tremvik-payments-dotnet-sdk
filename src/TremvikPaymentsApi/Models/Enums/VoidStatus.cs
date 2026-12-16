using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// State of a void: <c>pending</c> while it is processed, <c>completed</c> once the payment is voided, <c>failed</c> if it could not be voided (for example because the payment had already settled).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VoidStatus>))]
public sealed class VoidStatus : OpenStringEnum<VoidStatus>
{
    private VoidStatus(string value) : base(value)
    {
    }

    public static readonly VoidStatus Pending = new("pending");

    public static readonly VoidStatus Completed = new("completed");

    public static readonly VoidStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
