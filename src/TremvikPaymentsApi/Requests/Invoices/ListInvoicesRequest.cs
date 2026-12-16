using System;
using System.ComponentModel.DataAnnotations;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.Invoices;

/// <summary>
/// The inputs of the ListInvoices operation.
/// </summary>
public sealed record ListInvoicesRequest
{
    public long? Skip { get; init; }

    /// <summary>
    /// Page size. When omitted, the server defaults to <c>200</c>.
    /// </summary>
    public long? Count { get; init; }

    public InvoiceStatus? Status { get; init; }

    [MaxLength(36)]
    public string? CustomerAccountId { get; init; }

    public DateTimeOffset? CreatedStartDateTime { get; init; }

    public DateTimeOffset? CreatedEndDateTime { get; init; }

    public DateTimeOffset? DueStartDateTime { get; init; }

    public DateTimeOffset? DueEndDateTime { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
