namespace TremvikPaymentsApi.Requests.ReaderApps;

/// <summary>
/// The inputs of the DeleteReaderApp operation.
/// </summary>
public sealed record DeleteReaderAppRequest
{
    public required string ReaderAppId { get; init; }
}
