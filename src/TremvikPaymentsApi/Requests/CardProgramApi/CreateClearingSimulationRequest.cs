using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.CardProgramApi;

/// <summary>
/// The inputs of the CreateClearingSimulation operation.
/// </summary>
public sealed record CreateClearingSimulationRequest
{
    /// <summary>
    /// The Tremvik business account for which the card was issued.
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The ID of the authorization to clear.
    /// </summary>
    public required string AuthorizationId { get; init; }

    public required CreateClearingSimulation Body { get; init; }
}
