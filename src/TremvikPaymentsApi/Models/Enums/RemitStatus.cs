using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RemitStatus>))]
public sealed class RemitStatus : OpenStringEnum<RemitStatus>
{
    private RemitStatus(string value) : base(value)
    {
    }

    public static readonly RemitStatus Accruing = new("accruing");

    public static readonly RemitStatus ActionRequired = new("action-required");

    public static readonly RemitStatus Canceled = new("canceled");

    public static readonly RemitStatus Closed = new("closed");

    public static readonly RemitStatus Failed = new("failed");

    public static readonly RemitStatus Paid = new("paid");

    public TResult Match<TResult>(Func<TResult> onAccruing,
        Func<TResult> onActionRequired,
        Func<TResult> onCanceled,
        Func<TResult> onClosed,
        Func<TResult> onFailed,
        Func<TResult> onPaid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Accruing => onAccruing(),
            _ when this == ActionRequired => onActionRequired(),
            _ when this == Canceled => onCanceled(),
            _ when this == Closed => onClosed(),
            _ when this == Failed => onFailed(),
            _ when this == Paid => onPaid(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccruing,
        Action onActionRequired,
        Action onCanceled,
        Action onClosed,
        Action onFailed,
        Action onPaid,
        Action<string> otherwise)
    {
        if (this == Accruing) onAccruing();
        else if (this == ActionRequired) onActionRequired();
        else if (this == Canceled) onCanceled();
        else if (this == Closed) onClosed();
        else if (this == Failed) onFailed();
        else if (this == Paid) onPaid();
        else otherwise(Value);
    }
}
