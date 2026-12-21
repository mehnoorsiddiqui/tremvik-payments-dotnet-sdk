using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Field names in this object are snake_case.
/// </summary>
public record CardPaymentRefundProcessingDetails
{
    /// <summary>
    /// ID the card network gave the refund.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("network_transaction_id")]
    public string? NetworkTransactionId { get; init; }

    /// <summary>
    /// Why the card network or the card's issuer refused the refund, for example <c>invalid-card-number</c> or <c>expired-card</c>. Set only when the refund failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failure_code")]
    public CardTransactionFailureCode? FailureCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
