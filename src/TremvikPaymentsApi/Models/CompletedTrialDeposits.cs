using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record CompletedTrialDeposits
{
    [JsonInclude]
    [JsonPropertyName("status")]
    public string Status { get; private init; } = "verified";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
