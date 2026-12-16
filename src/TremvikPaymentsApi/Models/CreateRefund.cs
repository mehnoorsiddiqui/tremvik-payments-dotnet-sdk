using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Specifies a partial amount to refund.
/// <para>
/// Send an empty object to refund the full amount of the original payment.
/// </para>
/// </summary>
public record CreateRefund
{
    /// <summary>
    /// How much to refund, as a decimal amount. It cannot be more than what is still refundable on the payment. Leave it out (send an empty object) to refund the whole payment.
    /// <para>
    /// At most 2 decimal places (for example <c>12.50</c>): an amount with more is refused with a validation error.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amount")]
    public AmountDecimal? Amount { get; init; }

    /// <summary>
    /// ID of the capture to refund. This field is only relevant for an auth-capture <c>card-payment</c> payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("captureId")]
    [MaxLength(36)]
    public string? CaptureId { get; init; }

    /// <summary>
    /// Breakdown of the refunded amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountDetails")]
    public RefundAmountDetails? AmountDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
