using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The full details of an spend card, including PAN and CVV.
/// </summary>
public record FullSpendCard
{
    [JsonPropertyName("spendCardId")]
    public required string SpendCardId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The card brand.
    /// </summary>
    [JsonPropertyName("brand")]
    public required CardBrand Brand
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("lastFourCardNumber")]
    public required string LastFourCardNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expiration date of the card or token.
    /// </summary>
    [JsonPropertyName("expiration")]
    public required CardExpiration Expiration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unique identifier for the purse funding the card.
    /// </summary>
    [JsonPropertyName("fundingPurseId")]
    public required string FundingPurseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Identifier for the account of the card's authorized user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizedUserAccountId")]
    public string? AuthorizedUserAccountId { get; init; }

    /// <summary>
    /// An optional descriptive name for the card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nickname")]
    public string? Nickname { get; init; }

    /// <summary>
    /// Free-form key-value pair list. Useful for storing information that is not captured elsewhere.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Billing address associated with the card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingAddress")]
    public Address? BillingAddress { get; init; }

    /// <summary>
    /// The <c>state</c> represents the operational status of an spend card.
    /// <para>
    /// Authorizations can only be approved while the card is <c>active</c>:
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>active</c>: The card is operational and authorizations can be approved.</description></item>
    ///   <item><description><c>frozen</c>: The card is temporarily suspended and authorizations cannot be approved. Set the state back to <c>active</c> to reactivate it. A card can move between <c>frozen</c> and <c>active</c> as often as needed.</description></item>
    ///   <item><description><c>closed</c>: The card is permanently deactivated. A card is closed by request or when it expires, and cannot be reopened.</description></item>
    /// </list>
    /// </summary>
    [JsonPropertyName("state")]
    public required SpendCardState State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the type of spend card to be issued. Presently supports virtual only, providing a digital number without a physical card.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("formFactor")]
    public string FormFactor { get; private init; } = "virtual";

    /// <summary>
    /// Spend controls applied to an spend card, including velocity runtime state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controls")]
    public IssuedControls? Controls { get; init; }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonPropertyName("updatedOn")]
    public required DateTimeOffset UpdatedOn { get; init; }

    /// <summary>
    /// The spend card's Primary Account Number (PAN)
    /// </summary>
    [JsonPropertyName("pan")]
    [StringLength(19, MinimumLength = 16)]
    public required string Pan
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The spend card's 3- or 4-digit Card Verification Value (CVV).
    /// </summary>
    [JsonPropertyName("cvv")]
    [StringLength(4, MinimumLength = 3)]
    public required string Cvv
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FullSpendCard? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SpendCardId.ValueEquals(other.SpendCardId)
            && Brand.ValueEquals(other.Brand)
            && LastFourCardNumber.ValueEquals(other.LastFourCardNumber)
            && Expiration.ValueEquals(other.Expiration)
            && FundingPurseId.ValueEquals(other.FundingPurseId)
            && AuthorizedUserAccountId.ValueEquals(other.AuthorizedUserAccountId)
            && Nickname.ValueEquals(other.Nickname)
            && Metadata.ValueEquals(other.Metadata)
            && BillingAddress.ValueEquals(other.BillingAddress)
            && State.ValueEquals(other.State)
            && FormFactor.ValueEquals(other.FormFactor)
            && Controls.ValueEquals(other.Controls)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && UpdatedOn.ValueEquals(other.UpdatedOn)
            && Pan.ValueEquals(other.Pan)
            && Cvv.ValueEquals(other.Cvv)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SpendCardId);
        hash.AddValue(Brand);
        hash.AddValue(LastFourCardNumber);
        hash.AddValue(Expiration);
        hash.AddValue(FundingPurseId);
        hash.AddValue(AuthorizedUserAccountId);
        hash.AddValue(Nickname);
        hash.AddValue(Metadata);
        hash.AddValue(BillingAddress);
        hash.AddValue(State);
        hash.AddValue(FormFactor);
        hash.AddValue(Controls);
        hash.AddValue(CreatedOn);
        hash.AddValue(UpdatedOn);
        hash.AddValue(Pan);
        hash.AddValue(Cvv);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
