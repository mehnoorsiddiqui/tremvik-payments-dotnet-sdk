using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A summary of card acquiring fees.
/// </summary>
public record CardAcquiring
{
    /// <summary>
    /// The total transaction volume amount. This field is deprecated and will be removed in a future release.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeAmount")]
    public AmountDecimal? VolumeAmount { get; init; }

    /// <summary>
    /// The total number of transactions. This field is deprecated and will be removed in a future release.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeCount")]
    public long? VolumeCount { get; init; }

    /// <summary>
    /// The total fee amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feeAmount")]
    public AmountDecimal? FeeAmount { get; init; }

    /// <summary>
    /// Total fee revenue collected from merchants.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchantFeesCollected")]
    public AmountDecimal? MerchantFeesCollected { get; init; }

    /// <summary>
    /// Total fee costs incurred by the partner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("partnerFeesAssessed")]
    public AmountDecimal? PartnerFeesAssessed { get; init; }

    /// <summary>
    /// Net revenue after deducting partner fee costs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("netIncome")]
    public AmountDecimal? NetIncome { get; init; }

    /// <summary>
    /// A summary of interchange fees by card brand.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interchangeFees")]
    public BillingSummaryInterchange? InterchangeFees { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
