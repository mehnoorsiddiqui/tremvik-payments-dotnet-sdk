namespace TremvikPaymentsApi.Requests.Receipts;

/// <summary>
/// The inputs of the ListReceipts operation.
/// </summary>
public sealed record ListReceiptsRequest
{
    /// <summary>
    /// The payment, schedule, or payment occurrence ID to filter receipts by.
    /// </summary>
    public required string Id { get; init; }
}
