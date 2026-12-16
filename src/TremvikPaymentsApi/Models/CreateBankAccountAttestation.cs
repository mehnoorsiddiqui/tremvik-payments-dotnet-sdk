using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Request body for creating a R29 re-authorization attestation for an errored bank account.
/// </summary>
public record CreateBankAccountAttestation
{
    /// <summary>
    /// Date on which new authorization was obtained from the receiver, formatted as YYYY-MM-DD.
    /// </summary>
    [JsonPropertyName("attestedAt")]
    public required DateTimeOffset AttestedAt { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
