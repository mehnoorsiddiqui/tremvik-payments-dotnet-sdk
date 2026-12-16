using System;
using System.ComponentModel.DataAnnotations;

namespace TremvikPaymentsApi.Requests.SpendTransactions;

/// <summary>
/// The inputs of the ListSpendCardTransactions operation.
/// </summary>
public sealed record ListSpendCardTransactionsRequest
{
    /// <summary>
    /// The Tremvik business account for which cards have been issued.
    /// </summary>
    public required string AccountId { get; init; }

    public long? Skip { get; init; }

    /// <summary>
    /// Page size. When omitted, the server defaults to <c>200</c>.
    /// </summary>
    public long? Count { get; init; }

    /// <summary>
    /// Optional ID of the spend card to filter results.
    /// </summary>
    public string? SpendCardId { get; init; }

    /// <summary>
    /// Optional identifier for the account of the card's authorized user.
    /// </summary>
    public string? AuthorizedUserAccountId { get; init; }

    /// <summary>
    /// Optional case-insensitive substring match on the merchant name to filter results.
    /// </summary>
    [StringLength(100, MinimumLength = 1)]
    public string? MerchantName { get; init; }

    /// <summary>
    /// Optional date-time which inclusively filters all card transactions created after this date-time.
    /// </summary>
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// Optional date-time which exclusively filters all card transactions created before this date-time.
    /// </summary>
    public DateTimeOffset? EndDateTime { get; init; }
}
