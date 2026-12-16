using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation;
using TremvikPaymentsApi.Core.Validation.Attributes;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record PaymentLink
{
    /// <summary>
    /// Short code that identifies the payment link.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("paymentLinkType")]
    public required PaymentLinkType PaymentLinkType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The operating mode for an account.
    /// </summary>
    [JsonPropertyName("mode")]
    public required Mode Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>active</c> while the link can be paid, <c>used</c> once it has reached its use limit, <c>disabled</c> or <c>expired</c> otherwise.
    /// </summary>
    [JsonPropertyName("status")]
    public required PaymentLinkStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The merchant's Tremvik account ID.
    /// </summary>
    [JsonPropertyName("merchantAccountId")]
    public required string MerchantAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The payment link's owner's Tremvik account ID.
    /// </summary>
    [JsonPropertyName("ownerAccountId")]
    public required string OwnerAccountId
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
    /// Link to the payment landing page for this payment link.
    /// </summary>
    [JsonPropertyName("link")]
    [Format(FormatKind.Uri)]
    public required string Link
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fixed amount of the payment link.
    /// <para>
    /// This field is present for <c>payment</c> and <c>payout</c> links and omitted
    /// for <c>customAmountPayment</c> links, where the payor chooses the amount.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amount")]
    public Amount? Amount { get; init; }

    /// <summary>
    /// The number of times this payment link has been used.
    /// </summary>
    [JsonPropertyName("uses")]
    public required long Uses { get; init; }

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
    /// The timestamp when this payment link was last used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUsedOn")]
    public DateTimeOffset? LastUsedOn { get; init; }

    /// <summary>
    /// An optional expiration date for this payment link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresOn")]
    public DateTimeOffset? ExpiresOn { get; init; }

    /// <summary>
    /// Customizable display options for a payment link.
    /// </summary>
    [JsonPropertyName("display")]
    public required PaymentLinkDisplayOptions Display
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("customer")]
    public required PaymentLinkCustomerOptions Customer
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Options for payment links used to collect payment.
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
    /// A custom amount payment link shares all the options of a <c>payment</c> link, but the payor chooses how much to
    /// pay rather than the merchant fixing the amount. The amount may optionally be constrained to a range.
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
    public PaymentLinkLineItems? LineItems { get; init; }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonPropertyName("updatedOn")]
    public required DateTimeOffset UpdatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disabledOn")]
    public DateTimeOffset? DisabledOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountDetails")]
    public PaymentLinkAmountDetails? AmountDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
