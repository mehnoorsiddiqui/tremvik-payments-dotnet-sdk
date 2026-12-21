using System.ComponentModel.DataAnnotations;
using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.Refunds;

/// <summary>
/// The inputs of the InitiateRefund operation.
/// </summary>
public sealed record InitiateRefundRequest
{
    /// <summary>
    /// Identifier for the payment.
    /// </summary>
    public required string PaymentId { get; init; }

    /// <summary>
    /// Prevents duplicate refunds from being created.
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

    /// <summary>
    /// How much to refund, as a decimal amount. It cannot be more than what is still refundable on the payment. Leave it out (send an empty object) to refund the whole payment.
    /// <para>
    /// At most 2 decimal places (for example <c>12.50</c>): an amount with more is refused with a validation error.
    /// </para>
    /// </summary>
    public AmountDecimal? Amount { get; init; }

    /// <summary>
    /// ID of the capture to refund. This field is only relevant for an auth-capture <c>card-payment</c> payment.
    /// </summary>
    [MaxLength(36)]
    public string? CaptureId { get; init; }

    /// <summary>
    /// Breakdown of the refunded amount.
    /// </summary>
    public RefundAmountDetails? AmountDetails { get; init; }
}
