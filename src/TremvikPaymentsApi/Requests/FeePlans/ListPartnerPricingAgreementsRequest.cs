using System.Collections.Generic;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.FeePlans;

/// <summary>
/// The inputs of the ListPartnerPricingAgreements operation.
/// </summary>
public sealed record ListPartnerPricingAgreementsRequest
{
    public long? Skip { get; init; }

    /// <summary>
    /// Page size. When omitted, the server defaults to <c>200</c>.
    /// </summary>
    public long? Count { get; init; }

    /// <summary>
    /// A comma-separated list of agreement IDs to filter the results by.
    /// </summary>
    public IReadOnlyList<string>? AgreementId { get; init; }

    /// <summary>
    /// A comma-separated list of statuses to filter the results by.
    /// </summary>
    public IReadOnlyList<FeePlanAgreementStatus>? Status { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
