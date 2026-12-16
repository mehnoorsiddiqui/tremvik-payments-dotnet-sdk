using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record SpendVelocityLimit
{
    /// <summary>
    /// The maximum amount in cents that can be spent in a given interval.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amount")]
    public long? Amount { get; init; }

    /// <summary>
    /// The maximum number of transactions allowed in the given interval. At least one of <c>amount</c> or <c>count</c> must be set.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
