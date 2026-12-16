using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EvidenceType>))]
public sealed class EvidenceType : OpenStringEnum<EvidenceType>
{
    private EvidenceType(string value) : base(value)
    {
    }

    public static readonly EvidenceType Receipt = new("receipt");

    public static readonly EvidenceType ProofOfDelivery = new("proof-of-delivery");

    public static readonly EvidenceType CancelationPolicy = new("cancelation-policy");

    public static readonly EvidenceType ServiceAgreement = new("service-agreement");

    public static readonly EvidenceType CustomerCommunication = new("customer-communication");

    public static readonly EvidenceType GenericEvidence = new("generic-evidence");

    public static readonly EvidenceType CoverLetter = new("cover-letter");

    public static readonly EvidenceType Other = new("other");

    public TResult Match<TResult>(Func<TResult> onReceipt,
        Func<TResult> onProofOfDelivery,
        Func<TResult> onCancelationPolicy,
        Func<TResult> onServiceAgreement,
        Func<TResult> onCustomerCommunication,
        Func<TResult> onGenericEvidence,
        Func<TResult> onCoverLetter,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Receipt => onReceipt(),
            _ when this == ProofOfDelivery => onProofOfDelivery(),
            _ when this == CancelationPolicy => onCancelationPolicy(),
            _ when this == ServiceAgreement => onServiceAgreement(),
            _ when this == CustomerCommunication => onCustomerCommunication(),
            _ when this == GenericEvidence => onGenericEvidence(),
            _ when this == CoverLetter => onCoverLetter(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onReceipt,
        Action onProofOfDelivery,
        Action onCancelationPolicy,
        Action onServiceAgreement,
        Action onCustomerCommunication,
        Action onGenericEvidence,
        Action onCoverLetter,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == Receipt) onReceipt();
        else if (this == ProofOfDelivery) onProofOfDelivery();
        else if (this == CancelationPolicy) onCancelationPolicy();
        else if (this == ServiceAgreement) onServiceAgreement();
        else if (this == CustomerCommunication) onCustomerCommunication();
        else if (this == GenericEvidence) onGenericEvidence();
        else if (this == CoverLetter) onCoverLetter();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
