using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A detailed breakdown of other card-related fees.
/// </summary>
public record OtherCardFees
{
    /// <summary>
    /// Fees for disputes.
    /// </summary>
    [JsonPropertyName("disputes")]
    public required BillingCountAndAmount Disputes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for card refresh services.
    /// </summary>
    [JsonPropertyName("cardRefresh")]
    public required BillingCountAndAmount CardRefresh
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for card verification.
    /// </summary>
    [JsonPropertyName("cardVerification")]
    public required BillingCountAndAmount CardVerification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for name verification.
    /// </summary>
    [JsonPropertyName("nameVerification")]
    public required BillingCountAndAmount NameVerification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total other card fees.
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
