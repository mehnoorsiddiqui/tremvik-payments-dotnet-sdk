using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.CardProgramApi;

/// <summary>
/// The inputs of the CreateAuthorizationSimulation operation.
/// </summary>
public sealed record CreateAuthorizationSimulationRequest
{
    /// <summary>
    /// The Tremvik business account for which the card was issued.
    /// </summary>
    public required string AccountId { get; init; }

    public required CreateAuthorizationSimulation Body { get; init; }
}
