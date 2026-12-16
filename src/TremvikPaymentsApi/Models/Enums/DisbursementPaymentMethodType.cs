using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Payment methods allowed for disbursing funds.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DisbursementPaymentMethodType>))]
public sealed class DisbursementPaymentMethodType : OpenStringEnum<DisbursementPaymentMethodType>
{
    private DisbursementPaymentMethodType(string value) : base(value)
    {
    }

    public static readonly DisbursementPaymentMethodType CardCredit = new("card-credit");

    public static readonly DisbursementPaymentMethodType RealtimeCredit = new("realtime-credit");

    public static readonly DisbursementPaymentMethodType AchCreditSameDay = new("ach-credit-same-day");

    public static readonly DisbursementPaymentMethodType AchCreditRegular = new("ach-credit-regular");

    public static readonly DisbursementPaymentMethodType ApplePayCredit = new("apple-pay-credit");

    public static readonly DisbursementPaymentMethodType GooglePayCredit = new("google-pay-credit");

    public static readonly DisbursementPaymentMethodType ExpressBankCredit = new("express-bank-credit");

    public TResult Match<TResult>(Func<TResult> onCardCredit,
        Func<TResult> onRealtimeCredit,
        Func<TResult> onAchCreditSameDay,
        Func<TResult> onAchCreditRegular,
        Func<TResult> onApplePayCredit,
        Func<TResult> onGooglePayCredit,
        Func<TResult> onExpressBankCredit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CardCredit => onCardCredit(),
            _ when this == RealtimeCredit => onRealtimeCredit(),
            _ when this == AchCreditSameDay => onAchCreditSameDay(),
            _ when this == AchCreditRegular => onAchCreditRegular(),
            _ when this == ApplePayCredit => onApplePayCredit(),
            _ when this == GooglePayCredit => onGooglePayCredit(),
            _ when this == ExpressBankCredit => onExpressBankCredit(),
            _ => otherwise(Value)
        };

    public void Match(Action onCardCredit,
        Action onRealtimeCredit,
        Action onAchCreditSameDay,
        Action onAchCreditRegular,
        Action onApplePayCredit,
        Action onGooglePayCredit,
        Action onExpressBankCredit,
        Action<string> otherwise)
    {
        if (this == CardCredit) onCardCredit();
        else if (this == RealtimeCredit) onRealtimeCredit();
        else if (this == AchCreditSameDay) onAchCreditSameDay();
        else if (this == AchCreditRegular) onAchCreditRegular();
        else if (this == ApplePayCredit) onApplePayCredit();
        else if (this == GooglePayCredit) onGooglePayCredit();
        else if (this == ExpressBankCredit) onExpressBankCredit();
        else otherwise(Value);
    }
}
