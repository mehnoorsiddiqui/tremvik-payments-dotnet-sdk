using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Additional detail for a verification status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VerificationStatusDetail>))]
public sealed class VerificationStatusDetail : OpenStringEnum<VerificationStatusDetail>
{
    private VerificationStatusDetail(string value) : base(value)
    {
    }

    public static readonly VerificationStatusDetail FailedAutoVerify = new("failedAutoVerify");

    public static readonly VerificationStatusDetail DocDobMismatch = new("docDobMismatch");

    public static readonly VerificationStatusDetail DocNameMismatch = new("docNameMismatch");

    public static readonly VerificationStatusDetail DocAddressMismatch = new("docAddressMismatch");

    public static readonly VerificationStatusDetail DocNumberMismatch = new("docNumberMismatch");

    public static readonly VerificationStatusDetail DocIncomplete = new("docIncomplete");

    public static readonly VerificationStatusDetail DocFailedRisk = new("docFailedRisk");

    public static readonly VerificationStatusDetail PotentialAccountSanctionsMatch = new(
        "potentialAccountSanctionsMatch");

    public static readonly VerificationStatusDetail PotentialPrincipalSanctionsMatch = new(
        "potentialPrincipalSanctionsMatch");

    public static readonly VerificationStatusDetail FailedOther = new("failedOther");

    public TResult Match<TResult>(Func<TResult> onFailedAutoVerify,
        Func<TResult> onDocDobMismatch,
        Func<TResult> onDocNameMismatch,
        Func<TResult> onDocAddressMismatch,
        Func<TResult> onDocNumberMismatch,
        Func<TResult> onDocIncomplete,
        Func<TResult> onDocFailedRisk,
        Func<TResult> onPotentialAccountSanctionsMatch,
        Func<TResult> onPotentialPrincipalSanctionsMatch,
        Func<TResult> onFailedOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FailedAutoVerify => onFailedAutoVerify(),
            _ when this == DocDobMismatch => onDocDobMismatch(),
            _ when this == DocNameMismatch => onDocNameMismatch(),
            _ when this == DocAddressMismatch => onDocAddressMismatch(),
            _ when this == DocNumberMismatch => onDocNumberMismatch(),
            _ when this == DocIncomplete => onDocIncomplete(),
            _ when this == DocFailedRisk => onDocFailedRisk(),
            _ when this == PotentialAccountSanctionsMatch => onPotentialAccountSanctionsMatch(),
            _ when this == PotentialPrincipalSanctionsMatch => onPotentialPrincipalSanctionsMatch(),
            _ when this == FailedOther => onFailedOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailedAutoVerify,
        Action onDocDobMismatch,
        Action onDocNameMismatch,
        Action onDocAddressMismatch,
        Action onDocNumberMismatch,
        Action onDocIncomplete,
        Action onDocFailedRisk,
        Action onPotentialAccountSanctionsMatch,
        Action onPotentialPrincipalSanctionsMatch,
        Action onFailedOther,
        Action<string> otherwise)
    {
        if (this == FailedAutoVerify) onFailedAutoVerify();
        else if (this == DocDobMismatch) onDocDobMismatch();
        else if (this == DocNameMismatch) onDocNameMismatch();
        else if (this == DocAddressMismatch) onDocAddressMismatch();
        else if (this == DocNumberMismatch) onDocNumberMismatch();
        else if (this == DocIncomplete) onDocIncomplete();
        else if (this == DocFailedRisk) onDocFailedRisk();
        else if (this == PotentialAccountSanctionsMatch) onPotentialAccountSanctionsMatch();
        else if (this == PotentialPrincipalSanctionsMatch) onPotentialPrincipalSanctionsMatch();
        else if (this == FailedOther) onFailedOther();
        else otherwise(Value);
    }
}
