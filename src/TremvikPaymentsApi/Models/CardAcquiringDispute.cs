using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Details of a card dispute.
/// </summary>
public record CardAcquiringDispute
{
    /// <summary>
    /// ID of the dispute.
    /// </summary>
    [JsonPropertyName("disputeId")]
    public required string DisputeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the dispute was opened.
    /// </summary>
    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    /// <summary>
    /// The amount the cardholder disputes.
    /// </summary>
    [JsonPropertyName("amount")]
    public required Amount Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
