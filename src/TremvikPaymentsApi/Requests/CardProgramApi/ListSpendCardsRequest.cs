using System.Collections.Generic;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.CardProgramApi;

/// <summary>
/// The inputs of the ListSpendCards operation.
/// </summary>
public sealed record ListSpendCardsRequest
{
    /// <summary>
    /// The Tremvik business account for which the cards have been issued.
    /// </summary>
    public required string AccountId { get; init; }

    public long? Skip { get; init; }

    /// <summary>
    /// Page size. When omitted, the server defaults to <c>200</c>.
    /// </summary>
    public long? Count { get; init; }

    /// <summary>
    /// Optional, comma-separated states to filter the Tremvik list spend cards response. For example <c>active,closed</c>
    /// </summary>
    public IReadOnlyList<SpendCardState>? States { get; init; }

    /// <summary>
    /// Optional identifier for the account of the card's authorized user.
    /// </summary>
    public string? AuthorizedUserAccountId { get; init; }
}
