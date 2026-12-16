using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.AccountReaderApps;

/// <summary>
/// The inputs of the LinkAccountReaderApp operation.
/// </summary>
public sealed record LinkAccountReaderAppRequest
{
    public required string AccountId { get; init; }

    public required LinkAccountReaderApp Body { get; init; }
}
