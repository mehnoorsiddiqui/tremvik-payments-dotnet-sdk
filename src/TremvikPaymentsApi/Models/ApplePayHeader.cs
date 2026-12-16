using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Information needed to decrypt Apple Pay payment data.
/// <para>
/// Refer to <see href="https://developer.apple.com/documentation/passkit/payment-token-format-reference#Header-keys-and-values">Apple's documentation</see>
/// for more information.
/// </para>
/// </summary>
public record ApplePayHeader
{
    /// <summary>
    /// Base64-encoded ephemeral public key, used for ECC-encrypted payment data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemeralPublicKey")]
    public string? EphemeralPublicKey { get; init; }

    /// <summary>
    /// A base64-encoded, SHA-256 hash of the merchant's public key.
    /// </summary>
    [JsonPropertyName("publicKeyHash")]
    public required string PublicKeyHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A device-generated identifier for the transaction.
    /// </summary>
    [JsonPropertyName("transactionId")]
    public required string TransactionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
