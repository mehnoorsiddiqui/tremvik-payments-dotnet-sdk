using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.Accounts;

/// <summary>
/// The inputs of the UpdateAccount operation.
/// </summary>
public sealed record UpdateAccountRequest
{
    public required string AccountId { get; init; }

    public required PatchAccount Body { get; init; }
}
