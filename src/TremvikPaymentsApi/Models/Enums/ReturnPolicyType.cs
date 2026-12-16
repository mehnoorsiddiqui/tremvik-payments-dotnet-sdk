using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ReturnPolicyType>))]
public sealed class ReturnPolicyType : OpenStringEnum<ReturnPolicyType>
{
    private ReturnPolicyType(string value) : base(value)
    {
    }

    public static readonly ReturnPolicyType None = new("none");

    public static readonly ReturnPolicyType ExchangeOnly = new("exchangeOnly");

    public static readonly ReturnPolicyType WithinThirtyDays = new("withinThirtyDays");

    public static readonly ReturnPolicyType Other = new("other");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onExchangeOnly,
        Func<TResult> onWithinThirtyDays,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == ExchangeOnly => onExchangeOnly(),
            _ when this == WithinThirtyDays => onWithinThirtyDays(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onExchangeOnly,
        Action onWithinThirtyDays,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == ExchangeOnly) onExchangeOnly();
        else if (this == WithinThirtyDays) onWithinThirtyDays();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
