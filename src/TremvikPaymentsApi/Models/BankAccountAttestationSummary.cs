using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A partner-visible summary of a bank account attestation.
/// </summary>
public record BankAccountAttestationSummary
{
    /// <summary>
    /// ID of the attestation.
    /// </summary>
    [JsonPropertyName("attestationId")]
    public required string AttestationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Freeform text description describing how the authorization was obtained.
    /// </summary>
    [JsonPropertyName("description")]
    [MaxLength(500)]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Timestamp at which the attestation was created.
    /// </summary>
    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    /// <summary>
    /// Date on which new authorization was obtained from the receiver, formatted as YYYY-MM-DD.
    /// </summary>
    [JsonPropertyName("attestedAt")]
    public required DateTimeOffset AttestedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
