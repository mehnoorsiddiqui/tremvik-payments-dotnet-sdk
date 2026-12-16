using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A detailed breakdown of platform fees. This field is deprecated and will be removed in a future release. Use accountFees.
/// </summary>
public record PlatformFees
{
    /// <summary>
    /// Fees associated with purse services.
    /// </summary>
    [JsonPropertyName("purseFee")]
    public required AmountDecimal PurseFee
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for PCI compliance.
    /// </summary>
    [JsonPropertyName("merchantPCIFee")]
    public required AmountDecimal MerchantPciFee
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total platform fees.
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
