using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Identifies a merchant by ID, descriptor pattern, or both. At least one of <c>networkId</c> or <c>descriptorPattern</c> must be set.
/// </summary>
public record MerchantEntry
{
    /// <summary>
    /// The merchant's unique identifier (ISO 8583 DE42), matched exactly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkId")]
    public string? NetworkId { get; init; }

    /// <summary>
    /// A case-insensitive RE2 regular expression matched against the merchant descriptor (ISO 8583 DE43).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("descriptorPattern")]
    public string? DescriptorPattern { get; init; }

    /// <summary>
    /// An optional label for this entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
