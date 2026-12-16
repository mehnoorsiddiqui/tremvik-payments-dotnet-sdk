namespace TremvikPaymentsApi.Requests.CardProgramApi;

/// <summary>
/// The inputs of the GetSpendCard operation.
/// </summary>
public sealed record GetSpendCardRequest
{
    /// <summary>
    /// The Tremvik business account for which the card was issued.
    /// </summary>
    public required string AccountId { get; init; }

    public required string SpendCardId { get; init; }
}
