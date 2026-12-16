using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record CardPaymentPaymentMethod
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
    public string PaymentMethodType { get; private init; } = "card-payment";

    /// <summary>
    /// A card as contained within a payment method.
    /// </summary>
    [JsonPropertyName("card")]
    public required PaymentMethodsCard Card
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
