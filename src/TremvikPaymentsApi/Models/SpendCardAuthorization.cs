using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record SpendCardAuthorization
{
    [JsonPropertyName("authorizationId")]
    public required string AuthorizationId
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
    /// Last four digits of the card number. Omitted for authorizations recorded before this was captured.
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
    /// The name of the network a card transaction is routed through.
    /// </summary>
    [JsonPropertyName("network")]
    public required CardProgramNetwork Network
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A decimal-formatted numerical string that represents up to 2 decimal place precision. In USD for example, 12.34 is $12.34 and 0.99 is $0.99.
    /// </summary>
    [JsonPropertyName("authorizedAmount")]
    public required string AuthorizedAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Status of a card program authorization.
    /// </summary>
    [JsonPropertyName("status")]
    public required SpendAuthorizationStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("merchantData")]
    public required SpendMerchantData MerchantData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    /// <summary>
    /// List of card transaction IDs associated with this authorization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardTransactions")]
    public IReadOnlyList<string>? CardTransactions { get; init; }

    /// <summary>
    /// The reason an authorization or authorization event was declined. Only present if the
    /// authorization or event has been declined.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("declineReason")]
    public SpendDeclineReason? DeclineReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SpendCardAuthorization? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthorizationId.ValueEquals(other.AuthorizationId)
            && SpendCardId.ValueEquals(other.SpendCardId)
            && LastFourCardNumber.ValueEquals(other.LastFourCardNumber)
            && AuthorizedUserAccountId.ValueEquals(other.AuthorizedUserAccountId)
            && FundingPurseId.ValueEquals(other.FundingPurseId)
            && Network.ValueEquals(other.Network)
            && AuthorizedAmount.ValueEquals(other.AuthorizedAmount)
            && Status.ValueEquals(other.Status)
            && MerchantData.ValueEquals(other.MerchantData)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && CardTransactions.ValueEquals(other.CardTransactions)
            && DeclineReason.ValueEquals(other.DeclineReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthorizationId);
        hash.AddValue(SpendCardId);
        hash.AddValue(LastFourCardNumber);
        hash.AddValue(AuthorizedUserAccountId);
        hash.AddValue(FundingPurseId);
        hash.AddValue(Network);
        hash.AddValue(AuthorizedAmount);
        hash.AddValue(Status);
        hash.AddValue(MerchantData);
        hash.AddValue(CreatedOn);
        hash.AddValue(CardTransactions);
        hash.AddValue(DeclineReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
