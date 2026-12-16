using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.Cards;

/// <summary>
/// The inputs of the LinkCard operation.
/// </summary>
public sealed record LinkCardRequest
{
    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// Optional header to wait for certain events, such as the creation of a payment method, to occur before returning a response.
    /// <para>
    /// When this header is set to <c>payment-method</c>, the response will include any payment methods that were created for the newly
    /// linked card in the <c>paymentMethods</c> field. Otherwise, the <c>paymentMethods</c> field will be omitted from the response.
    /// </para>
    /// </summary>
    public LinkCardResponseMode? XResponseMode { get; init; }

    public required LinkCard Body { get; init; }
}
