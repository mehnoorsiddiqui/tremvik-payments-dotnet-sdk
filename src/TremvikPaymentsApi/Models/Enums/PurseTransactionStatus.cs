using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PurseTransactionStatus>))]
public sealed class PurseTransactionStatus : OpenStringEnum<PurseTransactionStatus>
{
    private PurseTransactionStatus(string value) : base(value)
    {
    }

    public static readonly PurseTransactionStatus Pending = new("pending");

    public static readonly PurseTransactionStatus Completed = new("completed");

    public static readonly PurseTransactionStatus Canceled = new("canceled");

    public static readonly PurseTransactionStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onCompleted,
        Func<TResult> onCanceled,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Completed => onCompleted(),
            _ when this == Canceled => onCanceled(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onCompleted,
        Action onCanceled,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Completed) onCompleted();
        else if (this == Canceled) onCanceled();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
