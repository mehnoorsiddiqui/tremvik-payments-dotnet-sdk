using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.Payments;

/// <summary>
/// The inputs of the CreatePayment operation.
/// </summary>
public sealed record CreatePaymentRequest
{
    /// <summary>
    /// Identifies a unique request to create a payment.
    ///   In order to avoid creating duplicate payments, the same idempotency key should be reused when retrying a request.
    /// </summary>
    public required string XIdempotencyKey { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// Optional header that indicates whether to return a synchronous response that includes full payment and network-specific details or an
    /// asynchronous response indicating the payment was created (this is the default response if the header is omitted). A timeout will occur after 15 seconds.
    /// </summary>
    public PaymentResponseMode? XResponseMode { get; init; }

    public required CreatePayment Body { get; init; }
}
