using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.PaymentMethods;

/// <summary>
/// The inputs of the ListPaymentMethods operation.
/// </summary>
public sealed record ListPaymentMethodsRequest
{
    /// <summary>
    /// Optional parameter to filter the account's payment methods by source ID.
    /// <para>
    /// A source ID can be a purseId, cardId,
    /// or bankAccountId.
    /// </para>
    /// </summary>
    public string? SourceId { get; init; }

    /// <summary>
    /// Optional parameter to filter the account's payment methods by payment method type.
    /// </summary>
    public PaymentMethodType? PaymentMethodType { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
