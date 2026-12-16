using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PaymentLinkType>))]
public sealed class PaymentLinkType : OpenStringEnum<PaymentLinkType>
{
    private PaymentLinkType(string value) : base(value)
    {
    }

    public static readonly PaymentLinkType Payment = new("payment");

    public static readonly PaymentLinkType Payout = new("payout");

    public static readonly PaymentLinkType InvoicePayment = new("invoice-payment");

    public static readonly PaymentLinkType CustomAmountPayment = new("custom-amount-payment");

    public TResult Match<TResult>(Func<TResult> onPayment,
        Func<TResult> onPayout,
        Func<TResult> onInvoicePayment,
        Func<TResult> onCustomAmountPayment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Payment => onPayment(),
            _ when this == Payout => onPayout(),
            _ when this == InvoicePayment => onInvoicePayment(),
            _ when this == CustomAmountPayment => onCustomAmountPayment(),
            _ => otherwise(Value)
        };

    public void Match(Action onPayment,
        Action onPayout,
        Action onInvoicePayment,
        Action onCustomAmountPayment,
        Action<string> otherwise)
    {
        if (this == Payment) onPayment();
        else if (this == Payout) onPayout();
        else if (this == InvoicePayment) onInvoicePayment();
        else if (this == CustomAmountPayment) onCustomAmountPayment();
        else otherwise(Value);
    }
}
