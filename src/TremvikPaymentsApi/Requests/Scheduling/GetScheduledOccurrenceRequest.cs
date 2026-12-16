namespace TremvikPaymentsApi.Requests.Scheduling;

/// <summary>
/// The inputs of the GetScheduledOccurrence operation.
/// </summary>
public sealed record GetScheduledOccurrenceRequest
{
    public required string ScheduleId { get; init; }

    /// <summary>
    /// Allows the specification of additional filters beyond the string.
    /// <para>
    ///   Specifying a string returns the exact occurrence.
    ///   Specifying a RFC 3339 timestamp returns the latest occurrence at or before that timestamp.
    ///   Specifying <c>latest</c> returns the latest occurrence at or before now.
    /// </para>
    /// </summary>
    public required string OccurrenceFilter { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
