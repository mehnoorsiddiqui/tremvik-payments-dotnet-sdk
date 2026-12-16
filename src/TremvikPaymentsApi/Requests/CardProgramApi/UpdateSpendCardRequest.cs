using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.CardProgramApi;

/// <summary>
/// The inputs of the UpdateSpendCard operation.
/// </summary>
public sealed record UpdateSpendCardRequest
{
    /// <summary>
    /// The Tremvik business account for which the card was issued.
    /// </summary>
    public required string AccountId { get; init; }

    public required string SpendCardId { get; init; }

    public required UpdateSpendCard Body { get; init; }
}
