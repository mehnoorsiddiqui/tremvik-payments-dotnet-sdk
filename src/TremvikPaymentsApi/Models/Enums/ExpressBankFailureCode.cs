using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status codes for express-bank failures.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExpressBankFailureCode>))]
public sealed class ExpressBankFailureCode : OpenStringEnum<ExpressBankFailureCode>
{
    private ExpressBankFailureCode(string value) : base(value)
    {
    }

    public static readonly ExpressBankFailureCode ProcessingError = new("processing-error");

    public static readonly ExpressBankFailureCode InvalidAccount = new("invalid-account");

    public static readonly ExpressBankFailureCode AccountClosed = new("account-closed");

    public static readonly ExpressBankFailureCode AccountBlocked = new("account-blocked");

    public static readonly ExpressBankFailureCode InvalidField = new("invalid-field");

    public static readonly ExpressBankFailureCode TransactionNotSupported = new("transaction-not-supported");

    public static readonly ExpressBankFailureCode LimitExceeded = new("limit-exceeded");

    public static readonly ExpressBankFailureCode InvalidAmount = new("invalid-amount");

    public static readonly ExpressBankFailureCode CustomerDeceased = new("customer-deceased");

    public static readonly ExpressBankFailureCode ParticipantNotAvailable = new("participant-not-available");

    public static readonly ExpressBankFailureCode Other = new("other");

    public TResult Match<TResult>(Func<TResult> onProcessingError,
        Func<TResult> onInvalidAccount,
        Func<TResult> onAccountClosed,
        Func<TResult> onAccountBlocked,
        Func<TResult> onInvalidField,
        Func<TResult> onTransactionNotSupported,
        Func<TResult> onLimitExceeded,
        Func<TResult> onInvalidAmount,
        Func<TResult> onCustomerDeceased,
        Func<TResult> onParticipantNotAvailable,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ProcessingError => onProcessingError(),
            _ when this == InvalidAccount => onInvalidAccount(),
            _ when this == AccountClosed => onAccountClosed(),
            _ when this == AccountBlocked => onAccountBlocked(),
            _ when this == InvalidField => onInvalidField(),
            _ when this == TransactionNotSupported => onTransactionNotSupported(),
            _ when this == LimitExceeded => onLimitExceeded(),
            _ when this == InvalidAmount => onInvalidAmount(),
            _ when this == CustomerDeceased => onCustomerDeceased(),
            _ when this == ParticipantNotAvailable => onParticipantNotAvailable(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onProcessingError,
        Action onInvalidAccount,
        Action onAccountClosed,
        Action onAccountBlocked,
        Action onInvalidField,
        Action onTransactionNotSupported,
        Action onLimitExceeded,
        Action onInvalidAmount,
        Action onCustomerDeceased,
        Action onParticipantNotAvailable,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == ProcessingError) onProcessingError();
        else if (this == InvalidAccount) onInvalidAccount();
        else if (this == AccountClosed) onAccountClosed();
        else if (this == AccountBlocked) onAccountBlocked();
        else if (this == InvalidField) onInvalidField();
        else if (this == TransactionNotSupported) onTransactionNotSupported();
        else if (this == LimitExceeded) onLimitExceeded();
        else if (this == InvalidAmount) onInvalidAmount();
        else if (this == CustomerDeceased) onCustomerDeceased();
        else if (this == ParticipantNotAvailable) onParticipantNotAvailable();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
