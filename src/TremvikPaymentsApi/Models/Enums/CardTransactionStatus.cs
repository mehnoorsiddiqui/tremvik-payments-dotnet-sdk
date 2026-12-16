using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status of a transaction within the card payment lifecycle.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardTransactionStatus>))]
public sealed class CardTransactionStatus : OpenStringEnum<CardTransactionStatus>
{
    private CardTransactionStatus(string value) : base(value)
    {
    }

    public static readonly CardTransactionStatus Initiated = new("initiated");

    public static readonly CardTransactionStatus Confirmed = new("confirmed");

    public static readonly CardTransactionStatus Canceled = new("canceled");

    public static readonly CardTransactionStatus Settled = new("settled");

    public static readonly CardTransactionStatus Failed = new("failed");

    public static readonly CardTransactionStatus Completed = new("completed");

    public static readonly CardTransactionStatus ClearedExternally = new("cleared-externally");

    public static readonly CardTransactionStatus Deferred = new("deferred");

    public TResult Match<TResult>(Func<TResult> onInitiated,
        Func<TResult> onConfirmed,
        Func<TResult> onCanceled,
        Func<TResult> onSettled,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<TResult> onClearedExternally,
        Func<TResult> onDeferred,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initiated => onInitiated(),
            _ when this == Confirmed => onConfirmed(),
            _ when this == Canceled => onCanceled(),
            _ when this == Settled => onSettled(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ when this == ClearedExternally => onClearedExternally(),
            _ when this == Deferred => onDeferred(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiated,
        Action onConfirmed,
        Action onCanceled,
        Action onSettled,
        Action onFailed,
        Action onCompleted,
        Action onClearedExternally,
        Action onDeferred,
        Action<string> otherwise)
    {
        if (this == Initiated) onInitiated();
        else if (this == Confirmed) onConfirmed();
        else if (this == Canceled) onCanceled();
        else if (this == Settled) onSettled();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else if (this == ClearedExternally) onClearedExternally();
        else if (this == Deferred) onDeferred();
        else otherwise(Value);
    }
}
