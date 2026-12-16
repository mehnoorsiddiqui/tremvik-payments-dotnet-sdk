using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The results of the most recent card update request.
/// </summary>
public record CardRefresh
{
    /// <summary>
    /// Timestamp from the card network indicating when the card update was processed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedOn")]
    public DateTimeOffset? UpdatedOn { get; init; }

    /// <summary>
    /// The results of the card update request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateType")]
    public CardUpdateReason? UpdateType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
