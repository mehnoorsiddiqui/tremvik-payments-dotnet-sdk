using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record FulfillmentDetails
{
    [JsonPropertyName("hasPhysicalGoods")]
    public required bool HasPhysicalGoods { get; init; }

    [JsonPropertyName("isShippingProduct")]
    public required bool IsShippingProduct { get; init; }

    [JsonPropertyName("shipmentDurationDays")]
    public required long ShipmentDurationDays { get; init; }

    [JsonPropertyName("returnPolicy")]
    public required ReturnPolicyType ReturnPolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
