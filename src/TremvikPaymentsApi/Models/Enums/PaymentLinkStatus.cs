using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PaymentLinkStatus>))]
public sealed class PaymentLinkStatus : OpenStringEnum<PaymentLinkStatus>
{
    private PaymentLinkStatus(string value) : base(value)
    {
    }

    public static readonly PaymentLinkStatus Active = new("active");

    public static readonly PaymentLinkStatus Used = new("used");

    public static readonly PaymentLinkStatus Disabled = new("disabled");

    public static readonly PaymentLinkStatus Expired = new("expired");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onUsed,
        Func<TResult> onDisabled,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Used => onUsed(),
            _ when this == Disabled => onDisabled(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onUsed, Action onDisabled, Action onExpired, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Used) onUsed();
        else if (this == Disabled) onDisabled();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
