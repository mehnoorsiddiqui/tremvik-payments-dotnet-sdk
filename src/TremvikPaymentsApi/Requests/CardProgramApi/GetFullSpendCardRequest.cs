namespace TremvikPaymentsApi.Requests.CardProgramApi;

/// <summary>
/// The inputs of the GetFullSpendCard operation.
/// </summary>
public sealed record GetFullSpendCardRequest
{
    /// <summary>
    /// The Tremvik business account for which the card was issued.
    /// </summary>
    public required string AccountId { get; init; }

    public required string SpendCardId { get; init; }
}
