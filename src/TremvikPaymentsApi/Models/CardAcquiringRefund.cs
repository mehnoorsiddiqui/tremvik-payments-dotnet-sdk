using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Details of a card refund.
/// </summary>
public record CardAcquiringRefund
{
    /// <summary>
    /// Identifier for the refund.
    /// </summary>
    [JsonPropertyName("refundId")]
    public required string RefundId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the refund was created.
    /// </summary>
    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonPropertyName("updatedOn")]
    public required DateTimeOffset UpdatedOn { get; init; }

    /// <summary>
    /// State of the refund. The card result in the same refund gives the card network's view.
    /// </summary>
    [JsonPropertyName("status")]
    public required RefundStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How much this refund returns to the cardholder, as a decimal amount.
    /// </summary>
    [JsonPropertyName("amount")]
    public required AmountDecimal Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the capture refunded for an auth-capture <c>card-payment</c> payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("captureId")]
    [MaxLength(36)]
    public string? CaptureId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountDetails")]
    public RefundAmountDetails? AmountDetails { get; init; }

    /// <summary>
    /// What the card network reported for this refund; <c>cardPayment.failure_code</c> says why a refund failed.
    /// </summary>
    [JsonPropertyName("processingDetails")]
    public required RefundProcessingDetails ProcessingDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
