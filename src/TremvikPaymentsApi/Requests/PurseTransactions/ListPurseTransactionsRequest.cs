using System;
using System.Collections.Generic;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.PurseTransactions;

/// <summary>
/// The inputs of the ListPurseTransactions operation.
/// </summary>
public sealed record ListPurseTransactionsRequest
{
    public required string PurseId { get; init; }

    public long? Skip { get; init; }

    /// <summary>
    /// Page size. When omitted, the server defaults to <c>200</c>.
    /// </summary>
    public long? Count { get; init; }

    /// <summary>
    /// Optional parameter to filter by transaction type.
    /// </summary>
    public PurseTransactionType? TransactionType { get; init; }

    /// <summary>
    /// Optional, comma-separated parameter to filter by transaction types.
    /// </summary>
    public IReadOnlyList<PurseTransactionType>? TransactionTypes { get; init; }

    /// <summary>
    /// Optional parameter to filter by source type (i.e. payment, dispute, spend-transaction).
    /// </summary>
    public PurseTransactionSourceType? SourceType { get; init; }

    /// <summary>
    /// Optional parameter to filter by source ID.
    /// </summary>
    public string? SourceId { get; init; }

    /// <summary>
    /// Optional parameter to filter by status (<c>pending</c> or <c>completed</c>).
    /// </summary>
    public PurseTransactionStatus? Status { get; init; }

    /// <summary>
    /// Optional date-time which inclusively filters all transactions created after this date-time.
    /// </summary>
    public DateTimeOffset? CreatedStartDateTime { get; init; }

    /// <summary>
    /// Optional date-time which exclusively filters all transactions created before this date-time.
    /// </summary>
    public DateTimeOffset? CreatedEndDateTime { get; init; }

    /// <summary>
    /// Optional date-time which inclusively filters all transactions completed after this date-time.
    /// </summary>
    public DateTimeOffset? CompletedStartDateTime { get; init; }

    /// <summary>
    /// Optional date-time which exclusively filters all transactions completed before this date-time.
    /// </summary>
    public DateTimeOffset? CompletedEndDateTime { get; init; }

    /// <summary>
    /// Optional ID to filter for transactions accrued in a remit.
    /// </summary>
    public string? RemitId { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
