using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status of a payment.
/// <para>
/// <c>settled</c> is the final status of a successful card payment, one paid from a <c>card-payment</c>, <c>card-present-payment</c>, <c>apple-pay</c> or <c>google-pay</c> payment method: those end as <c>settled</c>, never <c>completed</c>. Other payments still end as <c>completed</c>.
/// </para>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentStatus>))]
public sealed class PaymentStatus : OpenStringEnum<PaymentStatus>
{
    private PaymentStatus(string value) : base(value)
    {
    }

    public static readonly PaymentStatus Created = new("created");

    public static readonly PaymentStatus Pending = new("pending");

    public static readonly PaymentStatus Completed = new("completed");

    public static readonly PaymentStatus Settled = new("settled");

    public static readonly PaymentStatus Failed = new("failed");

    public static readonly PaymentStatus Reversed = new("reversed");

    public static readonly PaymentStatus Queued = new("queued");

    public static readonly PaymentStatus AwaitingCapture = new("awaiting-capture");

    public static readonly PaymentStatus Canceled = new("canceled");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onPending,
        Func<TResult> onCompleted,
        Func<TResult> onSettled,
        Func<TResult> onFailed,
        Func<TResult> onReversed,
        Func<TResult> onQueued,
        Func<TResult> onAwaitingCapture,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Pending => onPending(),
            _ when this == Completed => onCompleted(),
            _ when this == Settled => onSettled(),
            _ when this == Failed => onFailed(),
            _ when this == Reversed => onReversed(),
            _ when this == Queued => onQueued(),
            _ when this == AwaitingCapture => onAwaitingCapture(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onPending,
        Action onCompleted,
        Action onSettled,
        Action onFailed,
        Action onReversed,
        Action onQueued,
        Action onAwaitingCapture,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Pending) onPending();
        else if (this == Completed) onCompleted();
        else if (this == Settled) onSettled();
        else if (this == Failed) onFailed();
        else if (this == Reversed) onReversed();
        else if (this == Queued) onQueued();
        else if (this == AwaitingCapture) onAwaitingCapture();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
