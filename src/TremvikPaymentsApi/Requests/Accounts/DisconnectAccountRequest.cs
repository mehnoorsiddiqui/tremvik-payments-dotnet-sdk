namespace TremvikPaymentsApi.Requests.Accounts;

/// <summary>
/// The inputs of the DisconnectAccount operation.
/// </summary>
public sealed record DisconnectAccountRequest
{
    public required string AccountId { get; init; }
}
