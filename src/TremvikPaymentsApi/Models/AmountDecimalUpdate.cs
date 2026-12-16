using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record AmountDecimalUpdate
{
    /// <summary>
    /// A 3-letter ISO 4217 currency code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    [RegularExpression("^[A-Za-z]{3}$")]
    public string? Currency { get; init; }

    /// <summary>
    /// A decimal-formatted numerical string that represents up to 9 decimal place precision.
    /// <para>
    /// For example, $12.987654321 is '12.987654321'.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("valueDecimal")]
    [RegularExpression("^\\d+\\.\\d{1,9}$")]
    public string? ValueDecimal { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
