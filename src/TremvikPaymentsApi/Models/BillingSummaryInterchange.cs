using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A summary of interchange fees by card brand.
/// </summary>
public record BillingSummaryInterchange
{
    /// <summary>
    /// Total interchange fees for Visa.
    /// </summary>
    [JsonPropertyName("visa")]
    public required AmountDecimal Visa
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total interchange fees for Mastercard.
    /// </summary>
    [JsonPropertyName("mastercard")]
    public required AmountDecimal Mastercard
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total interchange fees for Discover.
    /// </summary>
    [JsonPropertyName("discover")]
    public required AmountDecimal Discover
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total interchange fees for American Express.
    /// </summary>
    [JsonPropertyName("americanExpress")]
    public required AmountDecimal AmericanExpress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
