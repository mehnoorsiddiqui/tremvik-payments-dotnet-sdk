using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record ApplePayPaymentInstrument
{
    /// <summary>
    /// ID of the payment method.
    /// </summary>
    [JsonPropertyName("paymentMethodId")]
    public required Guid PaymentMethodId { get; init; }

    [JsonInclude]
    [JsonPropertyName("paymentMethodType")]
    public string PaymentMethodType { get; private init; } = "apple-pay";

    /// <summary>
    /// Describes an Apple Pay token on a Tremvik account.
    /// </summary>
    [JsonPropertyName("applePay")]
    public required ApplePayResponse ApplePay
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
