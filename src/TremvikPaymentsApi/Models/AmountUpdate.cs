using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record AmountUpdate
{
    /// <summary>
    /// A 3-letter ISO 4217 currency code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    [RegularExpression("^[A-Za-z]{3}$")]
    public string? Currency { get; init; }

    /// <summary>
    /// Quantity in the smallest unit of the specified currency.
    /// <para>
    /// In USD this is cents, for example, $12.04 is 1204 and $0.99 is 99.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public long? Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
