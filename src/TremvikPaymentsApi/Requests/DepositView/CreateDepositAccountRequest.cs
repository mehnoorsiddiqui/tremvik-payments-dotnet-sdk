using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.DepositView;

/// <summary>
/// The inputs of the CreateDepositAccount operation.
/// </summary>
public sealed record CreateDepositAccountRequest
{
    public required string AccountId { get; init; }

    /// <summary>
    /// Identifies the core banking source system that produced the request body.
    /// </summary>
    public required SourceSystem XSourceSystem { get; init; }

    public required BinaryContent Body { get; init; }
}
