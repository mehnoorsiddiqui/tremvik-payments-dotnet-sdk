using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A detailed breakdown of instant payment fees.
/// </summary>
public record InstantPaymentFees
{
    /// <summary>
    /// Fees for Realtime credit transactions.
    /// </summary>
    [JsonPropertyName("realtimeCreditTransaction")]
    public required BillingCountAndAmount RealtimeCreditTransaction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for Realtime declines.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("realtimeDecline")]
    public BillingCountAndAmount? RealtimeDecline { get; init; }

    /// <summary>
    /// Fees for card-credit transactions.
    /// </summary>
    [JsonPropertyName("cardCreditTransaction")]
    public required BillingCountAndAmount CardCreditTransaction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for card-credit declines.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardCreditDecline")]
    public BillingCountAndAmount? CardCreditDecline { get; init; }

    /// <summary>
    /// Fees for card-debit transactions.
    /// </summary>
    [JsonPropertyName("cardDebitTransaction")]
    public required BillingCountAndAmount CardDebitTransaction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for card-debit declines.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardDebitDecline")]
    public BillingCountAndAmount? CardDebitDecline { get; init; }

    /// <summary>
    /// Fees for card-debit refunds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardDebitRefund")]
    public BillingCountAndAmount? CardDebitRefund { get; init; }

    /// <summary>
    /// Fees for instant payment verifications.
    /// </summary>
    [JsonPropertyName("instantVerification")]
    public required BillingCountAndAmount InstantVerification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total instant payment fees.
    /// </summary>
    [JsonPropertyName("total")]
    public required BillingCountAndAmount Total
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
