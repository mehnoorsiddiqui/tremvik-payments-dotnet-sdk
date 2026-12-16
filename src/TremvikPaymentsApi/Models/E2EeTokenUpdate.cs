using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Wraps a compact-serialized JSON Web Encryption (JWE) token used for secure transmission of sensitive data (e.g., PCI information) through intermediaries.
/// This token is encrypted using the public key from /end-to-end-keys and wraps an AES key.
/// </summary>
public record E2EeTokenUpdate
{
    /// <summary>
    /// An <see href="https://datatracker.ietf.org/doc/html/rfc7516">RFC</see> compact-serialized JSON Web Encryption (JWE) token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("token")]
    public string? Token { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
