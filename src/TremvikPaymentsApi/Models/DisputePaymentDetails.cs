using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record DisputePaymentDetails
{
    /// <summary>
    /// The disputed payment's ID.
    /// </summary>
    [JsonPropertyName("paymentId")]
    public required string PaymentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
