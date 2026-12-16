using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record UpdatePaymentLink
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amount")]
    public AmountUpdate? Amount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresOn")]
    public DateTimeOffset? ExpiresOn { get; init; }

    /// <summary>
    /// Customizable display options for a payment link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("display")]
    public PaymentLinkDisplayOptionsUpdate? Display { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customer")]
    public PaymentLinkCustomerOptions? Customer { get; init; }

    /// <summary>
    /// Options for payment links used to collect payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payment")]
    public PaymentLinkPaymentDetailsUpdate? Payment { get; init; }

    /// <summary>
    /// Options for payout links used to send a payout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payout")]
    public PaymentLinkPayoutDetailsUpdate? Payout { get; init; }

    /// <summary>
    /// Options for a custom amount payment link. A payment link's type cannot be changed after creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customAmountPayment")]
    public PaymentLinkCustomAmountPaymentDetailsUpdate? CustomAmountPayment { get; init; }

    /// <summary>
    /// An optional collection of line items for a payment link.
    /// When line items are provided, their total plus tax must equal the payment link amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineItems")]
    public CreatePaymentLinkLineItemsUpdate? LineItems { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountDetails")]
    public UpdatePaymentLinkAmountDetails? AmountDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
