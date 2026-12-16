using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.ReaderApps;

/// <summary>
/// The inputs of the CreateReaderApp operation.
/// </summary>
public sealed record CreateReaderAppRequest
{
    public required CreateReaderApp Body { get; init; }
}
