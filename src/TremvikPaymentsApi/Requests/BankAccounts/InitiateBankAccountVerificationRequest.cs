using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.BankAccounts;

/// <summary>
/// The inputs of the InitiateBankAccountVerification operation.
/// </summary>
public sealed record InitiateBankAccountVerificationRequest
{
    public required string BankAccountId { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// Optional header to wait for certain events, such as the network response, to occur before returning a response.
    /// <para>
    /// When this header is set to <c>network-response</c>, the endpoint will wait for a sent-credit or failed status from the payment network.
    /// </para>
    /// </summary>
    public BankAccountResponseMode? XResponseMode { get; init; }
}
