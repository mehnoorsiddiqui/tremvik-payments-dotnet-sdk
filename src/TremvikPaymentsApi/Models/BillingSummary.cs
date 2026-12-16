using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A summary of all fees included in a statement.
/// </summary>
public record BillingSummary
{
    /// <summary>
    /// A summary of card acquiring fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardAcquiring")]
    public CardAcquiring? CardAcquiring { get; init; }

    /// <summary>
    /// A summary of ACH fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ach")]
    public BillingSummaryDetails? Ach { get; init; }

    /// <summary>
    /// A summary of instant payment fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instantPayments")]
    public BillingSummaryDetails? InstantPayments { get; init; }

    /// <summary>
    /// The total amount of platform fees. This field is deprecated and will be removed in a future release. Use summary.accountFees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformFees")]
    public AmountDecimal? PlatformFees { get; init; }

    /// <summary>
    /// A summary of account fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountFees")]
    public BillingSummaryDetails? AccountFees { get; init; }

    /// <summary>
    /// The total amount of adjustment fees. This field is deprecated and will be removed in a future release. Use adjustments.total.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adjustmentFees")]
    public AmountDecimal? AdjustmentFees { get; init; }

    /// <summary>
    /// The total amount of other card fees. This field is deprecated and will be removed in a future release. Use summary.otherCardFees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otherFees")]
    public AmountDecimal? OtherFees { get; init; }

    /// <summary>
    /// A summary of other card fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otherCardFees")]
    public BillingSummaryDetails? OtherCardFees { get; init; }

    /// <summary>
    /// The total amount of all fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public AmountDecimal? Total { get; init; }

    /// <summary>
    /// Total net revenue after deducting total partner fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("netIncomeSubtotal")]
    public BillingSummaryDetails? NetIncomeSubtotal { get; init; }

    /// <summary>
    /// Partner’s share of the net income, expressed as a percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revenueShare")]
    public string? RevenueShare { get; init; }

    /// <summary>
    /// The portion of net income allocated to the partner before monthly partner costs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("residualSubtotal")]
    public AmountDecimal? ResidualSubtotal { get; init; }

    /// <summary>
    /// Monthly partner costs that are charged separately and not included in residual subtotal (e.g. platform fees, minimums).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monthlyPartnerCosts")]
    public PartnerFees? MonthlyPartnerCosts { get; init; }

    /// <summary>
    /// Final partner payment after deducting monthlyPartnerCosts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("netPartnerPayment")]
    public AmountDecimal? NetPartnerPayment { get; init; }

    /// <summary>
    /// Final partner payment after deducting monthlyPartnerCosts and any adjustments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalNetPartnerPayment")]
    public AmountDecimal? TotalNetPartnerPayment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
