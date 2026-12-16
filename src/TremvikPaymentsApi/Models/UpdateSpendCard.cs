using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record UpdateSpendCard
{
    /// <summary>
    /// Updates the state of a Tremvik spend card.
    /// - <c>active</c>: The card is operational and authorizations can be approved.
    /// - <c>frozen</c>: The card is temporarily suspended and authorizations cannot be approved. Set the state back to <c>active</c> to reactivate it. A card can move between <c>frozen</c> and <c>active</c> as often as needed.
    /// - <c>closed</c>: The card is permanently deactivated. A card is closed by request or when it expires, and cannot be reopened.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public UpdateSpendCardState? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nickname")]
    public string? Nickname { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingAddress")]
    public AddressUpdate? BillingAddress { get; init; }

    /// <summary>
    /// Mutable spend controls for the card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controls")]
    public UpdateSpendControls? Controls { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateSpendCard? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return State.ValueEquals(other.State)
            && Nickname.ValueEquals(other.Nickname)
            && Metadata.ValueEquals(other.Metadata)
            && BillingAddress.ValueEquals(other.BillingAddress)
            && Controls.ValueEquals(other.Controls)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(State);
        hash.AddValue(Nickname);
        hash.AddValue(Metadata);
        hash.AddValue(BillingAddress);
        hash.AddValue(Controls);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
