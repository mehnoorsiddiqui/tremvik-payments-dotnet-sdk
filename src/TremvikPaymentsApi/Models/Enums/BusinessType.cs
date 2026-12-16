using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The type of entity represented by this business.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BusinessType>))]
public sealed class BusinessType : OpenStringEnum<BusinessType>
{
    private BusinessType(string value) : base(value)
    {
    }

    public static readonly BusinessType SoleProprietorship = new("soleProprietorship");

    public static readonly BusinessType UnincorporatedAssociation = new("unincorporatedAssociation");

    public static readonly BusinessType Trust = new("trust");

    public static readonly BusinessType PublicCorporation = new("publicCorporation");

    public static readonly BusinessType PrivateCorporation = new("privateCorporation");

    public static readonly BusinessType Llc = new("llc");

    public static readonly BusinessType Partnership = new("partnership");

    public static readonly BusinessType UnincorporatedNonProfit = new("unincorporatedNonProfit");

    public static readonly BusinessType IncorporatedNonProfit = new("incorporatedNonProfit");

    public static readonly BusinessType GovernmentEntity = new("governmentEntity");

    public TResult Match<TResult>(Func<TResult> onSoleProprietorship,
        Func<TResult> onUnincorporatedAssociation,
        Func<TResult> onTrust,
        Func<TResult> onPublicCorporation,
        Func<TResult> onPrivateCorporation,
        Func<TResult> onLlc,
        Func<TResult> onPartnership,
        Func<TResult> onUnincorporatedNonProfit,
        Func<TResult> onIncorporatedNonProfit,
        Func<TResult> onGovernmentEntity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SoleProprietorship => onSoleProprietorship(),
            _ when this == UnincorporatedAssociation => onUnincorporatedAssociation(),
            _ when this == Trust => onTrust(),
            _ when this == PublicCorporation => onPublicCorporation(),
            _ when this == PrivateCorporation => onPrivateCorporation(),
            _ when this == Llc => onLlc(),
            _ when this == Partnership => onPartnership(),
            _ when this == UnincorporatedNonProfit => onUnincorporatedNonProfit(),
            _ when this == IncorporatedNonProfit => onIncorporatedNonProfit(),
            _ when this == GovernmentEntity => onGovernmentEntity(),
            _ => otherwise(Value)
        };

    public void Match(Action onSoleProprietorship,
        Action onUnincorporatedAssociation,
        Action onTrust,
        Action onPublicCorporation,
        Action onPrivateCorporation,
        Action onLlc,
        Action onPartnership,
        Action onUnincorporatedNonProfit,
        Action onIncorporatedNonProfit,
        Action onGovernmentEntity,
        Action<string> otherwise)
    {
        if (this == SoleProprietorship) onSoleProprietorship();
        else if (this == UnincorporatedAssociation) onUnincorporatedAssociation();
        else if (this == Trust) onTrust();
        else if (this == PublicCorporation) onPublicCorporation();
        else if (this == PrivateCorporation) onPrivateCorporation();
        else if (this == Llc) onLlc();
        else if (this == Partnership) onPartnership();
        else if (this == UnincorporatedNonProfit) onUnincorporatedNonProfit();
        else if (this == IncorporatedNonProfit) onIncorporatedNonProfit();
        else if (this == GovernmentEntity) onGovernmentEntity();
        else otherwise(Value);
    }
}
