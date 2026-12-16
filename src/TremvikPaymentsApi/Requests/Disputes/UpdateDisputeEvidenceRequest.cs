using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.Disputes;

/// <summary>
/// The inputs of the UpdateDisputeEvidence operation.
/// </summary>
public sealed record UpdateDisputeEvidenceRequest
{
    public required string DisputeId { get; init; }

    public required string EvidenceId { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }

    public required UpdateEvidence Body { get; init; }
}
