using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The card network. One of AMEX, DISCOVER, INTERAC, JCB, MASTERCARD, VISA, or OTHER.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardNetwork>))]
public sealed class CardNetwork : OpenStringEnum<CardNetwork>
{
    private CardNetwork(string value) : base(value)
    {
    }

    public static readonly CardNetwork Amex = new("AMEX");

    public static readonly CardNetwork Discover = new("DISCOVER");

    public static readonly CardNetwork Interac = new("INTERAC");

    public static readonly CardNetwork Jcb = new("JCB");

    public static readonly CardNetwork Mastercard = new("MASTERCARD");

    public static readonly CardNetwork Visa = new("VISA");

    public static readonly CardNetwork Other = new("OTHER");

    public TResult Match<TResult>(Func<TResult> onAmex,
        Func<TResult> onDiscover,
        Func<TResult> onInterac,
        Func<TResult> onJcb,
        Func<TResult> onMastercard,
        Func<TResult> onVisa,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Amex => onAmex(),
            _ when this == Discover => onDiscover(),
            _ when this == Interac => onInterac(),
            _ when this == Jcb => onJcb(),
            _ when this == Mastercard => onMastercard(),
            _ when this == Visa => onVisa(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmex,
        Action onDiscover,
        Action onInterac,
        Action onJcb,
        Action onMastercard,
        Action onVisa,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == Amex) onAmex();
        else if (this == Discover) onDiscover();
        else if (this == Interac) onInterac();
        else if (this == Jcb) onJcb();
        else if (this == Mastercard) onMastercard();
        else if (this == Visa) onVisa();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
