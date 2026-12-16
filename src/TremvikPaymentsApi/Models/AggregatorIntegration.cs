using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The details of a Aggregator processor integration for a linked funding source.
/// <para>
/// <c>sandbox</c> - When linking a bank account to a <c>sandbox</c> account using a Aggregator processor token a default bank account
/// response will be used. The following default data will be used to generate the bank account in this flow:
/// </para>
/// <code>
///   RoutingNumber: "011401533",
///   AccountNumber: "1111222233330000",
///   AccountType:   "checking",
///   Mask:          "0000"
/// </code>
/// </summary>
public record AggregatorIntegration
{
    [JsonPropertyName("token")]
    public required string Token
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
