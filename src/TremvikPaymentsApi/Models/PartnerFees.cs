using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Monthly partner costs that are charged separately and not included in residual subtotal (e.g. platform fees, minimums).
/// </summary>
public record PartnerFees
{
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
    /// Fixed recurring fee for the billing period regardless of usage.
    /// </summary>
    [JsonPropertyName("monthlyPlatform")]
    public required AmountDecimal MonthlyPlatform
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total partner fees.
    /// </summary>
    [JsonPropertyName("total")]
    public required AmountDecimal Total
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
