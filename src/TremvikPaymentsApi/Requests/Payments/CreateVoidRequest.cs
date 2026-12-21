using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.Payments;

/// <summary>
/// The inputs of the CreateVoid operation.
/// </summary>
public sealed record CreateVoidRequest
{
    /// <summary>
    /// The payment ID to cancel.
    /// </summary>
    public required string PaymentId { get; init; }

    /// <summary>
    /// Prevents duplicate voids from being created.
    /// This header is required, and reusing a key returns a <c>409</c> response with the original void.
    /// </summary>
    public required string XIdempotencyKey { get; init; }

    /// <summary>
    /// The release whose void rules this call follows. Must be <c>2026-12</c>.
    /// </summary>
    public string TremvikRelease { get; init; } = "2026-12";

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// What to void. Send an empty object to void the whole payment; set <c>amount</c> only for a partial void of a card payment created with manual capture.
    /// </summary>
    public required CreateVoid Body { get; init; }
}
