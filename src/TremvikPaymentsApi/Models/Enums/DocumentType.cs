using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Types of documents that can be uploaded.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DocumentType>))]
public sealed class DocumentType : OpenStringEnum<DocumentType>
{
    private DocumentType(string value) : base(value)
    {
    }

    public static readonly DocumentType DriversLicense = new("driversLicense");

    public static readonly DocumentType Passport = new("passport");

    public static readonly DocumentType UtilityBill = new("utilityBill");

    public static readonly DocumentType BankStatement = new("bankStatement");

    public TResult Match<TResult>(Func<TResult> onDriversLicense,
        Func<TResult> onPassport,
        Func<TResult> onUtilityBill,
        Func<TResult> onBankStatement,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DriversLicense => onDriversLicense(),
            _ when this == Passport => onPassport(),
            _ when this == UtilityBill => onUtilityBill(),
            _ when this == BankStatement => onBankStatement(),
            _ => otherwise(Value)
        };

    public void Match(Action onDriversLicense,
        Action onPassport,
        Action onUtilityBill,
        Action onBankStatement,
        Action<string> otherwise)
    {
        if (this == DriversLicense) onDriversLicense();
        else if (this == Passport) onPassport();
        else if (this == UtilityBill) onUtilityBill();
        else if (this == BankStatement) onBankStatement();
        else otherwise(Value);
    }
}
