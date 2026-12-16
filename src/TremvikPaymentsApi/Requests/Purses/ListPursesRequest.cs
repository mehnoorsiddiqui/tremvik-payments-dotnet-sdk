using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.Purses;

/// <summary>
/// The inputs of the ListPurses operation.
/// </summary>
public sealed record ListPursesRequest
{
    /// <summary>
    /// Optional parameter for filtering purses by status.
    /// </summary>
    public PurseStatus? Status { get; init; }

    /// <summary>
    /// Optional parameter for filtering purses by type.
    /// </summary>
    public PurseType? PurseType { get; init; }

    public long? Skip { get; init; }

    /// <summary>
    /// Page size. When omitted, the server defaults to <c>200</c>.
    /// </summary>
    public long? Count { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
