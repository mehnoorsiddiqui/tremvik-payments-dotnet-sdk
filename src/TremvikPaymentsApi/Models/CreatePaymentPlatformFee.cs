using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The platform's fee on the new payment: either the whole fee (<c>total</c>) or a markup on the processing costs (<c>markup</c>). Set only one of the two.
/// </summary>
public record CreatePaymentPlatformFee
{
    /// <summary>
    /// The whole fee the platform takes from the payment, as a single amount. Only one of <c>total</c> and <c>markup</c> may be set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public AmountDecimal? Total { get; init; }

    /// <summary>
    /// An amount the platform adds on top of the processing costs of the payment; the fee taken is then the processing costs plus this markup. Only one of <c>total</c> and <c>markup</c> may be set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markup")]
    public AmountDecimal? Markup { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
