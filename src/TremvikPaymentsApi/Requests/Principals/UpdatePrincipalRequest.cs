using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.Principals;

/// <summary>
/// The inputs of the UpdatePrincipal operation.
/// </summary>
public sealed record UpdatePrincipalRequest
{
    /// <summary>
    /// ID of the principal.
    /// </summary>
    public required string PrincipalId { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }

    public required UpdatePrincipal Body { get; init; }
}
