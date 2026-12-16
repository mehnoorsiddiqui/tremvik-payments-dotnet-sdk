namespace TremvikPaymentsApi.Requests.SpendTransactions;

/// <summary>
/// The inputs of the GetSpendCardTransaction operation.
/// </summary>
public sealed record GetSpendCardTransactionRequest
{
    /// <summary>
    /// The Tremvik business account for which cards have been issued.
    /// </summary>
    public required string AccountId { get; init; }

    public required string CardTransactionId { get; init; }
}
