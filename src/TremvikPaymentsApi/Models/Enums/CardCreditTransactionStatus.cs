using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status of a card-credit transaction.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardCreditTransactionStatus>))]
public sealed class CardCreditTransactionStatus : OpenStringEnum<CardCreditTransactionStatus>
{
    private CardCreditTransactionStatus(string value) : base(value)
    {
    }

    public static readonly CardCreditTransactionStatus Initiated = new("initiated");

    public static readonly CardCreditTransactionStatus Deferred = new("deferred");

    public static readonly CardCreditTransactionStatus Canceled = new("canceled");

    public static readonly CardCreditTransactionStatus Failed = new("failed");

    public static readonly CardCreditTransactionStatus Completed = new("completed");

    public TResult Match<TResult>(Func<TResult> onInitiated,
        Func<TResult> onDeferred,
        Func<TResult> onCanceled,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initiated => onInitiated(),
            _ when this == Deferred => onDeferred(),
            _ when this == Canceled => onCanceled(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiated,
        Action onDeferred,
        Action onCanceled,
        Action onFailed,
        Action onCompleted,
        Action<string> otherwise)
    {
        if (this == Initiated) onInitiated();
        else if (this == Deferred) onDeferred();
        else if (this == Canceled) onCanceled();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
