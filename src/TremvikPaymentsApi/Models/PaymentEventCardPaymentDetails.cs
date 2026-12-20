using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record PaymentEventCardPaymentDetails
{
    /// <summary>
    /// Status of a card payment transaction.
    /// <para>
    /// <c>authorized</c>: the card's issuer approved the charge and it has not settled yet; it can still be voided. <c>settled</c> and <c>completed</c>: the funds were taken.
    /// </para>
    /// </summary>
    [JsonPropertyName("status")]
    public required CardPaymentTransactionStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Reason a card transaction was declined or failed, as reported by the card network or the card's issuer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureCode")]
    public CardTransactionFailureCode? FailureCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
