using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes which fields of a bank account attestation request failed validation.
/// </summary>
public record BankAccountAttestationValidationErrorError
{
    /// <summary>
    /// Populated when <c>attestedAt</c> is missing, malformed, before the bank account's most recent R29 return, or a future date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attestedAt")]
    public string? AttestedAt { get; init; }

    /// <summary>
    /// Populated when <c>description</c> is missing or exceeds the maximum length.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
