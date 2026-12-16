namespace TremvikPaymentsApi.Requests.AccountReaderApps;

/// <summary>
/// The inputs of the ListAccountReaderApps operation.
/// </summary>
public sealed record ListAccountReaderAppsRequest
{
    public required string AccountId { get; init; }
}
