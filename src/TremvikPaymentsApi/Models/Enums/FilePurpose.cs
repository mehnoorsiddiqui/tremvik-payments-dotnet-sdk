using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The purpose of the file being uploaded.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FilePurpose>))]
public sealed class FilePurpose : OpenStringEnum<FilePurpose>
{
    private FilePurpose(string value) : base(value)
    {
    }

    public static readonly FilePurpose BusinessVerification = new("business_verification");

    public static readonly FilePurpose PrincipalVerification = new("principal_verification");

    public static readonly FilePurpose IndividualVerification = new("individual_verification");

    public static readonly FilePurpose MerchantVetting = new("merchant_vetting");

    public static readonly FilePurpose AccountRequirement = new("account_requirement");

    public static readonly FilePurpose IdentityVerification = new("identity_verification");

    public TResult Match<TResult>(Func<TResult> onBusinessVerification,
        Func<TResult> onPrincipalVerification,
        Func<TResult> onIndividualVerification,
        Func<TResult> onMerchantVetting,
        Func<TResult> onAccountRequirement,
        Func<TResult> onIdentityVerification,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BusinessVerification => onBusinessVerification(),
            _ when this == PrincipalVerification => onPrincipalVerification(),
            _ when this == IndividualVerification => onIndividualVerification(),
            _ when this == MerchantVetting => onMerchantVetting(),
            _ when this == AccountRequirement => onAccountRequirement(),
            _ when this == IdentityVerification => onIdentityVerification(),
            _ => otherwise(Value)
        };

    public void Match(Action onBusinessVerification,
        Action onPrincipalVerification,
        Action onIndividualVerification,
        Action onMerchantVetting,
        Action onAccountRequirement,
        Action onIdentityVerification,
        Action<string> otherwise)
    {
        if (this == BusinessVerification) onBusinessVerification();
        else if (this == PrincipalVerification) onPrincipalVerification();
        else if (this == IndividualVerification) onIndividualVerification();
        else if (this == MerchantVetting) onMerchantVetting();
        else if (this == AccountRequirement) onAccountRequirement();
        else if (this == IdentityVerification) onIdentityVerification();
        else otherwise(Value);
    }
}
