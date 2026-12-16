using System;
using System.Collections.Generic;
using TremvikPaymentsApi.Core.Validation.Attributes;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.Disputes;

/// <summary>
/// The inputs of the ListDisputes operation.
/// </summary>
public sealed record ListDisputesRequest
{
    /// <summary>
    /// Optional date-time parameter to filter all disputes created on and after the provided date and time.
    /// </summary>
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// Optional date-time parameter to filter all disputes created on and before the provided date and time.
    /// </summary>
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// Optional date-time which exclusively filters all disputes with respond by before this date-time.
    /// </summary>
    public DateTimeOffset? RespondStartDateTime { get; init; }

    /// <summary>
    /// Optional date-time which exclusively filters all disputes with respond by before this date-time.
    /// </summary>
    public DateTimeOffset? RespondEndDateTime { get; init; }

    /// <summary>
    /// Optional dispute status by which to filter the disputes.
    /// </summary>
    public DisputeStatus? Status { get; init; }

    /// <summary>
    /// Optional parameter to filter by merchant account ID.
    /// </summary>
    public string? MerchantAccountId { get; init; }

    /// <summary>
    /// Optional parameter to filter by cardholder account ID.
    /// </summary>
    public string? CardholderAccountId { get; init; }

    /// <summary>
    /// Optional parameter to filter by a comma separated list of dispute IDs.
    /// </summary>
    public IReadOnlyList<string>? DisputeIds { get; init; }

    /// <summary>
    /// Optional parameter to filter by a comma separated list of payment IDs.
    /// </summary>
    public IReadOnlyList<string>? PaymentIds { get; init; }

    public string? OrderBy { get; init; }

    /// <summary>
    /// Where to continue: the <c>nextCursor</c> of the previous page. Leave it out for the first page.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Most items on one page (1 to 200, default 50).
    /// </summary>
    [Minimum(1)]
    [Maximum(200)]
    public int Limit { get; init; } = 50;

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
