using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record BasicPaymentInstrument
{
    /// <summary>
    /// ID of the payment method.
    /// </summary>
    [JsonPropertyName("paymentMethodId")]
    public required Guid PaymentMethodId { get; init; }

    /// <summary>
    /// The payment method type that represents a payment network and directionality
    /// </summary>
    [JsonPropertyName("paymentMethodType")]
    public required PaymentInstrumentType PaymentMethodType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
