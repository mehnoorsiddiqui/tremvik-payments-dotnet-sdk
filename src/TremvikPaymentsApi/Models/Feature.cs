using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Renamed in this version: <c>status</c> is <c>state</c>, <c>disabledReason</c> is <c>stateReason</c>, and the timestamps end in <c>At</c> (<c>createdAt</c>, <c>updatedAt</c>, <c>disabledAt</c>).
/// </summary>
public record Feature
{
    /// <summary>
    /// Which feature of the account this entry is about.
    /// </summary>
    [JsonPropertyName("feature")]
    public required FeatureId FeatureValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("accountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether the feature can be used: <c>enabled</c> when it can, <c>pending</c> or <c>in-review</c> while it is being checked, <c>disabled</c> when it was turned off or refused.
    /// </summary>
    [JsonPropertyName("state")]
    public required FeatureStatus State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Represents individual and business data necessary to facilitate the enabling of a feature for an account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requirements")]
    public FeatureRequirement? Requirements { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateReason")]
    public string? StateReason { get; init; }

    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disabledAt")]
    public DateTimeOffset? DisabledAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
