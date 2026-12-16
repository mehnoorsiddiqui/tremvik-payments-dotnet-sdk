using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The network and direction used to move funds for a payment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentType>))]
public sealed class PaymentType : OpenStringEnum<PaymentType>
{
    private PaymentType(string value) : base(value)
    {
    }

    public static readonly PaymentType CardPayment = new("card-payment");

    public static readonly PaymentType CardCredit = new("card-credit");

    public static readonly PaymentType CardDebit = new("card-debit");

    public static readonly PaymentType AchDebit = new("ach-debit");

    public static readonly PaymentType AchCredit = new("ach-credit");

    public static readonly PaymentType AchDebitToAchCredit = new("ach-debit-to-ach-credit");

    public static readonly PaymentType ExpressBankCredit = new("express-bank-credit");

    public static readonly PaymentType Purse = new("purse");

    public TResult Match<TResult>(Func<TResult> onCardPayment,
        Func<TResult> onCardCredit,
        Func<TResult> onCardDebit,
        Func<TResult> onAchDebit,
        Func<TResult> onAchCredit,
        Func<TResult> onAchDebitToAchCredit,
        Func<TResult> onExpressBankCredit,
        Func<TResult> onPurse,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CardPayment => onCardPayment(),
            _ when this == CardCredit => onCardCredit(),
            _ when this == CardDebit => onCardDebit(),
            _ when this == AchDebit => onAchDebit(),
            _ when this == AchCredit => onAchCredit(),
            _ when this == AchDebitToAchCredit => onAchDebitToAchCredit(),
            _ when this == ExpressBankCredit => onExpressBankCredit(),
            _ when this == Purse => onPurse(),
            _ => otherwise(Value)
        };

    public void Match(Action onCardPayment,
        Action onCardCredit,
        Action onCardDebit,
        Action onAchDebit,
        Action onAchCredit,
        Action onAchDebitToAchCredit,
        Action onExpressBankCredit,
        Action onPurse,
        Action<string> otherwise)
    {
        if (this == CardPayment) onCardPayment();
        else if (this == CardCredit) onCardCredit();
        else if (this == CardDebit) onCardDebit();
        else if (this == AchDebit) onAchDebit();
        else if (this == AchCredit) onAchCredit();
        else if (this == AchDebitToAchCredit) onAchDebitToAchCredit();
        else if (this == ExpressBankCredit) onExpressBankCredit();
        else if (this == Purse) onPurse();
        else otherwise(Value);
    }
}
