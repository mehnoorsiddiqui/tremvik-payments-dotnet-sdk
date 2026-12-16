using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation.Attributes;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Details of a Payment.
/// </summary>
public record Payment
{
    /// <summary>
    /// ID of the payment. Use it to read, refund, reverse or void the payment.
    /// </summary>
    [JsonPropertyName("paymentId")]
    public required string PaymentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The network and direction used to move funds for a payment.
    /// </summary>
    [JsonPropertyName("paymentType")]
    public required PaymentType PaymentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    /// <summary>
    /// Where the funds come from: the payment method that was charged and the account that owns it.
    /// </summary>
    [JsonPropertyName("source")]
    public required PaymentSource Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("destination")]
    public required PaymentDestination Destination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedOn")]
    public DateTimeOffset? CompletedOn { get; init; }

    /// <summary>
    /// Overall state of the payment. <c>created</c>, <c>pending</c> and <c>queued</c> mean it is still in progress; <c>completed</c> means the funds reached the destination; <c>failed</c> means it did not go through (for a card, the card result says why); <c>canceled</c> means it was voided before it settled; <c>reversed</c> means the funds went back to the source after it completed.
    /// <para>
    /// <c>settled</c> is the final status of a successful card payment, one paid from a <c>card-payment</c>, <c>card-present-payment</c>, <c>apple-pay</c> or <c>google-pay</c> payment method: those end as <c>settled</c>, never <c>completed</c>. Other payments still end as <c>completed</c>.
    /// </para>
    /// </summary>
    [JsonPropertyName("status")]
    public required PaymentStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Reason for a payment's failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public PaymentFailureReason? FailureReason { get; init; }

    /// <summary>
    /// How much the payment is for, as a decimal string in <c>valueDecimal</c> (for example "12.50"). It includes any tax, tip or surcharge listed in <c>amountDetails</c>. For a card payment created with manual capture, this is the authorized amount until the final capture is made, and the total captured after that.
    /// </summary>
    [JsonPropertyName("amount")]
    public required AmountDecimal Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional description of the payment that is used on receipts and for your own internal use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(128)]
    public string? Description { get; init; }

    /// <summary>
    /// Free-form key-value pair list. Useful for storing information that is not captured elsewhere.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The platform's fee on this payment: either a whole fee (<c>total</c>) or a markup on the processing costs (<c>markup</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformFee")]
    public PlatformFee? PlatformFee { get; init; }

    /// <summary>
    /// Fees charged to your platform account for payments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tremvikFee")]
    public AmountDecimal? TremvikFee { get; init; }

    /// <summary>
    /// Processing and pass-through costs that add up to the tremvikFee.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tremvikFeeDetails")]
    public TremvikFeeDetails? TremvikFeeDetails { get; init; }

    /// <summary>
    /// Fees charged to accounts involved in the payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tremvikFees")]
    public IReadOnlyList<TremvikFee>? TremvikFees { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupId")]
    public string? GroupId { get; init; }

    /// <summary>
    /// How much of this payment has been refunded so far, across all its refunds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("refundedAmount")]
    public AmountDecimal? RefundedAmount { get; init; }

    /// <summary>
    /// How much of this payment is under dispute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disputedAmount")]
    public AmountDecimal? DisputedAmount { get; init; }

    /// <summary>
    /// ID of the remit that created this payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remitId")]
    public string? RemitId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleId")]
    public string? ScheduleId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("occurrenceId")]
    public string? OccurrenceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentLinkCode")]
    public string? PaymentLinkCode { get; init; }

    /// <summary>
    /// Optional alias from a foreign/external system which can be used to reference this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("foreignId")]
    public string? ForeignId { get; init; }

    /// <summary>
    /// An optional collection of line items for a payment.
    /// When line items are provided, their total plus tax must equal the payment amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineItems")]
    public PaymentLineItems? LineItems { get; init; }

    /// <summary>
    /// ID of the invoice that the payment is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invoiceId")]
    public string? InvoiceId { get; init; }

    /// <summary>
    /// The tip, tax, and surcharge portion of the payment amount.
    /// For an auth-capture <c>card-payment</c> payment, this is the aggregate of all captures' <c>amountDetails</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountDetails")]
    public PaymentAmountDetails? AmountDetails { get; init; }

    /// <summary>
    /// Authorization amounts.
    /// This field is present only for an auth-capture <c>card-payment</c> payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorization")]
    public PaymentAuthorization? Authorization { get; init; }

    /// <summary>
    /// The network options the payment was created with. For a card charge, <c>cardPayment</c> holds the statement descriptor, the transaction source and the capture method.
    /// </summary>
    [JsonPropertyName("options")]
    public required PaymentNetworkOptions Options
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What the payment network reported for this payment. For a card charge, <c>cardPayment</c> holds the card status, the authorization code and, when the charge failed, the failure code.
    /// </summary>
    [JsonPropertyName("processingDetails")]
    public required PaymentProcessingDetails ProcessingDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Informational risk score for the payment, from 0 (lowest) to 100. No action is needed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("riskScore")]
    [Minimum(0)]
    [Maximum(100)]
    public int? RiskScore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Payment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PaymentId.ValueEquals(other.PaymentId)
            && PaymentType.ValueEquals(other.PaymentType)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && Source.ValueEquals(other.Source)
            && Destination.ValueEquals(other.Destination)
            && CompletedOn.ValueEquals(other.CompletedOn)
            && Status.ValueEquals(other.Status)
            && FailureReason.ValueEquals(other.FailureReason)
            && Amount.ValueEquals(other.Amount)
            && Description.ValueEquals(other.Description)
            && Metadata.ValueEquals(other.Metadata)
            && PlatformFee.ValueEquals(other.PlatformFee)
            && TremvikFee.ValueEquals(other.TremvikFee)
            && TremvikFeeDetails.ValueEquals(other.TremvikFeeDetails)
            && TremvikFees.ValueEquals(other.TremvikFees)
            && GroupId.ValueEquals(other.GroupId)
            && RefundedAmount.ValueEquals(other.RefundedAmount)
            && DisputedAmount.ValueEquals(other.DisputedAmount)
            && RemitId.ValueEquals(other.RemitId)
            && ScheduleId.ValueEquals(other.ScheduleId)
            && OccurrenceId.ValueEquals(other.OccurrenceId)
            && PaymentLinkCode.ValueEquals(other.PaymentLinkCode)
            && ForeignId.ValueEquals(other.ForeignId)
            && LineItems.ValueEquals(other.LineItems)
            && InvoiceId.ValueEquals(other.InvoiceId)
            && AmountDetails.ValueEquals(other.AmountDetails)
            && Authorization.ValueEquals(other.Authorization)
            && Options.ValueEquals(other.Options)
            && ProcessingDetails.ValueEquals(other.ProcessingDetails)
            && RiskScore.ValueEquals(other.RiskScore)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PaymentId);
        hash.AddValue(PaymentType);
        hash.AddValue(CreatedOn);
        hash.AddValue(Source);
        hash.AddValue(Destination);
        hash.AddValue(CompletedOn);
        hash.AddValue(Status);
        hash.AddValue(FailureReason);
        hash.AddValue(Amount);
        hash.AddValue(Description);
        hash.AddValue(Metadata);
        hash.AddValue(PlatformFee);
        hash.AddValue(TremvikFee);
        hash.AddValue(TremvikFeeDetails);
        hash.AddValue(TremvikFees);
        hash.AddValue(GroupId);
        hash.AddValue(RefundedAmount);
        hash.AddValue(DisputedAmount);
        hash.AddValue(RemitId);
        hash.AddValue(ScheduleId);
        hash.AddValue(OccurrenceId);
        hash.AddValue(PaymentLinkCode);
        hash.AddValue(ForeignId);
        hash.AddValue(LineItems);
        hash.AddValue(InvoiceId);
        hash.AddValue(AmountDetails);
        hash.AddValue(Authorization);
        hash.AddValue(Options);
        hash.AddValue(ProcessingDetails);
        hash.AddValue(RiskScore);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
