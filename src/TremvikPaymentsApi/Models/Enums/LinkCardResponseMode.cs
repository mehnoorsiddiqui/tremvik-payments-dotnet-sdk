using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<LinkCardResponseMode>))]
public sealed class LinkCardResponseMode : OpenStringEnum<LinkCardResponseMode>
{
    private LinkCardResponseMode(string value) : base(value)
    {
    }

    public static readonly LinkCardResponseMode PaymentMethod = new("payment-method");

    public TResult Match<TResult>(Func<TResult> onPaymentMethod, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PaymentMethod => onPaymentMethod(),
            _ => otherwise(Value)
        };

    public void Match(Action onPaymentMethod, Action<string> otherwise)
    {
        if (this == PaymentMethod) onPaymentMethod();
        else otherwise(Value);
    }
}
