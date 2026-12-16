using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The event family.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentEventType>))]
public sealed class PaymentEventType : OpenStringEnum<PaymentEventType>
{
    private PaymentEventType(string value) : base(value)
    {
    }

    public static readonly PaymentEventType Payment = new("payment");

    public static readonly PaymentEventType Authorization = new("authorization");

    public static readonly PaymentEventType Capture = new("capture");

    public static readonly PaymentEventType Refund = new("refund");

    public static readonly PaymentEventType Void = new("void");

    public static readonly PaymentEventType Dispute = new("dispute");

    public static readonly PaymentEventType AchCredit = new("ach-credit");

    public static readonly PaymentEventType AchDebit = new("ach-debit");

    public static readonly PaymentEventType ExpressBankCredit = new("express-bank-credit");

    public static readonly PaymentEventType CardPayment = new("card-payment");

    public static readonly PaymentEventType CardCredit = new("card-credit");

    public static readonly PaymentEventType CardDebit = new("card-debit");

    public static readonly PaymentEventType PurseCredit = new("purse-credit");

    public static readonly PaymentEventType PurseDebit = new("purse-debit");

    public TResult Match<TResult>(Func<TResult> onPayment,
        Func<TResult> onAuthorization,
        Func<TResult> onCapture,
        Func<TResult> onRefund,
        Func<TResult> onVoid,
        Func<TResult> onDispute,
        Func<TResult> onAchCredit,
        Func<TResult> onAchDebit,
        Func<TResult> onExpressBankCredit,
        Func<TResult> onCardPayment,
        Func<TResult> onCardCredit,
        Func<TResult> onCardDebit,
        Func<TResult> onPurseCredit,
        Func<TResult> onPurseDebit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Payment => onPayment(),
            _ when this == Authorization => onAuthorization(),
            _ when this == Capture => onCapture(),
            _ when this == Refund => onRefund(),
            _ when this == Void => onVoid(),
            _ when this == Dispute => onDispute(),
            _ when this == AchCredit => onAchCredit(),
            _ when this == AchDebit => onAchDebit(),
            _ when this == ExpressBankCredit => onExpressBankCredit(),
            _ when this == CardPayment => onCardPayment(),
            _ when this == CardCredit => onCardCredit(),
            _ when this == CardDebit => onCardDebit(),
            _ when this == PurseCredit => onPurseCredit(),
            _ when this == PurseDebit => onPurseDebit(),
            _ => otherwise(Value)
        };

    public void Match(Action onPayment,
        Action onAuthorization,
        Action onCapture,
        Action onRefund,
        Action onVoid,
        Action onDispute,
        Action onAchCredit,
        Action onAchDebit,
        Action onExpressBankCredit,
        Action onCardPayment,
        Action onCardCredit,
        Action onCardDebit,
        Action onPurseCredit,
        Action onPurseDebit,
        Action<string> otherwise)
    {
        if (this == Payment) onPayment();
        else if (this == Authorization) onAuthorization();
        else if (this == Capture) onCapture();
        else if (this == Refund) onRefund();
        else if (this == Void) onVoid();
        else if (this == Dispute) onDispute();
        else if (this == AchCredit) onAchCredit();
        else if (this == AchDebit) onAchDebit();
        else if (this == ExpressBankCredit) onExpressBankCredit();
        else if (this == CardPayment) onCardPayment();
        else if (this == CardCredit) onCardCredit();
        else if (this == CardDebit) onCardDebit();
        else if (this == PurseCredit) onPurseCredit();
        else if (this == PurseDebit) onPurseDebit();
        else otherwise(Value);
    }
}
