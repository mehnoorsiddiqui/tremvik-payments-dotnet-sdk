using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.ReaderApps;

/// <summary>
/// The inputs of the CreateReaderAppVersion operation.
/// </summary>
public sealed record CreateReaderAppVersionRequest
{
    public required string ReaderAppId { get; init; }

    public required ReaderAppVersion Body { get; init; }
}
