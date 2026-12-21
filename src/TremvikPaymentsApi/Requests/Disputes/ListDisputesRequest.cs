using TremvikPaymentsApi.Core.Validation.Attributes;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.Disputes;

/// <summary>
/// The inputs of the ListDisputes operation.
/// </summary>
public sealed record ListDisputesRequest
{
    /// <summary>
    /// Which disputes to list. Each property is one filter, sent as <c>filter[&lt;property&gt;]=&lt;value&gt;</c> (OpenAPI <c>style: deepObject</c>).
    /// </summary>
    public DisputeFilter? Filter { get; init; }

    public string? OrderBy { get; init; }

    /// <summary>
    /// Where to continue. Do not build it: it is part of the <c>next</c> link in the previous page's <c>Link</c> header. Leave it out for the first page.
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
