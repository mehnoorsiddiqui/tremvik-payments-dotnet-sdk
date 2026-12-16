using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The type of payment method. Always <c>CARD</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeGooglePayPaymentMethodData>))]
public sealed class TypeGooglePayPaymentMethodData : OpenStringEnum<TypeGooglePayPaymentMethodData>
{
    private TypeGooglePayPaymentMethodData(string value) : base(value)
    {
    }

    public static readonly TypeGooglePayPaymentMethodData Card = new("CARD");

    public TResult Match<TResult>(Func<TResult> onCard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Card => onCard(),
            _ => otherwise(Value)
        };

    public void Match(Action onCard, Action<string> otherwise)
    {
        if (this == Card) onCard();
        else otherwise(Value);
    }
}
