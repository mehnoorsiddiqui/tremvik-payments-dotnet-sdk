using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// How the card information was entered into the point of sale terminal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentEntryMode>))]
public sealed class PaymentEntryMode : OpenStringEnum<PaymentEntryMode>
{
    private PaymentEntryMode(string value) : base(value)
    {
    }

    public static readonly PaymentEntryMode Contactless = new("contactless");

    public TResult Match<TResult>(Func<TResult> onContactless, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Contactless => onContactless(),
            _ => otherwise(Value)
        };

    public void Match(Action onContactless, Action<string> otherwise)
    {
        if (this == Contactless) onContactless();
        else otherwise(Value);
    }
}
