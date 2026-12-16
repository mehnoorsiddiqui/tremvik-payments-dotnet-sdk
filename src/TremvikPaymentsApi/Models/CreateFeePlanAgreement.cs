using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record CreateFeePlanAgreement
{
    /// <summary>
    /// A unique identifier for a fee plan: the pricing terms, such as flat-rate or cost-plus, that an account
    /// is charged under its fee plan agreement. Use GET /accounts/{accountId}/fee-plans to list the fee plans
    /// available to assign to a given account.
    /// </summary>
    [JsonPropertyName("planId")]
    [MaxLength(36)]
    public required string PlanId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The account's active fee plan agreement to supersede. When set, that agreement is terminated and
    /// the new one takes its place in a single operation, so the account is never without an active fee
    /// plan agreement. This new agreement always receives a newly issued agreementId.
    /// <para>
    /// Omit it if the account doesn't already have an active fee plan agreement.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priorAgreementId")]
    [MaxLength(36)]
    public string? PriorAgreementId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
