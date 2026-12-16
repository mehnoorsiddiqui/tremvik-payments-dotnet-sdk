using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The payment method type that represents a payment network and directionality
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentInstrumentType>))]
public sealed class PaymentInstrumentType : OpenStringEnum<PaymentInstrumentType>
{
    private PaymentInstrumentType(string value) : base(value)
    {
    }

    public static readonly PaymentInstrumentType TremvikPurse = new("tremvik-purse");

    public static readonly PaymentInstrumentType AchDebitLoad = new("ach-debit-load");

    public static readonly PaymentInstrumentType AchDebitCharge = new("ach-debit-charge");

    public static readonly PaymentInstrumentType AchCreditRegular = new("ach-credit-regular");

    public static readonly PaymentInstrumentType AchCreditSameDay = new("ach-credit-same-day");

    public static readonly PaymentInstrumentType RealtimeCredit = new("realtime-credit");

    public static readonly PaymentInstrumentType CardPayment = new("card-payment");

    public static readonly PaymentInstrumentType CardCredit = new("card-credit");

    public static readonly PaymentInstrumentType CardDebit = new("card-debit");

    public static readonly PaymentInstrumentType ApplePay = new("apple-pay");

    public static readonly PaymentInstrumentType CardPresentPayment = new("card-present-payment");

    public static readonly PaymentInstrumentType ExpressBankCredit = new("express-bank-credit");

    public static readonly PaymentInstrumentType ApplePayCredit = new("apple-pay-credit");

    public static readonly PaymentInstrumentType ApplePayDebit = new("apple-pay-debit");

    public static readonly PaymentInstrumentType GooglePay = new("google-pay");

    public static readonly PaymentInstrumentType GooglePayCredit = new("google-pay-credit");

    public static readonly PaymentInstrumentType GooglePayDebit = new("google-pay-debit");

    public TResult Match<TResult>(Func<TResult> onTremvikPurse,
        Func<TResult> onAchDebitLoad,
        Func<TResult> onAchDebitCharge,
        Func<TResult> onAchCreditRegular,
        Func<TResult> onAchCreditSameDay,
        Func<TResult> onRealtimeCredit,
        Func<TResult> onCardPayment,
        Func<TResult> onCardCredit,
        Func<TResult> onCardDebit,
        Func<TResult> onApplePay,
        Func<TResult> onCardPresentPayment,
        Func<TResult> onExpressBankCredit,
        Func<TResult> onApplePayCredit,
        Func<TResult> onApplePayDebit,
        Func<TResult> onGooglePay,
        Func<TResult> onGooglePayCredit,
        Func<TResult> onGooglePayDebit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TremvikPurse => onTremvikPurse(),
            _ when this == AchDebitLoad => onAchDebitLoad(),
            _ when this == AchDebitCharge => onAchDebitCharge(),
            _ when this == AchCreditRegular => onAchCreditRegular(),
            _ when this == AchCreditSameDay => onAchCreditSameDay(),
            _ when this == RealtimeCredit => onRealtimeCredit(),
            _ when this == CardPayment => onCardPayment(),
            _ when this == CardCredit => onCardCredit(),
            _ when this == CardDebit => onCardDebit(),
            _ when this == ApplePay => onApplePay(),
            _ when this == CardPresentPayment => onCardPresentPayment(),
            _ when this == ExpressBankCredit => onExpressBankCredit(),
            _ when this == ApplePayCredit => onApplePayCredit(),
            _ when this == ApplePayDebit => onApplePayDebit(),
            _ when this == GooglePay => onGooglePay(),
            _ when this == GooglePayCredit => onGooglePayCredit(),
            _ when this == GooglePayDebit => onGooglePayDebit(),
            _ => otherwise(Value)
        };

    public void Match(Action onTremvikPurse,
        Action onAchDebitLoad,
        Action onAchDebitCharge,
        Action onAchCreditRegular,
        Action onAchCreditSameDay,
        Action onRealtimeCredit,
        Action onCardPayment,
        Action onCardCredit,
        Action onCardDebit,
        Action onApplePay,
        Action onCardPresentPayment,
        Action onExpressBankCredit,
        Action onApplePayCredit,
        Action onApplePayDebit,
        Action onGooglePay,
        Action onGooglePayCredit,
        Action onGooglePayDebit,
        Action<string> otherwise)
    {
        if (this == TremvikPurse) onTremvikPurse();
        else if (this == AchDebitLoad) onAchDebitLoad();
        else if (this == AchDebitCharge) onAchDebitCharge();
        else if (this == AchCreditRegular) onAchCreditRegular();
        else if (this == AchCreditSameDay) onAchCreditSameDay();
        else if (this == RealtimeCredit) onRealtimeCredit();
        else if (this == CardPayment) onCardPayment();
        else if (this == CardCredit) onCardCredit();
        else if (this == CardDebit) onCardDebit();
        else if (this == ApplePay) onApplePay();
        else if (this == CardPresentPayment) onCardPresentPayment();
        else if (this == ExpressBankCredit) onExpressBankCredit();
        else if (this == ApplePayCredit) onApplePayCredit();
        else if (this == ApplePayDebit) onApplePayDebit();
        else if (this == GooglePay) onGooglePay();
        else if (this == GooglePayCredit) onGooglePayCredit();
        else if (this == GooglePayDebit) onGooglePayDebit();
        else otherwise(Value);
    }
}
