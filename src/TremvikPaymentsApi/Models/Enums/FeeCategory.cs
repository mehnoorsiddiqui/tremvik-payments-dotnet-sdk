using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FeeCategory>))]
public sealed class FeeCategory : OpenStringEnum<FeeCategory>
{
    private FeeCategory(string value) : base(value)
    {
    }

    public static readonly FeeCategory Ach = new("ach");

    public static readonly FeeCategory CardAcquiring = new("card-acquiring");

    public static readonly FeeCategory CardOther = new("card-other");

    public static readonly FeeCategory CardPull = new("card-pull");

    public static readonly FeeCategory CardPush = new("card-push");

    public static readonly FeeCategory ExpressBank = new("express-bank");

    public static readonly FeeCategory MonthlyPlatform = new("monthly-platform");

    public static readonly FeeCategory NetworkPassthrough = new("network-passthrough");

    public static readonly FeeCategory Other = new("other");

    public static readonly FeeCategory Realtime = new("realtime");

    public TResult Match<TResult>(Func<TResult> onAch,
        Func<TResult> onCardAcquiring,
        Func<TResult> onCardOther,
        Func<TResult> onCardPull,
        Func<TResult> onCardPush,
        Func<TResult> onExpressBank,
        Func<TResult> onMonthlyPlatform,
        Func<TResult> onNetworkPassthrough,
        Func<TResult> onOther,
        Func<TResult> onRealtime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ach => onAch(),
            _ when this == CardAcquiring => onCardAcquiring(),
            _ when this == CardOther => onCardOther(),
            _ when this == CardPull => onCardPull(),
            _ when this == CardPush => onCardPush(),
            _ when this == ExpressBank => onExpressBank(),
            _ when this == MonthlyPlatform => onMonthlyPlatform(),
            _ when this == NetworkPassthrough => onNetworkPassthrough(),
            _ when this == Other => onOther(),
            _ when this == Realtime => onRealtime(),
            _ => otherwise(Value)
        };

    public void Match(Action onAch,
        Action onCardAcquiring,
        Action onCardOther,
        Action onCardPull,
        Action onCardPush,
        Action onExpressBank,
        Action onMonthlyPlatform,
        Action onNetworkPassthrough,
        Action onOther,
        Action onRealtime,
        Action<string> otherwise)
    {
        if (this == Ach) onAch();
        else if (this == CardAcquiring) onCardAcquiring();
        else if (this == CardOther) onCardOther();
        else if (this == CardPull) onCardPull();
        else if (this == CardPush) onCardPush();
        else if (this == ExpressBank) onExpressBank();
        else if (this == MonthlyPlatform) onMonthlyPlatform();
        else if (this == NetworkPassthrough) onNetworkPassthrough();
        else if (this == Other) onOther();
        else if (this == Realtime) onRealtime();
        else otherwise(Value);
    }
}
