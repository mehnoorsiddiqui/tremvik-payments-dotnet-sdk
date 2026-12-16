using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PendingLitigation>))]
public sealed class PendingLitigation : OpenStringEnum<PendingLitigation>
{
    private PendingLitigation(string value) : base(value)
    {
    }

    public static readonly PendingLitigation BankruptcyOrInsolvency = new("bankruptcy-or-insolvency");

    public static readonly PendingLitigation ConsumerProtectionOrClassAction = new(
        "consumer-protection-or-class-action");

    public static readonly PendingLitigation DataBreachOrPrivacy = new("data-breach-or-privacy");

    public static readonly PendingLitigation EmploymentOrWorkplaceDisputes = new("employment-or-workplace-disputes");

    public static readonly PendingLitigation FraudOrFinancialCrime = new("fraud-or-financial-crime");

    public static readonly PendingLitigation GovernmentEnforcementOrInvestigation = new(
        "government-enforcement-or-investigation");

    public static readonly PendingLitigation IntellectualProperty = new("intellectual-property");

    public static readonly PendingLitigation None = new("none");

    public static readonly PendingLitigation Other = new("other");

    public static readonly PendingLitigation PersonalInjuryOrMedical = new("personal-injury-or-medical");

    public TResult Match<TResult>(Func<TResult> onBankruptcyOrInsolvency,
        Func<TResult> onConsumerProtectionOrClassAction,
        Func<TResult> onDataBreachOrPrivacy,
        Func<TResult> onEmploymentOrWorkplaceDisputes,
        Func<TResult> onFraudOrFinancialCrime,
        Func<TResult> onGovernmentEnforcementOrInvestigation,
        Func<TResult> onIntellectualProperty,
        Func<TResult> onNone,
        Func<TResult> onOther,
        Func<TResult> onPersonalInjuryOrMedical,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BankruptcyOrInsolvency => onBankruptcyOrInsolvency(),
            _ when this == ConsumerProtectionOrClassAction => onConsumerProtectionOrClassAction(),
            _ when this == DataBreachOrPrivacy => onDataBreachOrPrivacy(),
            _ when this == EmploymentOrWorkplaceDisputes => onEmploymentOrWorkplaceDisputes(),
            _ when this == FraudOrFinancialCrime => onFraudOrFinancialCrime(),
            _ when this == GovernmentEnforcementOrInvestigation => onGovernmentEnforcementOrInvestigation(),
            _ when this == IntellectualProperty => onIntellectualProperty(),
            _ when this == None => onNone(),
            _ when this == Other => onOther(),
            _ when this == PersonalInjuryOrMedical => onPersonalInjuryOrMedical(),
            _ => otherwise(Value)
        };

    public void Match(Action onBankruptcyOrInsolvency,
        Action onConsumerProtectionOrClassAction,
        Action onDataBreachOrPrivacy,
        Action onEmploymentOrWorkplaceDisputes,
        Action onFraudOrFinancialCrime,
        Action onGovernmentEnforcementOrInvestigation,
        Action onIntellectualProperty,
        Action onNone,
        Action onOther,
        Action onPersonalInjuryOrMedical,
        Action<string> otherwise)
    {
        if (this == BankruptcyOrInsolvency) onBankruptcyOrInsolvency();
        else if (this == ConsumerProtectionOrClassAction) onConsumerProtectionOrClassAction();
        else if (this == DataBreachOrPrivacy) onDataBreachOrPrivacy();
        else if (this == EmploymentOrWorkplaceDisputes) onEmploymentOrWorkplaceDisputes();
        else if (this == FraudOrFinancialCrime) onFraudOrFinancialCrime();
        else if (this == GovernmentEnforcementOrInvestigation) onGovernmentEnforcementOrInvestigation();
        else if (this == IntellectualProperty) onIntellectualProperty();
        else if (this == None) onNone();
        else if (this == Other) onOther();
        else if (this == PersonalInjuryOrMedical) onPersonalInjuryOrMedical();
        else otherwise(Value);
    }
}
