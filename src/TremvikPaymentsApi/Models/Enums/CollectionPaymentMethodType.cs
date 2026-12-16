using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Payment methods allowed for collecting a payment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CollectionPaymentMethodType>))]
public sealed class CollectionPaymentMethodType : OpenStringEnum<CollectionPaymentMethodType>
{
    private CollectionPaymentMethodType(string value) : base(value)
    {
    }

    public static readonly CollectionPaymentMethodType ApplePay = new("apple-pay");

    public static readonly CollectionPaymentMethodType CardPayment = new("card-payment");

    public static readonly CollectionPaymentMethodType AchDebitCharge = new("ach-debit-charge");

    public static readonly CollectionPaymentMethodType GooglePay = new("google-pay");

    public TResult Match<TResult>(Func<TResult> onApplePay,
        Func<TResult> onCardPayment,
        Func<TResult> onAchDebitCharge,
        Func<TResult> onGooglePay,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApplePay => onApplePay(),
            _ when this == CardPayment => onCardPayment(),
            _ when this == AchDebitCharge => onAchDebitCharge(),
            _ when this == GooglePay => onGooglePay(),
            _ => otherwise(Value)
        };

    public void Match(Action onApplePay,
        Action onCardPayment,
        Action onAchDebitCharge,
        Action onGooglePay,
        Action<string> otherwise)
    {
        if (this == ApplePay) onApplePay();
        else if (this == CardPayment) onCardPayment();
        else if (this == AchDebitCharge) onAchDebitCharge();
        else if (this == GooglePay) onGooglePay();
        else otherwise(Value);
    }
}
