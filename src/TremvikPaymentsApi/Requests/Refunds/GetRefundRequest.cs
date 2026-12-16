namespace TremvikPaymentsApi.Requests.Refunds;

/// <summary>
/// The inputs of the GetRefund operation.
/// </summary>
public sealed record GetRefundRequest
{
    /// <summary>
    /// Identifier for the payment.
    /// </summary>
    public required string PaymentId { get; init; }

    /// <summary>
    /// Identifier for the refund.
    /// </summary>
    public required string RefundId { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
