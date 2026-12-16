using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The bank account type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BankAccountType>))]
public sealed class BankAccountType : OpenStringEnum<BankAccountType>
{
    private BankAccountType(string value) : base(value)
    {
    }

    public static readonly BankAccountType Checking = new("checking");

    public static readonly BankAccountType Savings = new("savings");

    public static readonly BankAccountType GeneralLedger = new("general-ledger");

    public static readonly BankAccountType Loan = new("loan");

    public TResult Match<TResult>(Func<TResult> onChecking,
        Func<TResult> onSavings,
        Func<TResult> onGeneralLedger,
        Func<TResult> onLoan,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Checking => onChecking(),
            _ when this == Savings => onSavings(),
            _ when this == GeneralLedger => onGeneralLedger(),
            _ when this == Loan => onLoan(),
            _ => otherwise(Value)
        };

    public void Match(Action onChecking,
        Action onSavings,
        Action onGeneralLedger,
        Action onLoan,
        Action<string> otherwise)
    {
        if (this == Checking) onChecking();
        else if (this == Savings) onSavings();
        else if (this == GeneralLedger) onGeneralLedger();
        else if (this == Loan) onLoan();
        else otherwise(Value);
    }
}
