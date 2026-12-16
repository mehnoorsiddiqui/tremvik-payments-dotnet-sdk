using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.Support;

/// <summary>
/// The inputs of the ListTickets operation.
/// </summary>
public sealed record ListTicketsRequest
{
    public string? Cursor { get; init; }

    /// <summary>
    /// Page size. When omitted, the server defaults to <c>200</c>.
    /// </summary>
    public long? Count { get; init; }

    public TicketStatus? Status { get; init; }

    public string? ForeignId { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
