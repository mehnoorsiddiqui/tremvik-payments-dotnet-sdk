using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BankAccountResponseMode>))]
public sealed class BankAccountResponseMode : OpenStringEnum<BankAccountResponseMode>
{
    private BankAccountResponseMode(string value) : base(value)
    {
    }

    public static readonly BankAccountResponseMode PaymentMethod = new("payment-method");

    public static readonly BankAccountResponseMode NetworkResponse = new("network-response");

    public TResult Match<TResult>(Func<TResult> onPaymentMethod,
        Func<TResult> onNetworkResponse,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PaymentMethod => onPaymentMethod(),
            _ when this == NetworkResponse => onNetworkResponse(),
            _ => otherwise(Value)
        };

    public void Match(Action onPaymentMethod, Action onNetworkResponse, Action<string> otherwise)
    {
        if (this == PaymentMethod) onPaymentMethod();
        else if (this == NetworkResponse) onNetworkResponse();
        else otherwise(Value);
    }
}
