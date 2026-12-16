using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// State of a refund: <c>created</c> and <c>pending</c> while it is in progress, <c>completed</c> once the funds are on their way back to the cardholder, <c>failed</c> if it could not be made.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RefundStatus>))]
public sealed class RefundStatus : OpenStringEnum<RefundStatus>
{
    private RefundStatus(string value) : base(value)
    {
    }

    public static readonly RefundStatus Created = new("created");

    public static readonly RefundStatus Pending = new("pending");

    public static readonly RefundStatus Completed = new("completed");

    public static readonly RefundStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onPending,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Pending => onPending(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated, Action onPending, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Pending) onPending();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
