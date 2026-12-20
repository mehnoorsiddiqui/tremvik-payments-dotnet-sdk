using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record PaymentDestination
{
    /// <summary>
    /// ID of the payment method. Present when one payment is read (GET /payments/{paymentId}, or the create answer); left out of payments in a list or a search result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentMethodId")]
    public string? PaymentMethodId { get; init; }

    /// <summary>
    /// The payment method type that represents a payment network and directionality
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentMethodType")]
    public PaymentInstrumentType? PaymentMethodType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account")]
    public PaymentAccount? Account { get; init; }

    /// <summary>
    /// A bank account as contained within a payment method.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bankAccount")]
    public PaymentInstrumentsBankAccount? BankAccount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("purse")]
    public PaymentInstrumentsPurse? Purse { get; init; }

    /// <summary>
    /// A card as contained within a payment method.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("card")]
    public PaymentInstrumentsCard? Card { get; init; }

    /// <summary>
    /// Describes an Apple Pay token on a Tremvik account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applePay")]
    public ApplePayResponse? ApplePay { get; init; }

    /// <summary>
    /// Describes a Google Pay token on a Tremvik account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("googlePay")]
    public GooglePayResponse? GooglePay { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
