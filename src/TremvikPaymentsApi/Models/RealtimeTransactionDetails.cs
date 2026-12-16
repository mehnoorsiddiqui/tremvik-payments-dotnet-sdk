using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// DEPRECATED: use <c>ExpressBankTransactionDetails</c> instead. Realtime specific details about the transaction.
/// </summary>
public record RealtimeTransactionDetails
{
    /// <summary>
    /// Status of a transaction within the Realtime lifecycle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public RealtimeTransactionStatus? Status { get; init; }

    /// <summary>
    /// Response code returned by network on failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkResponseCode")]
    public string? NetworkResponseCode { get; init; }

    /// <summary>
    /// Status codes for Realtime failures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureCode")]
    public RealtimeFailureCode? FailureCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initiatedOn")]
    public DateTimeOffset? InitiatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedOn")]
    public DateTimeOffset? CompletedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedOn")]
    public DateTimeOffset? FailedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceptedWithoutPostingOn")]
    public DateTimeOffset? AcceptedWithoutPostingOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
