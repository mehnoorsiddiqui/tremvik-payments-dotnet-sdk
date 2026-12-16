namespace TremvikPaymentsApi.Requests.SpendTransactions;

/// <summary>
/// The inputs of the GetSpendCardAuthorization operation.
/// </summary>
public sealed record GetSpendCardAuthorizationRequest
{
    /// <summary>
    /// The Tremvik business account for which cards have been issued.
    /// </summary>
    public required string AccountId { get; init; }

    public required string AuthorizationId { get; init; }
}
