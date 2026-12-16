using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record RequestCard
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizedUserAccountId")]
    public string? AuthorizedUserAccountId { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingAddress")]
    public Address? BillingAddress { get; init; }

    /// <summary>
    /// The expiration date of the card or token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiration")]
    public CardExpiration? Expiration { get; init; }

    /// <summary>
    /// Mutable spend controls for the card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controls")]
    public SpendControls? Controls { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RequestCard? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthorizedUserAccountId.ValueEquals(other.AuthorizedUserAccountId)
            && Nickname.ValueEquals(other.Nickname)
            && Metadata.ValueEquals(other.Metadata)
            && BillingAddress.ValueEquals(other.BillingAddress)
            && Expiration.ValueEquals(other.Expiration)
            && Controls.ValueEquals(other.Controls)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthorizedUserAccountId);
        hash.AddValue(Nickname);
        hash.AddValue(Metadata);
        hash.AddValue(BillingAddress);
        hash.AddValue(Expiration);
        hash.AddValue(Controls);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
