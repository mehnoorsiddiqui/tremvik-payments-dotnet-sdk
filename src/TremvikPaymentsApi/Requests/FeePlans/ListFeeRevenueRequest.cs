using System.ComponentModel.DataAnnotations;

namespace TremvikPaymentsApi.Requests.FeePlans;

/// <summary>
/// The inputs of the ListFeeRevenue operation.
/// </summary>
public sealed record ListFeeRevenueRequest
{
    public long? Skip { get; init; }

    /// <summary>
    /// Page size. When omitted, the server defaults to <c>200</c>.
    /// </summary>
    public long? Count { get; init; }

    /// <summary>
    /// Optional payment ID to filter the results by.
    /// </summary>
    [MaxLength(36)]
    public string? PaymentId { get; init; }

    /// <summary>
    /// Optional dispute ID to filter the results by.
    /// </summary>
    [MaxLength(36)]
    public string? DisputeId { get; init; }

    /// <summary>
    /// Optional residual ID to filter the results by.
    /// </summary>
    [MaxLength(36)]
    public string? ResidualId { get; init; }

    /// <summary>
    /// Optional date-time to inclusively filter all fees created after this date-time.
    /// </summary>
    public string? StartDateTime { get; init; }

    /// <summary>
    /// Optional date-time to exclusively filter all fees created before this date-time.
    /// </summary>
    public string? EndDateTime { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
