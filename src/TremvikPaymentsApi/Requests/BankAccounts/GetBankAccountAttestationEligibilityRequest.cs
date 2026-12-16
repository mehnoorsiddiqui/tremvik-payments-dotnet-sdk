using System;

namespace TremvikPaymentsApi.Requests.BankAccounts;

/// <summary>
/// The inputs of the GetBankAccountAttestationEligibility operation.
/// </summary>
public sealed record GetBankAccountAttestationEligibilityRequest
{
    public required string BankAccountId { get; init; }

    /// <summary>
    /// Date to check eligibility against, as if it were the <c>attestedAt</c> value of a new attestation. Defaults
    /// to the current date.
    /// </summary>
    public DateTimeOffset? AttestedAt { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
