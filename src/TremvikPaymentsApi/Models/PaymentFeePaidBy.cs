using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Indicates which party bears fees for a payment, keyed by fee type.
/// </summary>
public record PaymentFeePaidBy
{
    /// <summary>
    /// Defaults to <c>source</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payout")]
    public FeePaidBy? Payout { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
