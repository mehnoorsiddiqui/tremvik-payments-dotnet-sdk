namespace TremvikPaymentsApi.Requests.SpendTransactions;

/// <summary>
/// The inputs of the ListSpendCardAuthorizationEvents operation.
/// </summary>
public sealed record ListSpendCardAuthorizationEventsRequest
{
    /// <summary>
    /// The Tremvik business account for which cards have been issued.
    /// </summary>
    public required string AccountId { get; init; }

    public required string AuthorizationId { get; init; }

    public long? Skip { get; init; }

    /// <summary>
    /// Page size. When omitted, the server defaults to <c>200</c>.
    /// </summary>
    public long? Count { get; init; }
}
