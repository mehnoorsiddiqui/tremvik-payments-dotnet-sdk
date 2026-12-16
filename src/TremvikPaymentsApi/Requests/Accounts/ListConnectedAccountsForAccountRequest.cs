using System.ComponentModel.DataAnnotations;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.Accounts;

/// <summary>
/// The inputs of the ListConnectedAccountsForAccount operation.
/// </summary>
public sealed record ListConnectedAccountsForAccountRequest
{
    /// <summary>
    /// Filter connected accounts by name.
    /// <para>
    /// If provided, this query will attempt to find matches against the following Account and Profile fields:
    /// &lt;ul&gt;
    ///   &lt;li&gt;Account <c>displayName</c>&lt;/li&gt;
    ///   &lt;li&gt;Individual Profile <c>firstName</c>, <c>middleName</c>, and <c>lastName</c>&lt;/li&gt;
    ///   &lt;li&gt;Business Profile <c>legalBusinessName</c>&lt;/li&gt;
    /// &lt;/ul&gt;
    /// </para>
    /// <para>
    /// Filtering by Guest Profile <c>name</c> is not currently supported.
    /// </para>
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Filter connected accounts by email address.
    /// <para>
    ///   Provide the full email address to filter by email.
    /// </para>
    /// </summary>
    public string? Email { get; init; }

    /// <summary>
    /// Filter connected accounts by AccountType.
    /// <para>
    ///   If the <c>type</c> parameter is used in combination with <c>name</c>, only the corresponding type's name fields will
    ///   be searched. For example, if <c>type=business</c> and <c>name=Tremvik</c>, the search will attempt to find matches against
    ///   the display name and Business Profile name fields (<c>legalBusinessName</c>, and <c>doingBusinessAs</c>).
    /// </para>
    /// <para>
    ///   Filtering by <c>type=guest</c> is not currently supported.
    /// </para>
    /// </summary>
    public CreateAccountType? Type { get; init; }

    /// <summary>
    /// Serves as an optional alias from a foreign/external system which can be used to reference this resource.
    /// </summary>
    [RegularExpression("[a-zA-Z0-9,.\\/?:'\"|~!@#$%^&*()+_= -]+")]
    public string? ForeignId { get; init; }

    /// <summary>
    /// Filter disconnected accounts.
    /// <para>
    /// If true, the response will include disconnected accounts.
    /// </para>
    /// </summary>
    public bool? IncludeDisconnected { get; init; }

    /// <summary>
    /// Filter connected accounts by the feature.
    /// </summary>
    public FeatureId? Feature { get; init; }

    /// <summary>
    /// Filter connected accounts by the feature.
    /// </summary>
    public FeatureStatus? FeatureStatus { get; init; }

    public long? Skip { get; init; }

    /// <summary>
    /// Page size. When omitted, the server defaults to <c>200</c>.
    /// </summary>
    public long? Count { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
