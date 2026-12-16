using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Reason for a payment's failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentFailureReason>))]
public sealed class PaymentFailureReason : OpenStringEnum<PaymentFailureReason>
{
    private PaymentFailureReason(string value) : base(value)
    {
    }

    public static readonly PaymentFailureReason SourcePaymentError = new("source-payment-error");

    public static readonly PaymentFailureReason DestinationPaymentError = new("destination-payment-error");

    public static readonly PaymentFailureReason PurseInsufficientFunds = new("purse-insufficient-funds");

    public static readonly PaymentFailureReason RejectedHighRisk = new("rejected-high-risk");

    public static readonly PaymentFailureReason ProcessingError = new("processing-error");

    public TResult Match<TResult>(Func<TResult> onSourcePaymentError,
        Func<TResult> onDestinationPaymentError,
        Func<TResult> onPurseInsufficientFunds,
        Func<TResult> onRejectedHighRisk,
        Func<TResult> onProcessingError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SourcePaymentError => onSourcePaymentError(),
            _ when this == DestinationPaymentError => onDestinationPaymentError(),
            _ when this == PurseInsufficientFunds => onPurseInsufficientFunds(),
            _ when this == RejectedHighRisk => onRejectedHighRisk(),
            _ when this == ProcessingError => onProcessingError(),
            _ => otherwise(Value)
        };

    public void Match(Action onSourcePaymentError,
        Action onDestinationPaymentError,
        Action onPurseInsufficientFunds,
        Action onRejectedHighRisk,
        Action onProcessingError,
        Action<string> otherwise)
    {
        if (this == SourcePaymentError) onSourcePaymentError();
        else if (this == DestinationPaymentError) onDestinationPaymentError();
        else if (this == PurseInsufficientFunds) onPurseInsufficientFunds();
        else if (this == RejectedHighRisk) onRejectedHighRisk();
        else if (this == ProcessingError) onProcessingError();
        else otherwise(Value);
    }
}
