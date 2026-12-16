using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record VolumeByCustomerType
{
    [JsonPropertyName("businessToBusinessPercentage")]
    public required int BusinessToBusinessPercentage { get; init; }

    [JsonPropertyName("consumerToBusinessPercentage")]
    public required int ConsumerToBusinessPercentage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
