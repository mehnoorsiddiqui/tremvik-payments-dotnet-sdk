using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InvoicePaymentType>))]
public sealed class InvoicePaymentType : OpenStringEnum<InvoicePaymentType>
{
    private InvoicePaymentType(string value) : base(value)
    {
    }

    public static readonly InvoicePaymentType Payment = new("payment");

    public static readonly InvoicePaymentType External = new("external");

    public TResult Match<TResult>(Func<TResult> onPayment, Func<TResult> onExternal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Payment => onPayment(),
            _ when this == External => onExternal(),
            _ => otherwise(Value)
        };

    public void Match(Action onPayment, Action onExternal, Action<string> otherwise)
    {
        if (this == Payment) onPayment();
        else if (this == External) onExternal();
        else otherwise(Value);
    }
}
