using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// An adjustment (correction) fee grouped by its statement line-item name.
/// </summary>
public record BillingAdjustment
{
    /// <summary>
    /// The name of the adjustment fee, shown as the statement line item.
    /// </summary>
    [JsonPropertyName("feeName")]
    public required string FeeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of adjustments with this fee name.
    /// </summary>
    [JsonPropertyName("count")]
    public required long Count { get; init; }

    /// <summary>
    /// The total amount for this fee name. May be negative for a credit/refund.
    /// </summary>
    [JsonPropertyName("amount")]
    public required AmountDecimal Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
