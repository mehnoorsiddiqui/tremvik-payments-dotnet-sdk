using System;

namespace TremvikPaymentsApi.Requests.Statements;

/// <summary>
/// The inputs of the ListStatements operation.
/// </summary>
public sealed record ListStatementsRequest
{
    /// <summary>
    /// Optional date-time which inclusively filters all statements where billing period is on or after this date-time.
    /// </summary>
    public DateTimeOffset? BillingPeriodStartDateTime { get; init; }

    /// <summary>
    /// Optional date-time which exclusively filters all statements where billing period is before this date-time.
    /// </summary>
    public DateTimeOffset? BillingPeriodEndDateTime { get; init; }

    public long? Skip { get; init; }

    /// <summary>
    /// Page size. When omitted, the server defaults to <c>200</c>.
    /// </summary>
    public long? Count { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
