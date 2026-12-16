using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Key for <c>payout.feePaidBy</c>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PayoutFeePaidByKey>))]
public sealed class PayoutFeePaidByKey : OpenStringEnum<PayoutFeePaidByKey>
{
    private PayoutFeePaidByKey(string value) : base(value)
    {
    }

    public static readonly PayoutFeePaidByKey InstantCardCredit = new("instant-card-credit");

    public static readonly PayoutFeePaidByKey DeferredCardCredit = new("deferred-card-credit");

    public static readonly PayoutFeePaidByKey InstantApplePayCredit = new("instant-apple-pay-credit");

    public static readonly PayoutFeePaidByKey DeferredApplePayCredit = new("deferred-apple-pay-credit");

    public static readonly PayoutFeePaidByKey RealtimeCredit = new("realtime-credit");

    public static readonly PayoutFeePaidByKey AchCreditSameDay = new("ach-credit-same-day");

    public static readonly PayoutFeePaidByKey AchCreditRegular = new("ach-credit-regular");

    public static readonly PayoutFeePaidByKey GooglePayCredit = new("google-pay-credit");

    public static readonly PayoutFeePaidByKey ExpressBankCredit = new("express-bank-credit");

    public TResult Match<TResult>(Func<TResult> onInstantCardCredit,
        Func<TResult> onDeferredCardCredit,
        Func<TResult> onInstantApplePayCredit,
        Func<TResult> onDeferredApplePayCredit,
        Func<TResult> onRealtimeCredit,
        Func<TResult> onAchCreditSameDay,
        Func<TResult> onAchCreditRegular,
        Func<TResult> onGooglePayCredit,
        Func<TResult> onExpressBankCredit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InstantCardCredit => onInstantCardCredit(),
            _ when this == DeferredCardCredit => onDeferredCardCredit(),
            _ when this == InstantApplePayCredit => onInstantApplePayCredit(),
            _ when this == DeferredApplePayCredit => onDeferredApplePayCredit(),
            _ when this == RealtimeCredit => onRealtimeCredit(),
            _ when this == AchCreditSameDay => onAchCreditSameDay(),
            _ when this == AchCreditRegular => onAchCreditRegular(),
            _ when this == GooglePayCredit => onGooglePayCredit(),
            _ when this == ExpressBankCredit => onExpressBankCredit(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstantCardCredit,
        Action onDeferredCardCredit,
        Action onInstantApplePayCredit,
        Action onDeferredApplePayCredit,
        Action onRealtimeCredit,
        Action onAchCreditSameDay,
        Action onAchCreditRegular,
        Action onGooglePayCredit,
        Action onExpressBankCredit,
        Action<string> otherwise)
    {
        if (this == InstantCardCredit) onInstantCardCredit();
        else if (this == DeferredCardCredit) onDeferredCardCredit();
        else if (this == InstantApplePayCredit) onInstantApplePayCredit();
        else if (this == DeferredApplePayCredit) onDeferredApplePayCredit();
        else if (this == RealtimeCredit) onRealtimeCredit();
        else if (this == AchCreditSameDay) onAchCreditSameDay();
        else if (this == AchCreditRegular) onAchCreditRegular();
        else if (this == GooglePayCredit) onGooglePayCredit();
        else if (this == ExpressBankCredit) onExpressBankCredit();
        else otherwise(Value);
    }
}
