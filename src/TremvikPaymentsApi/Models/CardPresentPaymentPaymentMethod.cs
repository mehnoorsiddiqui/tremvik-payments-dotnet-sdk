using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A card used at point of sale terminal for a card present transaction as contained within a payment method.
/// </summary>
public record CardPresentPaymentPaymentMethod
{
    /// <summary>
    /// ID of the payment method.
    /// </summary>
    [JsonPropertyName("paymentMethodId")]
    public required string PaymentMethodId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("paymentMethodType")]
    public string PaymentMethodType { get; private init; } = "card-present-payment";

    /// <summary>
    /// Describes payment card details captured with tap or in-person payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terminalCard")]
    public TerminalCard? TerminalCard { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
