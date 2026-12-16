using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status of a transaction within the Realtime lifecycle.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RealtimeTransactionStatus>))]
public sealed class RealtimeTransactionStatus : OpenStringEnum<RealtimeTransactionStatus>
{
    private RealtimeTransactionStatus(string value) : base(value)
    {
    }

    public static readonly RealtimeTransactionStatus Initiated = new("initiated");

    public static readonly RealtimeTransactionStatus Completed = new("completed");

    public static readonly RealtimeTransactionStatus Failed = new("failed");

    public static readonly RealtimeTransactionStatus AcceptedWithoutPosting = new("accepted-without-posting");

    public TResult Match<TResult>(Func<TResult> onInitiated,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onAcceptedWithoutPosting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initiated => onInitiated(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == AcceptedWithoutPosting => onAcceptedWithoutPosting(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiated,
        Action onCompleted,
        Action onFailed,
        Action onAcceptedWithoutPosting,
        Action<string> otherwise)
    {
        if (this == Initiated) onInitiated();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == AcceptedWithoutPosting) onAcceptedWithoutPosting();
        else otherwise(Value);
    }
}
