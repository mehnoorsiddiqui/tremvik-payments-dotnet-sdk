using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// This is used by Tremvik.js with a Aggregator reseller relationship. The details of a Aggregator link integration for a linked funding source.
/// <para>
/// You can simulate linking bank accounts with Aggregator in test mode.
/// </para>
/// <para>
/// Aggregator's <c>sandbox</c> environment - (requires Aggregator reseller setup with Tremvik). When linking a bank account to a <c>sandbox</c> account using a Aggregator
/// public token it will utilize Aggregator's sandbox environment. The Aggregator public token provided must be generated from Aggregator's sandbox environment.
/// Please see &lt;a href="https://docs.tremvik.example" target="_blank"&gt;Aggregator's sandbox documentation&lt;/a&gt; for more
/// details.
/// </para>
/// </summary>
public record AggregatorLinkIntegration
{
    [JsonPropertyName("publicToken")]
    public required string PublicToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
