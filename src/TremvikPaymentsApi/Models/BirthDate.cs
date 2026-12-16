using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record BirthDate
{
    [JsonPropertyName("day")]
    public required int Day { get; init; }

    [JsonPropertyName("month")]
    public required int Month { get; init; }

    [JsonPropertyName("year")]
    public required int Year { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
