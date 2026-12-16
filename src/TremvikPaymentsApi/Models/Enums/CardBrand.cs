using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The card brand.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardBrand>))]
public sealed class CardBrand : OpenStringEnum<CardBrand>
{
    private CardBrand(string value) : base(value)
    {
    }

    public static readonly CardBrand AmericanExpress = new("American Express");

    public static readonly CardBrand Discover = new("Discover");

    public static readonly CardBrand Mastercard = new("Mastercard");

    public static readonly CardBrand Visa = new("Visa");

    public static readonly CardBrand Unknown = new("Unknown");

    public TResult Match<TResult>(Func<TResult> onAmericanExpress,
        Func<TResult> onDiscover,
        Func<TResult> onMastercard,
        Func<TResult> onVisa,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmericanExpress => onAmericanExpress(),
            _ when this == Discover => onDiscover(),
            _ when this == Mastercard => onMastercard(),
            _ when this == Visa => onVisa(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmericanExpress,
        Action onDiscover,
        Action onMastercard,
        Action onVisa,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == AmericanExpress) onAmericanExpress();
        else if (this == Discover) onDiscover();
        else if (this == Mastercard) onMastercard();
        else if (this == Visa) onVisa();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
