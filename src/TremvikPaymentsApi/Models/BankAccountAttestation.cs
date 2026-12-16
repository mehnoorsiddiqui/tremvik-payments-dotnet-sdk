using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// An attestation that a new authorization was obtained for a R29-errored bank account.
/// </summary>
public record BankAccountAttestation
{
    /// <summary>
    /// ID of the created attestation.
    /// </summary>
    [JsonPropertyName("attestationId")]
    public required string AttestationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the bank account the attestation belongs to.
    /// </summary>
    [JsonPropertyName("bankAccountId")]
    public required string BankAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the Tremvik account the bank account is linked to.
    /// </summary>
    [JsonPropertyName("accountId")]
    public required string AccountId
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
