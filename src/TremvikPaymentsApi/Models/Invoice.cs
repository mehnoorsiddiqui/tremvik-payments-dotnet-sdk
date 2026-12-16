using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation;
using TremvikPaymentsApi.Core.Validation.Attributes;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record Invoice
{
    /// <summary>
    /// A unique identifier for a Tremvik resource. Supports UUID format (xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx) or typed format with base32-encoded UUID and type suffix (e.g., kuoaydiojf7uszaokc2ggnaaaa_xfer).
    /// </summary>
    [JsonPropertyName("invoiceId")]
    [MaxLength(36)]
    public required string InvoiceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("invoiceNumber")]
    public required string InvoiceNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A unique identifier for a Tremvik resource. Supports UUID format (xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx) or typed format with base32-encoded UUID and type suffix (e.g., kuoaydiojf7uszaokc2ggnaaaa_xfer).
    /// </summary>
    [JsonPropertyName("customerAccountId")]
    [MaxLength(36)]
    public required string CustomerAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Display name of the customer account.
    /// </summary>
    [JsonPropertyName("customerDisplayName")]
    public required string CustomerDisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Email address of the customer account.
    /// </summary>
    [JsonPropertyName("customerEmail")]
    [MaxLength(255)]
    [Format(FormatKind.Email)]
    public required string CustomerEmail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for a Tremvik resource. Supports UUID format (xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx) or typed format with base32-encoded UUID and type suffix (e.g., kuoaydiojf7uszaokc2ggnaaaa_xfer).
    /// </summary>
    [JsonPropertyName("partnerAccountId")]
    [MaxLength(36)]
    public required string PartnerAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required InvoiceStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A collection of line items for an invoice.
    /// </summary>
    [JsonPropertyName("lineItems")]
    public required InvoiceLineItems LineItems
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An amount of money as a decimal string, for example "12.50" (twelve dollars and fifty cents).
    /// </summary>
    [JsonPropertyName("subtotalAmount")]
    public required AmountDecimal SubtotalAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountDetails")]
    public AmountDetails? AmountDetails { get; init; }

    /// <summary>
    /// Total amount of the invoice, including subtotal, tax, and surcharge amounts.
    /// </summary>
    [JsonPropertyName("totalAmount")]
    public required AmountDecimal TotalAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total amount of pending payments paid towards the invoice
    /// </summary>
    [JsonPropertyName("pendingAmount")]
    public required AmountDecimal PendingAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total amount of completed payments paid towards the invoice
    /// </summary>
    [JsonPropertyName("paidAmount")]
    public required AmountDecimal PaidAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total amount of refunds initiated against payments paid towards the invoice
    /// </summary>
    [JsonPropertyName("refundedAmount")]
    public required AmountDecimal RefundedAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total amount of disputes initiated against payments paid towards the invoice
    /// </summary>
    [JsonPropertyName("disputedAmount")]
    public required AmountDecimal DisputedAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentLinkCode")]
    public string? PaymentLinkCode { get; init; }

    /// <summary>
    /// URL to the hosted payment link for the invoice.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentLinkURL")]
    [Format(FormatKind.Uri)]
    public string? PaymentLinkUrl { get; init; }

    /// <summary>
    /// Payment options for the invoice.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payment")]
    public InvoicePaymentOptions? Payment { get; init; }

    /// <summary>
    /// Payment made towards an invoice, will be either a payment or an external payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invoicePayments")]
    public IReadOnlyList<InvoicePayment>? InvoicePayments { get; init; }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invoiceDate")]
    public DateTimeOffset? InvoiceDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dueDate")]
    public DateTimeOffset? DueDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentOn")]
    public DateTimeOffset? SentOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paidOn")]
    public DateTimeOffset? PaidOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canceledOn")]
    public DateTimeOffset? CanceledOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disabledOn")]
    public DateTimeOffset? DisabledOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Invoice? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InvoiceId.ValueEquals(other.InvoiceId)
            && InvoiceNumber.ValueEquals(other.InvoiceNumber)
            && Description.ValueEquals(other.Description)
            && CustomerAccountId.ValueEquals(other.CustomerAccountId)
            && CustomerDisplayName.ValueEquals(other.CustomerDisplayName)
            && CustomerEmail.ValueEquals(other.CustomerEmail)
            && PartnerAccountId.ValueEquals(other.PartnerAccountId)
            && Status.ValueEquals(other.Status)
            && LineItems.ValueEquals(other.LineItems)
            && SubtotalAmount.ValueEquals(other.SubtotalAmount)
            && AmountDetails.ValueEquals(other.AmountDetails)
            && TotalAmount.ValueEquals(other.TotalAmount)
            && PendingAmount.ValueEquals(other.PendingAmount)
            && PaidAmount.ValueEquals(other.PaidAmount)
            && RefundedAmount.ValueEquals(other.RefundedAmount)
            && DisputedAmount.ValueEquals(other.DisputedAmount)
            && PaymentLinkCode.ValueEquals(other.PaymentLinkCode)
            && PaymentLinkUrl.ValueEquals(other.PaymentLinkUrl)
            && Payment.ValueEquals(other.Payment)
            && InvoicePayments.ValueEquals(other.InvoicePayments)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && InvoiceDate.ValueEquals(other.InvoiceDate)
            && DueDate.ValueEquals(other.DueDate)
            && SentOn.ValueEquals(other.SentOn)
            && PaidOn.ValueEquals(other.PaidOn)
            && CanceledOn.ValueEquals(other.CanceledOn)
            && DisabledOn.ValueEquals(other.DisabledOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InvoiceId);
        hash.AddValue(InvoiceNumber);
        hash.AddValue(Description);
        hash.AddValue(CustomerAccountId);
        hash.AddValue(CustomerDisplayName);
        hash.AddValue(CustomerEmail);
        hash.AddValue(PartnerAccountId);
        hash.AddValue(Status);
        hash.AddValue(LineItems);
        hash.AddValue(SubtotalAmount);
        hash.AddValue(AmountDetails);
        hash.AddValue(TotalAmount);
        hash.AddValue(PendingAmount);
        hash.AddValue(PaidAmount);
        hash.AddValue(RefundedAmount);
        hash.AddValue(DisputedAmount);
        hash.AddValue(PaymentLinkCode);
        hash.AddValue(PaymentLinkUrl);
        hash.AddValue(Payment);
        hash.AddValue(InvoicePayments);
        hash.AddValue(CreatedOn);
        hash.AddValue(InvoiceDate);
        hash.AddValue(DueDate);
        hash.AddValue(SentOn);
        hash.AddValue(PaidOn);
        hash.AddValue(CanceledOn);
        hash.AddValue(DisabledOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
