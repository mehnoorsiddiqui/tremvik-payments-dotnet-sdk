using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.CardProgramApi;

/// <summary>
/// The inputs of the RequestCard operation.
/// </summary>
public sealed record RequestCardRequest
{
    /// <summary>
    /// The Tremvik business account for which the card is to be issued.
    /// </summary>
    public required string AccountId { get; init; }

    public required RequestCard Body { get; init; }
}
