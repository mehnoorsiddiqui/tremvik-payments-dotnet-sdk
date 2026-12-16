using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record Residual
{
    /// <summary>
    /// Unique identifier for this residual payment calculation.
    /// </summary>
    [JsonPropertyName("residualId")]
    [MaxLength(36)]
    public required string ResidualId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The partner account ID this residual belongs to.
    /// </summary>
    [JsonPropertyName("partnerAccountId")]
    [MaxLength(36)]
    public required string PartnerAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Start date and time of the residual calculation period.
    /// </summary>
    [JsonPropertyName("periodStart")]
    public required DateTimeOffset PeriodStart { get; init; }

    /// <summary>
    /// End date and time of the residual calculation period.
    /// </summary>
    [JsonPropertyName("periodEnd")]
    public required DateTimeOffset PeriodEnd { get; init; }

    /// <summary>
    /// Total amount of merchant fees collected during the period. This represents the partner's revenue from merchant fees.
    /// </summary>
    [JsonPropertyName("merchantFees")]
    public required AmountDecimal MerchantFees
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Partner's total cost (buy rate) during the period.
    /// </summary>
    [JsonPropertyName("partnerCost")]
    public required AmountDecimal PartnerCost
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Net income calculated as merchant fee revenue minus partner costs.
    /// </summary>
    [JsonPropertyName("netIncome")]
    public required AmountDecimal NetIncome
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revenue share percentage the partner receives, expressed as a decimal string (e.g., "25.00" for 25%).
    /// </summary>
    [JsonPropertyName("revenueShare")]
    public required string RevenueShare
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The amount the partner receives as their share of the net income (netIncome × revenueShare).
    /// </summary>
    [JsonPropertyName("residualAmount")]
    public required AmountDecimal ResidualAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Timestamp when the residual was created.
    /// </summary>
    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    /// <summary>
    /// Timestamp when the residual was last updated.
    /// </summary>
    [JsonPropertyName("updatedOn")]
    public required DateTimeOffset UpdatedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
