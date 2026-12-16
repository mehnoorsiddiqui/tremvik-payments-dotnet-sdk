using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Occurrences to either create or modify.
/// </summary>
public record Occurrence
{
    /// <summary>
    /// If set to true, will cancel the occurrence. If set false will resume the occurrence. If unset leaves the value unchanged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canceled")]
    public bool? Canceled { get; init; }

    /// <summary>
    /// If set this defines what occurrence to modify, if invalid will fail the request.
    ///   If null or "" it defines to add a new occurrence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("occurrenceId")]
    public string? OccurrenceId { get; init; }

    /// <summary>
    /// Timestamp to run the payment after. Value must be into the future.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runOn")]
    public DateTimeOffset? RunOn { get; init; }

    /// <summary>
    /// Defines the attributes of a payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runPayment")]
    public CreateRunPayment? RunPayment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
