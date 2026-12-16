using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The risk rules that contributed to a payment's risk decision.
/// <para>
/// This information has limited availability and must be enabled for your account by Tremvik.
/// </para>
/// </summary>
public record PartnerRiskOutcomesResponse
{
    /// <summary>
    /// Identifier of the payment these outcomes belong to.
    /// </summary>
    [JsonPropertyName("paymentId")]
    [MaxLength(36)]
    public required string PaymentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The risk rules that contributed to the decision. May be empty when no rules are disclosed.
    /// </summary>
    [JsonPropertyName("contributingRules")]
    public required IReadOnlyList<ContributingRule> ContributingRules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PartnerRiskOutcomesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PaymentId.ValueEquals(other.PaymentId)
            && ContributingRules.ValueEquals(other.ContributingRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PaymentId);
        hash.AddValue(ContributingRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
