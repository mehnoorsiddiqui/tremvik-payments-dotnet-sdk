namespace TremvikPaymentsApi.Requests.Accounts;

/// <summary>
/// The inputs of the GetAccount operation.
/// </summary>
public sealed record GetAccountRequest
{
    /// <summary>
    /// ID of the account to read.
    /// </summary>
    public required string AccountId { get; init; }
}
