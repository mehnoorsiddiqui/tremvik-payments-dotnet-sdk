using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PaymentResponseMode>))]
public sealed class PaymentResponseMode : OpenStringEnum<PaymentResponseMode>
{
    private PaymentResponseMode(string value) : base(value)
    {
    }

    public static readonly PaymentResponseMode NetworkResponse = new("network-response");

    public TResult Match<TResult>(Func<TResult> onNetworkResponse, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NetworkResponse => onNetworkResponse(),
            _ => otherwise(Value)
        };

    public void Match(Action onNetworkResponse, Action<string> otherwise)
    {
        if (this == NetworkResponse) onNetworkResponse();
        else otherwise(Value);
    }
}
