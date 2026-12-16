using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record LinkedGooglePayPaymentMethod
{
    /// <summary>
    /// The new payment method's ID.
    /// </summary>
    [JsonPropertyName("paymentMethodId")]
    public required string PaymentMethodId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The payment method type that represents a payment network and directionality
    /// </summary>
    [JsonPropertyName("paymentMethodType")]
    public required PaymentMethodType PaymentMethodType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Describes a Google Pay token on a Tremvik account.
    /// </summary>
    [JsonPropertyName("googlePay")]
    public required GooglePayResponse GooglePay
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
