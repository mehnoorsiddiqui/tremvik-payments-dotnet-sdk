using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// What to reverse. The service voids the payment if it can still be voided, and refunds it otherwise.
/// </summary>
public record CreateReversal
{
    /// <summary>
    /// How much to reverse, as a decimal amount. Leave it out to reverse the whole payment. If the payment is voided, the void covers the whole payment (for a card payment created with manual capture, everything still capturable); if it is refunded, this amount is refunded.
    /// <para>
    /// At most 2 decimal places (for example <c>12.50</c>): an amount with more is refused with a validation error.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amount")]
    public AmountDecimal? Amount { get; init; }

    /// <summary>
    /// Breakdown of the reversed amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountDetails")]
    public ReversalAmountDetails? AmountDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
