using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record SpendCardTransaction
{
    [JsonPropertyName("cardTransactionId")]
    public required string CardTransactionId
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
    /// Last four digits of the card number. Omitted for transactions recorded before this was captured.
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

    [JsonPropertyName("fundingPurseId")]
    public required string FundingPurseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A decimal-formatted numerical string that represents up to 2 decimal place precision. In USD for example, 12.34 is $12.34 and 0.99 is $0.99.
    /// </summary>
    [JsonPropertyName("amount")]
    public required string Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationId")]
    public string? AuthorizationId { get; init; }

    [JsonPropertyName("authorizedOn")]
    public required DateTimeOffset AuthorizedOn { get; init; }

    [JsonPropertyName("merchantData")]
    public required SpendMerchantData MerchantData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
