using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Field names in this object are snake_case.
/// </summary>
public record CardPaymentPaymentProcessingDetails
{
    /// <summary>
    /// Where the card charge stands. It goes from <c>initiated</c> (sent to the card network) to <c>confirmed</c> (approved by the card's issuer), then <c>settled</c> and <c>completed</c>. <c>failed</c> means it was declined or could not be processed (see <c>failure_code</c>); <c>canceled</c> means it was voided before it settled.
    /// <para>
    /// <c>authorized</c>: the card's issuer approved the charge and it has not settled yet; it can still be voided. <c>settled</c> and <c>completed</c>: the funds were taken.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public CardPaymentTransactionStatus? Status { get; init; }

    /// <summary>
    /// Code the card's issuer returned when it approved the charge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorization_code")]
    public string? AuthorizationCode { get; init; }

    /// <summary>
    /// ID the card network gave the charge. Quote it when tracing the charge with the network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("network_transaction_id")]
    public string? NetworkTransactionId { get; init; }

    /// <summary>
    /// Why the card network or the card's issuer declined or failed the transaction, for example <c>insufficient-funds</c>, <c>expired-card</c>, <c>cvv-mismatch</c> or <c>do-not-honor</c>. Set only when the card status is <c>failed</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failure_code")]
    public CardTransactionFailureCode? FailureCode { get; init; }

    /// <summary>
    /// The retrieval reference number assigned by the card network to the card payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retrieval_reference_number")]
    public string? RetrievalReferenceNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
