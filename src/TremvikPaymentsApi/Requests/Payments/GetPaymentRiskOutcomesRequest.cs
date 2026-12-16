using System.ComponentModel.DataAnnotations;

namespace TremvikPaymentsApi.Requests.Payments;

/// <summary>
/// The inputs of the GetPaymentRiskOutcomes operation.
/// </summary>
public sealed record GetPaymentRiskOutcomesRequest
{
    /// <summary>
    /// Identifier for the payment.
    /// </summary>
    [MaxLength(36)]
    public required string PaymentId { get; init; }

    /// <summary>
    /// The account the payment belongs to. When omitted, the account is resolved
    /// from the calling credentials.
    /// </summary>
    public string? XAccountId { get; init; }
}
