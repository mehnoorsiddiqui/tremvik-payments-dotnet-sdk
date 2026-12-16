namespace TremvikPaymentsApi.Requests.SpendTransactions;

/// <summary>
/// The inputs of the GetSpendCardActivity operation.
/// </summary>
public sealed record GetSpendCardActivityRequest
{
    /// <summary>
    /// The Tremvik business account for which cards have been issued.
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The identifier for the activity item, either authorizationId or cardTransactionId.
    /// </summary>
    public required string Id { get; init; }
}
