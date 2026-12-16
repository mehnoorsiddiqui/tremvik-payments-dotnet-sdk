using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record WebhookDataVoidUpdated
{
    [JsonPropertyName("voidId")]
    public required string VoidId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("paymentId")]
    public required string PaymentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// State of a void: <c>pending</c> while it is processed, <c>completed</c> once the payment is voided, <c>failed</c> if it could not be voided (for example because the payment had already settled).
    /// </summary>
    [JsonPropertyName("status")]
    public required VoidStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
