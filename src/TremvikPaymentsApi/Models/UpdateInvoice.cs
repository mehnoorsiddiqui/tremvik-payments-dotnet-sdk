using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record UpdateInvoice
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A collection of line items for an invoice.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineItems")]
    public CreateInvoiceLineItemsUpdate? LineItems { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invoiceDate")]
    public DateTimeOffset? InvoiceDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dueDate")]
    public DateTimeOffset? DueDate { get; init; }

    /// <summary>
    /// The status can be updated to one of the following values under specific conditions:
    ///   - <c>canceled</c>: Can only be set if the current status is <c>draft</c>, <c>unpaid</c>, or <c>overdue</c>. Canceling an invoice
    ///     indicates the invoice is no longer expected to be paid (e.g., the charge was waived or terms changed).
    ///     Canceled invoices still appear in list results by default and remain part of the invoice history.
    ///     To completely discard an invoice created by mistake, use the delete endpoint instead.
    ///   - <c>unpaid</c>: Can only be set if the current status is <c>draft</c>. Setting the status to <c>unpaid</c> finalizes the invoice and sends an email with a payment link to the customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public UpdateInvoiceStatus? Status { get; init; }

    /// <summary>
    /// Payment options to update on the invoice.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payment")]
    public InvoicePaymentOptionsUpdate? Payment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountDetails")]
    public AmountDetailsUpdate? AmountDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
