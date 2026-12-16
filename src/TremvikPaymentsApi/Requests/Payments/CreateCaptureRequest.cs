using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.Payments;

/// <summary>
/// The inputs of the CreateCapture operation.
/// </summary>
public sealed record CreateCaptureRequest
{
    /// <summary>
    /// Identifier for the auth-capture <c>card-payment</c> payment.
    /// </summary>
    public required string PaymentId { get; init; }

    /// <summary>
    /// Prevents duplicate captures from being created.
    /// </summary>
    public required string XIdempotencyKey { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }

    public required CreateCapture Body { get; init; }
}
