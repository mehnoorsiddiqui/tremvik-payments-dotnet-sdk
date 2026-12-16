using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record FeePlanAgreement
{
    /// <summary>
    /// A unique identifier for a Tremvik resource. Supports UUID format (xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx) or typed format with base32-encoded UUID and type suffix (e.g., kuoaydiojf7uszaokc2ggnaaaa_xfer).
    /// </summary>
    [JsonPropertyName("agreementId")]
    [MaxLength(36)]
    public required string AgreementId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for a Tremvik resource. Supports UUID format (xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx) or typed format with base32-encoded UUID and type suffix (e.g., kuoaydiojf7uszaokc2ggnaaaa_xfer).
    /// </summary>
    [JsonPropertyName("planId")]
    [MaxLength(36)]
    public required string PlanId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for a Tremvik resource. Supports UUID format (xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx) or typed format with base32-encoded UUID and type suffix (e.g., kuoaydiojf7uszaokc2ggnaaaa_xfer).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    [MaxLength(36)]
    public string? AccountId { get; init; }

    /// <summary>
    /// The name of the agreement.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the agreement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("acceptedOn")]
    public required DateTimeOffset AcceptedOn { get; init; }

    [JsonPropertyName("status")]
    public required FeePlanAgreementStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the card processing pricing model
    /// </summary>
    [JsonPropertyName("cardAcquiringModel")]
    public required CardAcquiringModel CardAcquiringModel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("billableFees")]
    public required IReadOnlyList<BillableFee> BillableFees
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The minimum spending amount that must be met in the billing period. If actual usage is below the minimum amount, account is charged the difference.
    /// </summary>
    [JsonPropertyName("minimumCommitment")]
    public required AmountDecimal MinimumCommitment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fixed recurring amount paid in the billing period regardless of usage.
    /// </summary>
    [JsonPropertyName("monthlyPlatformFee")]
    public required AmountDecimal MonthlyPlatformFee
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The agreement this one replaced. Only set when the agreement was created by replacing another.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priorAgreementId")]
    [MaxLength(36)]
    public string? PriorAgreementId { get; init; }

    /// <summary>
    /// The date and time the prior agreement was terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priorAgreementTerminatedOn")]
    public DateTimeOffset? PriorAgreementTerminatedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FeePlanAgreement? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgreementId.ValueEquals(other.AgreementId)
            && PlanId.ValueEquals(other.PlanId)
            && AccountId.ValueEquals(other.AccountId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && AcceptedOn.ValueEquals(other.AcceptedOn)
            && Status.ValueEquals(other.Status)
            && CardAcquiringModel.ValueEquals(other.CardAcquiringModel)
            && BillableFees.ValueEquals(other.BillableFees)
            && MinimumCommitment.ValueEquals(other.MinimumCommitment)
            && MonthlyPlatformFee.ValueEquals(other.MonthlyPlatformFee)
            && PriorAgreementId.ValueEquals(other.PriorAgreementId)
            && PriorAgreementTerminatedOn.ValueEquals(other.PriorAgreementTerminatedOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgreementId);
        hash.AddValue(PlanId);
        hash.AddValue(AccountId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(AcceptedOn);
        hash.AddValue(Status);
        hash.AddValue(CardAcquiringModel);
        hash.AddValue(BillableFees);
        hash.AddValue(MinimumCommitment);
        hash.AddValue(MonthlyPlatformFee);
        hash.AddValue(PriorAgreementId);
        hash.AddValue(PriorAgreementTerminatedOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
