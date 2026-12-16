using System;
using System.Collections.Generic;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.Payments;

/// <summary>
/// The inputs of the ListPayments operation.
/// </summary>
public sealed record ListPaymentsRequest
{
    /// <summary>
    /// Optional, comma-separated account IDs by which the response is filtered based on whether the account ID is the source or destination.
    /// </summary>
    public IReadOnlyList<string>? AccountIds { get; init; }

    /// <summary>
    /// Optional parameter for filtering payments by status.
    /// </summary>
    public PaymentStatus? Status { get; init; }

    /// <summary>
    /// Optional date-time which inclusively filters all payments created after this date-time.
    /// </summary>
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// Optional date-time which exclusively filters all payments created before this date-time.
    /// </summary>
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// Optional ID to filter for payments in the same group.
    /// </summary>
    public string? GroupId { get; init; }

    /// <summary>
    /// Optional ID to filter for payment occurrences belonging to the same schedule.
    /// </summary>
    public string? ScheduleId { get; init; }

    /// <summary>
    /// Optional code to filter for payments associated with the payment link.
    /// </summary>
    public string? PaymentLinkCode { get; init; }

    /// <summary>
    /// Optional parameter to only return refunded payments.
    /// </summary>
    public bool? Refunded { get; init; }

    /// <summary>
    /// Optional parameter to only return disputed payments.
    /// </summary>
    public bool? Disputed { get; init; }

    /// <summary>
    /// Optional alias from a foreign/external system which can be used to reference this resource.
    /// </summary>
    public string? ForeignId { get; init; }

    /// <summary>
    /// Optional comma-separated authorization IDs.
    /// </summary>
    public IReadOnlyList<string>? AuthorizationIds { get; init; }

    /// <summary>
    /// Optional comma-separated invoice IDs.
    /// </summary>
    public IReadOnlyList<string>? InvoiceIds { get; init; }

    /// <summary>
    /// Optional, comma-separated payment types by which the response is filtered.
    /// </summary>
    public IReadOnlyList<PaymentType>? PaymentTypes { get; init; }

    public long? Skip { get; init; }

    /// <summary>
    /// Page size. When omitted, the server defaults to <c>200</c>.
    /// </summary>
    public long? Count { get; init; }

    /// <summary>
    /// Opaque cursor from a previous response's <c>X-Next-Cursor</c> header. Reuse the same filters and <c>count</c> between pages.
    /// Cannot be combined with a nonzero <c>skip</c>.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
