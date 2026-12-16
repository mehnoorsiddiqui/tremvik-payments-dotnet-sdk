using TremvikPaymentsApi.Core.Validation.Attributes;

namespace TremvikPaymentsApi.Requests.Refunds;

/// <summary>
/// The inputs of the ListRefunds operation.
/// </summary>
public sealed record ListRefundsRequest
{
    /// <summary>
    /// Identifier for the payment.
    /// </summary>
    public required string PaymentId { get; init; }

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
