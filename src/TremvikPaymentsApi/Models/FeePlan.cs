using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record FeePlan
{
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
    /// The name of the fee plan.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the fee plan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Specifies the card processing pricing model
    /// </summary>
    [JsonPropertyName("cardAcquiringModel")]
    public required CardAcquiringModel CardAcquiringModel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional usage-based fees for this plan.
    /// </summary>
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

    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FeePlan? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PlanId.ValueEquals(other.PlanId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && CardAcquiringModel.ValueEquals(other.CardAcquiringModel)
            && BillableFees.ValueEquals(other.BillableFees)
            && MinimumCommitment.ValueEquals(other.MinimumCommitment)
            && MonthlyPlatformFee.ValueEquals(other.MonthlyPlatformFee)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PlanId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(CardAcquiringModel);
        hash.AddValue(BillableFees);
        hash.AddValue(MinimumCommitment);
        hash.AddValue(MonthlyPlatformFee);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
