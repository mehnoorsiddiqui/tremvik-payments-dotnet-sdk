namespace TremvikPaymentsApi.Requests.AccountReaderApps;

/// <summary>
/// The inputs of the GetAccountReaderApp operation.
/// </summary>
public sealed record GetAccountReaderAppRequest
{
    public required string AccountId { get; init; }

    public required string ReaderAppId { get; init; }
}
