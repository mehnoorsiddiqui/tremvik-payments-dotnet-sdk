using System;
using System.Collections.Generic;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.SpendTransactions;

/// <summary>
/// The inputs of the ListSpendCardActivity operation.
/// </summary>
public sealed record ListSpendCardActivityRequest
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
    /// Optional, comma-separated statuses of the activity to filter results.
    /// </summary>
    public IReadOnlyList<SpendAuthorizationStatus>? Statuses { get; init; }

    /// <summary>
    /// Optional date-time which inclusively filters all activity created after this date-time.
    /// </summary>
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// Optional date-time which exclusively filters all activity created before this date-time.
    /// </summary>
    public DateTimeOffset? EndDateTime { get; init; }
}
