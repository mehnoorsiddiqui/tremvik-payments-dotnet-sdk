using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A velocity limit with its current runtime state.
/// </summary>
public record IssuedVelocityLimit
{
    /// <summary>
    /// The maximum amount in cents that can be spent in a given interval.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amount")]
    public long? Amount { get; init; }

    /// <summary>
    /// The maximum number of transactions allowed in the given interval.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public long? Count { get; init; }

    /// <summary>
    /// Specifies the time frame for a velocity limit. <c>per-transaction</c> applies to each individual authorization and never resets. Time-based intervals (where supported) reset at midnight ET.
    /// </summary>
    [JsonPropertyName("interval")]
    public required SpendIntervalLimit Interval
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The amount in cents already spent in the current interval.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountUsed")]
    public long? AmountUsed { get; init; }

    /// <summary>
    /// The amount in cents remaining in the current interval.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountRemaining")]
    public long? AmountRemaining { get; init; }

    /// <summary>
    /// The number of transactions already made in the current interval.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("countUsed")]
    public long? CountUsed { get; init; }

    /// <summary>
    /// The number of transactions remaining in the current interval.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("countRemaining")]
    public long? CountRemaining { get; init; }

    /// <summary>
    /// When the current interval resets. Absent for per-transaction limits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resetsOn")]
    public DateTimeOffset? ResetsOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
