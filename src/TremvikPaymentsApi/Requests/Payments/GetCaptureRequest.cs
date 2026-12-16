using System.ComponentModel.DataAnnotations;

namespace TremvikPaymentsApi.Requests.Payments;

/// <summary>
/// The inputs of the GetCapture operation.
/// </summary>
public sealed record GetCaptureRequest
{
    /// <summary>
    /// Identifier for the auth-capture <c>card-payment</c> payment.
    /// </summary>
    public required string PaymentId { get; init; }

    /// <summary>
    /// Identifier for the capture.
    /// </summary>
    [MaxLength(36)]
    public required string CaptureId { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
