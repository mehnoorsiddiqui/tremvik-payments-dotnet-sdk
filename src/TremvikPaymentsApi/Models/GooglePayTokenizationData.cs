using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Contains the encrypted payment token from Google Pay.
/// <para>
///   The <c>token</c> field is a JSON-encoded string containing the ECv2 encrypted payment token.
/// </para>
/// </summary>
public record GooglePayTokenizationData
{
    /// <summary>
    /// The tokenization type. Always <c>PAYMENT_GATEWAY</c>.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("type")]
    public string Type { get; private init; } = "PAYMENT_GATEWAY";

    /// <summary>
    /// The ECv2 encrypted payment token, as a JSON-encoded string.
    /// </summary>
    [JsonPropertyName("token")]
    public required string Token
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
