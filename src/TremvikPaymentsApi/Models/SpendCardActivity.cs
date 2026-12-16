using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// An spend card activity record. Each record represents the use of an spend card.
/// <para>
/// Exactly one of <c>authorizationId</c> or <c>cardTransactionId</c> is present:
/// - Activity that has an authorization request includes <c>authorizationId</c>. <c>cardTransactionId</c> is omitted.
/// - Activity that does not have a corresponding authorization request includes <c>cardTransactionId</c> and omits <c>authorizationId</c> and
///  <c>authorizedAmount</c>.
/// </para>
/// </summary>
public record SpendCardActivity
{
    /// <summary>
    /// Identifier for the authorization. Present for all activity except cleared card transactions without a corresponding authorization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationId")]
    public string? AuthorizationId { get; init; }

    /// <summary>
    /// Identifier for the settlement card transaction. Present for cleared card transactions without a corresponding authorization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardTransactionId")]
    public string? CardTransactionId { get; init; }

    /// <summary>
    /// Status of a card program authorization.
    /// </summary>
    [JsonPropertyName("status")]
    public required SpendAuthorizationStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("spendCardId")]
    public required string SpendCardId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Last four digits of the card number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastFourCardNumber")]
    [StringLength(4, MinimumLength = 4)]
    public string? LastFourCardNumber { get; init; }

    /// <summary>
    /// Identifier for the account of the card's authorized user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizedUserAccountId")]
    public string? AuthorizedUserAccountId { get; init; }

    /// <summary>
    /// Amount authorized on the card. Omitted for cleared card transactions without a corresponding authorization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizedAmount")]
    public string? AuthorizedAmount { get; init; }

    /// <summary>
    /// Amount cleared or settled for the activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clearedAmount")]
    public string? ClearedAmount { get; init; }

    /// <summary>
    /// The reason an authorization or authorization event was declined. Only present if the
    /// authorization or event has been declined.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("declineReason")]
    public SpendDeclineReason? DeclineReason { get; init; }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonPropertyName("merchantData")]
    public required SpendMerchantData MerchantData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
