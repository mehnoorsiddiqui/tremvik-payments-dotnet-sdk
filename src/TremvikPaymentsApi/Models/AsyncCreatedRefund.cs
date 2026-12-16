using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Asynchronous refund response
/// </summary>
public record AsyncCreatedRefund
{
    /// <summary>
    /// ID of the refund that was created. The call returned before the card network answered, so look the refund up later to learn its outcome.
    /// </summary>
    [JsonPropertyName("refundId")]
    public required string RefundId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    /// <summary>
    /// An amount of money as a decimal string, for example "12.50" (twelve dollars and fifty cents).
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
