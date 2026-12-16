using System.Collections.Generic;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.Receipts;

/// <summary>
/// The inputs of the CreateReceipts operation.
/// </summary>
public sealed record CreateReceiptsRequest
{
    public required IReadOnlyList<ReceiptRequest> Body { get; init; }
}
