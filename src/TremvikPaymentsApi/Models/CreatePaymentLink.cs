using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Request to create a new payment link.
/// <para>
/// A payment link must include exactly one of <c>payment</c>, <c>payout</c>, or <c>customAmountPayment</c> details. For payout payment links,
/// <c>maxUses</c> will automatically be set to 1, as these are intended for a one-time disbursement
/// to a specific recipient.
/// </para>
/// </summary>
public record CreatePaymentLink
{
    /// <summary>
    /// The partner's Tremvik account ID.
    /// </summary>
    [JsonPropertyName("partnerAccountId")]
    public required string PartnerAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The merchant's preferred payment method ID. Must be a purse payment method.
    /// </summary>
    [JsonPropertyName("merchantPaymentMethodId")]
    public required string MerchantPaymentMethodId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fixed amount of the payment link.
    /// <para>
    /// This field is required for <c>payment</c> and <c>payout</c> links and must be
    /// omitted for <c>customAmountPayment</c> links, where the payor chooses the amount.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amount")]
    public Amount? Amount { get; init; }

    /// <summary>
    /// An optional limit on the number of times this payment link can be used.
    /// <para>
    /// <b>For payouts, <c>maxUses</c> is always 1.</b>
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxUses")]
    public long? MaxUses { get; init; }

    /// <summary>
    /// An optional expiration date for this payment link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresOn")]
    public DateTimeOffset? ExpiresOn { get; init; }

    /// <summary>
    /// How the payment page looks: its title, description and button text.
    /// </summary>
    [JsonPropertyName("display")]
    public required PaymentLinkDisplayOptions Display
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customer")]
    public PaymentLinkCustomerOptions? Customer { get; init; }

    /// <summary>
    /// Settings for a link that collects a payment, such as the payment methods the payer may use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payment")]
    public PaymentLinkPaymentDetails? Payment { get; init; }

    /// <summary>
    /// Options for payout links used to send a payout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payout")]
    public PaymentLinkPayoutDetails? Payout { get; init; }

    /// <summary>
    /// Options for a custom amount payment link. Mutually exclusive with <c>payment</c> and <c>payout</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customAmountPayment")]
    public PaymentLinkCustomAmountPaymentDetails? CustomAmountPayment { get; init; }

    /// <summary>
    /// An optional collection of line items for a payment link.
    /// When line items are provided, their total plus tax must equal the payment link amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineItems")]
    public CreatePaymentLinkLineItems? LineItems { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountDetails")]
    public CreatePaymentLinkAmountDetails? AmountDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
