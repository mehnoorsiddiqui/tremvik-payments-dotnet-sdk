using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Where funds for a payment originate. For the source, you must include exactly one of <c>paymentMethodId</c>, <c>paymentToken</c>, or <c>paymentId</c>.
/// </summary>
public record CreatePaymentSource
{
    /// <summary>
    /// A <c>paymentId</c> is used to create a payment group,
    /// associating the new payment with a parent payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentId")]
    public string? PaymentId { get; init; }

    /// <summary>
    /// ID of the payment method to take the funds from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentMethodId")]
    public string? PaymentMethodId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentToken")]
    public string? PaymentToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
