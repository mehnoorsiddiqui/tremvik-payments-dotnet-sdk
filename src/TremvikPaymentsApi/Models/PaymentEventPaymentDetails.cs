using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record PaymentEventPaymentDetails
{
    /// <summary>
    /// Status of a payment.
    /// <para>
    /// <c>settled</c> is the final status of a successful card payment, one paid from a <c>card-payment</c>, <c>card-present-payment</c>, <c>apple-pay</c> or <c>google-pay</c> payment method: those end as <c>settled</c>, never <c>completed</c>. Other payments still end as <c>completed</c>.
    /// </para>
    /// </summary>
    [JsonPropertyName("status")]
    public required PaymentStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
