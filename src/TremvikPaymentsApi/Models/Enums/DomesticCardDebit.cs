using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Indicates if the card supports domestic card-debit payment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DomesticCardDebit>))]
public sealed class DomesticCardDebit : OpenStringEnum<DomesticCardDebit>
{
    private DomesticCardDebit(string value) : base(value)
    {
    }

    public static readonly DomesticCardDebit NotSupported = new("not-supported");

    public static readonly DomesticCardDebit Supported = new("supported");

    public static readonly DomesticCardDebit Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onNotSupported,
        Func<TResult> onSupported,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotSupported => onNotSupported(),
            _ when this == Supported => onSupported(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotSupported, Action onSupported, Action onUnknown, Action<string> otherwise)
    {
        if (this == NotSupported) onNotSupported();
        else if (this == Supported) onSupported();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
