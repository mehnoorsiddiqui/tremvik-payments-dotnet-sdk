using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The result of ingesting a deposit account into the deposit view.
/// </summary>
public record DepositAccountIngestedResponse
{
    /// <summary>
    /// The Tremvik account that owns the deposit view the account was ingested into.
    /// </summary>
    [JsonPropertyName("tremvikAccountId")]
    public required string TremvikAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The core banking source system that produced the ingested payload.
    /// </summary>
    [JsonPropertyName("sourceSystem")]
    public required SourceSystem SourceSystem
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the deposit account within the source system.
    /// </summary>
    [JsonPropertyName("sourceAccountId")]
    public required string SourceAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time the deposit account was ingested.
    /// </summary>
    [JsonPropertyName("ingestedAt")]
    public required DateTimeOffset IngestedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
