using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record PaymentProcessingDetails
{
    /// <summary>
    /// The outcome of a card charge (payment method type <c>card-payment</c>): card status, authorization code, network transaction ID and, when it failed, the failure code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardPayment")]
    public CardPaymentPaymentProcessingDetails? CardPayment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardCredit")]
    public CardCreditPaymentProcessingDetails? CardCredit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardDebit")]
    public CardDebitPaymentProcessingDetails? CardDebit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("achDebit")]
    public AchDebitPaymentProcessingDetails? AchDebit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("achCredit")]
    public AchCreditPaymentProcessingDetails? AchCredit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expressBankCredit")]
    public ExpressBankCreditPaymentProcessingDetails? ExpressBankCredit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
