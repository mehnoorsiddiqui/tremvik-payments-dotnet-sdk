using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status codes for Realtime failures.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RealtimeFailureCode>))]
public sealed class RealtimeFailureCode : OpenStringEnum<RealtimeFailureCode>
{
    private RealtimeFailureCode(string value) : base(value)
    {
    }

    public static readonly RealtimeFailureCode ProcessingError = new("processing-error");

    public static readonly RealtimeFailureCode InvalidAccount = new("invalid-account");

    public static readonly RealtimeFailureCode AccountClosed = new("account-closed");

    public static readonly RealtimeFailureCode AccountBlocked = new("account-blocked");

    public static readonly RealtimeFailureCode InvalidField = new("invalid-field");

    public static readonly RealtimeFailureCode TransactionNotSupported = new("transaction-not-supported");

    public static readonly RealtimeFailureCode LimitExceeded = new("limit-exceeded");

    public static readonly RealtimeFailureCode InvalidAmount = new("invalid-amount");

    public static readonly RealtimeFailureCode CustomerDeceased = new("customer-deceased");

    public static readonly RealtimeFailureCode Other = new("other");

    public TResult Match<TResult>(Func<TResult> onProcessingError,
        Func<TResult> onInvalidAccount,
        Func<TResult> onAccountClosed,
        Func<TResult> onAccountBlocked,
        Func<TResult> onInvalidField,
        Func<TResult> onTransactionNotSupported,
        Func<TResult> onLimitExceeded,
        Func<TResult> onInvalidAmount,
        Func<TResult> onCustomerDeceased,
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
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
