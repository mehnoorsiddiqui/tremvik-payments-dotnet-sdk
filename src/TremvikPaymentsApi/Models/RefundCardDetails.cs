using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record RefundCardDetails
{
    /// <summary>
    /// Where the card side of the refund stands: <c>initiated</c> when sent to the card network, <c>confirmed</c> once accepted, then <c>settled</c> and <c>completed</c>. <c>failed</c> means the card network did not accept it (see <c>failureCode</c>).
    /// </summary>
    [JsonPropertyName("status")]
    public required RefundCardStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Why the card network or the card's issuer declined or failed the transaction, for example <c>insufficient-funds</c>, <c>expired-card</c>, <c>cvv-mismatch</c> or <c>do-not-honor</c>. Set only when the card status is <c>failed</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureCode")]
    public CardTransactionFailureCode? FailureCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initiatedOn")]
    public DateTimeOffset? InitiatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confirmedOn")]
    public DateTimeOffset? ConfirmedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("settledOn")]
    public DateTimeOffset? SettledOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedOn")]
    public DateTimeOffset? FailedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedOn")]
    public DateTimeOffset? CompletedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
