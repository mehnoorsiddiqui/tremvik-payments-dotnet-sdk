using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status of a card payment transaction.
/// <para>
/// <c>authorized</c>: the card's issuer approved the charge and it has not settled yet; it can still be voided. <c>settled</c> and <c>completed</c>: the funds were taken.
/// </para>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardPaymentTransactionStatus>))]
public sealed class CardPaymentTransactionStatus : OpenStringEnum<CardPaymentTransactionStatus>
{
    private CardPaymentTransactionStatus(string value) : base(value)
    {
    }

    public static readonly CardPaymentTransactionStatus Initiated = new("initiated");

    public static readonly CardPaymentTransactionStatus Authorized = new("authorized");

    public static readonly CardPaymentTransactionStatus Canceled = new("canceled");

    public static readonly CardPaymentTransactionStatus Settled = new("settled");

    public static readonly CardPaymentTransactionStatus Failed = new("failed");

    public static readonly CardPaymentTransactionStatus Completed = new("completed");

    public static readonly CardPaymentTransactionStatus ClearedExternally = new("cleared-externally");

    public TResult Match<TResult>(Func<TResult> onInitiated,
        Func<TResult> onAuthorized,
        Func<TResult> onCanceled,
        Func<TResult> onSettled,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<TResult> onClearedExternally,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initiated => onInitiated(),
            _ when this == Authorized => onAuthorized(),
            _ when this == Canceled => onCanceled(),
            _ when this == Settled => onSettled(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ when this == ClearedExternally => onClearedExternally(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiated,
        Action onAuthorized,
        Action onCanceled,
        Action onSettled,
        Action onFailed,
        Action onCompleted,
        Action onClearedExternally,
        Action<string> otherwise)
    {
        if (this == Initiated) onInitiated();
        else if (this == Authorized) onAuthorized();
        else if (this == Canceled) onCanceled();
        else if (this == Settled) onSettled();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else if (this == ClearedExternally) onClearedExternally();
        else otherwise(Value);
    }
}
