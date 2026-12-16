using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Whether a bank account is currently eligible to receive a new attestation.
/// </summary>
public record BankAccountAttestationEligibility
{
    /// <summary>
    /// Whether the calling account is allowlisted for the attestations feature. When <c>false</c>, <c>eligible</c> is always <c>false</c>.
    /// </summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    /// Whether the bank account currently meets the requirements to receive a new attestation.
    /// </summary>
    [JsonPropertyName("eligible")]
    public required bool Eligible { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
