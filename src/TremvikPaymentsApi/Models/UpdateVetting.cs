using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record UpdateVetting
{
    [JsonPropertyName("averageTransactionSize")]
    public required long AverageTransactionSize { get; init; }

    [JsonPropertyName("maxTransactionSize")]
    public required long MaxTransactionSize { get; init; }

    [JsonPropertyName("averageMonthlyTransactionVolume")]
    public required long AverageMonthlyTransactionVolume { get; init; }

    [JsonPropertyName("volumeByCustomerType")]
    public required VolumeByCustomerType VolumeByCustomerType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("cardVolumeDistribution")]
    public required CardVolumeDistribution CardVolumeDistribution
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("fulfillment")]
    public required FulfillmentDetails Fulfillment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
