namespace TremvikPaymentsApi.Requests.ReaderApps;

/// <summary>
/// The inputs of the GetReaderApp operation.
/// </summary>
public sealed record GetReaderAppRequest
{
    public required string ReaderAppId { get; init; }
}
