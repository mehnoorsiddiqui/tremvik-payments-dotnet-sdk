using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Indicates which level of domestic card-credit payment is supported by the card, if any.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DomesticCardCredit>))]
public sealed class DomesticCardCredit : OpenStringEnum<DomesticCardCredit>
{
    private DomesticCardCredit(string value) : base(value)
    {
    }

    public static readonly DomesticCardCredit NotSupported = new("not-supported");

    public static readonly DomesticCardCredit Standard = new("standard");

    public static readonly DomesticCardCredit FastFunds = new("fast-funds");

    public static readonly DomesticCardCredit Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onNotSupported,
        Func<TResult> onStandard,
        Func<TResult> onFastFunds,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotSupported => onNotSupported(),
            _ when this == Standard => onStandard(),
            _ when this == FastFunds => onFastFunds(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotSupported,
        Action onStandard,
        Action onFastFunds,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == NotSupported) onNotSupported();
        else if (this == Standard) onStandard();
        else if (this == FastFunds) onFastFunds();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
