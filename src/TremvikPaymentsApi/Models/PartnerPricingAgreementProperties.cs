using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record PartnerPricingAgreementProperties
{
    /// <summary>
    /// The decimal-formatted numerical string of the revenue split for partner.
    /// <para>
    /// For example, 2.25% is '2.25'.
    /// </para>
    /// </summary>
    [JsonPropertyName("revenueShare")]
    public required string RevenueShare
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
