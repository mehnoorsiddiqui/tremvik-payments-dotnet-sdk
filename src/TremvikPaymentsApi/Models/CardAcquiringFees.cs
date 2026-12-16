using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A detailed breakdown of card acquiring fees by card brand.
/// </summary>
public record CardAcquiringFees
{
    /// <summary>
    /// Fees associated with Visa transactions.
    /// </summary>
    [JsonPropertyName("visa")]
    public required CardBrandFees Visa
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees associated with Mastercard transactions.
    /// </summary>
    [JsonPropertyName("mastercard")]
    public required CardBrandFees Mastercard
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees associated with Discover transactions.
    /// </summary>
    [JsonPropertyName("discover")]
    public required CardBrandFees Discover
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees associated with American Express transactions.
    /// </summary>
    [JsonPropertyName("americanExpress")]
    public required CardBrandFees AmericanExpress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
