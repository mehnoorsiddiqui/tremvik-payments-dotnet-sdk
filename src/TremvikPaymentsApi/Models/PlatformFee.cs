using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The platform's fee on a payment, given one of two ways: as the whole fee (<c>total</c>) or as a markup on the processing costs (<c>markup</c>).
/// </summary>
public record PlatformFee
{
    /// <summary>
    /// The whole fee the platform takes from the payment, as a single amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public AmountDecimal? Total { get; init; }

    /// <summary>
    /// An amount the platform adds on top of the processing costs of the payment; the fee taken is then the processing costs plus this markup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markup")]
    public AmountDecimal? Markup { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
