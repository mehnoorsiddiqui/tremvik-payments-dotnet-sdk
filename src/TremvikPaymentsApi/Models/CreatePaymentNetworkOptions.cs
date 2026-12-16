using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Network-specific options for a new payment. Set only the key that matches the payment's network.
/// </summary>
public record CreatePaymentNetworkOptions
{
    /// <summary>
    /// Options for a card charge (payment method type <c>card-payment</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardPayment")]
    public CreateCardPaymentOptions? CardPayment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardCredit")]
    public CreatePaymentDestinationCard? CardCredit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardDebit")]
    public CreatePaymentSourceCard? CardDebit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("achDebit")]
    public CreatePaymentSourceAch? AchDebit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("achCredit")]
    public CreatePaymentDestinationAch? AchCredit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
