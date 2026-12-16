using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Vetting data for the <c>card-program</c> feature.
/// <para>
/// Spend cards are funded from the account's card-program purse before they can be spent, so estimated activity is the only data collected.
/// </para>
/// </summary>
public record CardProgram
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimatedActivity")]
    public EstimatedActivity? EstimatedActivity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
