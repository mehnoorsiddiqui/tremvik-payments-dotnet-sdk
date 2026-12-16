using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record WireServices
{
    /// <summary>
    /// The institution's feature to process standard Fedwire funds payments.
    /// </summary>
    [JsonPropertyName("fundsPaymentStatus")]
    public required bool FundsPaymentStatus { get; init; }

    /// <summary>
    /// The institution's feature for settlement-only payments.
    /// </summary>
    [JsonPropertyName("fundsSettlementOnlyStatus")]
    public required bool FundsSettlementOnlyStatus { get; init; }

    /// <summary>
    /// The institution's feature to handle payments of securities.
    /// </summary>
    [JsonPropertyName("bookEntrySecuritiesPaymentStatus")]
    public required bool BookEntrySecuritiesPaymentStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
