using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PaymentParty>))]
public sealed class PaymentParty : OpenStringEnum<PaymentParty>
{
    private PaymentParty(string value) : base(value)
    {
    }

    public static readonly PaymentParty Source = new("source");

    public static readonly PaymentParty Destination = new("destination");

    public static readonly PaymentParty Partner = new("partner");

    public TResult Match<TResult>(Func<TResult> onSource,
        Func<TResult> onDestination,
        Func<TResult> onPartner,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Source => onSource(),
            _ when this == Destination => onDestination(),
            _ when this == Partner => onPartner(),
            _ => otherwise(Value)
        };

    public void Match(Action onSource, Action onDestination, Action onPartner, Action<string> otherwise)
    {
        if (this == Source) onSource();
        else if (this == Destination) onDestination();
        else if (this == Partner) onPartner();
        else otherwise(Value);
    }
}
