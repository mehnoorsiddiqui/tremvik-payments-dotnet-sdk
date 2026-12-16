namespace TremvikPaymentsApi.Requests.CardProgramApi;

/// <summary>
/// The inputs of the CreateReversalSimulation operation.
/// </summary>
public sealed record CreateReversalSimulationRequest
{
    /// <summary>
    /// The Tremvik business account for which the card was issued.
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The ID of the authorization to reverse.
    /// </summary>
    public required string AuthorizationId { get; init; }
}
