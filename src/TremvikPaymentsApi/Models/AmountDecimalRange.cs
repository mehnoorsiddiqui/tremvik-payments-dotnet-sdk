using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// If either <c>minimum</c> or <c>maximum</c> is omitted, the range is "open" on that end:
/// <para>
/// <c>minimum</c> specified: <c>amt &gt;= minimum</c>
/// <c>maximum</c> specified: <c>amt &lt;= maximum</c>
/// both specified: <c>minimum &lt;= amt &lt;= maximum</c>
/// </para>
/// </summary>
public record AmountDecimalRange
{
    /// <summary>
    /// Minimum amount allowed in the range
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minimum")]
    public AmountDecimal? Minimum { get; init; }

    /// <summary>
    /// Maximum amount allowed in the range
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maximum")]
    public AmountDecimal? Maximum { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
