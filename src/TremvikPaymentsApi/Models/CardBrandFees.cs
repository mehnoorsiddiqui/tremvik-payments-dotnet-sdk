using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record CardBrandFees
{
    /// <summary>
    /// Details of interchange fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interchange")]
    public BillingCountAndAmount? Interchange { get; init; }

    /// <summary>
    /// A list of interchange program fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interchangePrograms")]
    public IReadOnlyList<BillingInterchangeProgramFee>? InterchangePrograms { get; init; }

    /// <summary>
    /// Details of network passthrough fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkPassthrough")]
    public BillingCountAndAmount? NetworkPassthrough { get; init; }

    /// <summary>
    /// Details of completed domestic online transactions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedDomesticOnline")]
    public BillingCountAndAmount? CompletedDomesticOnline { get; init; }

    /// <summary>
    /// Details of completed domestic in-person transactions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedDomesticInPerson")]
    public BillingCountAndAmount? CompletedDomesticInPerson { get; init; }

    /// <summary>
    /// Details of completed international online transactions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedInternationalOnline")]
    public BillingCountAndAmount? CompletedInternationalOnline { get; init; }

    /// <summary>
    /// Details of completed international in-person transactions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedInternationalInPerson")]
    public BillingCountAndAmount? CompletedInternationalInPerson { get; init; }

    /// <summary>
    /// Details of declined transactions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("declines")]
    public BillingCountAndAmount? Declines { get; init; }

    /// <summary>
    /// Details of refunded transactions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("refunds")]
    public BillingCountAndAmount? Refunds { get; init; }

    /// <summary>
    /// Details of card voids.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardVoids")]
    public BillingCountAndAmount? CardVoids { get; init; }

    /// <summary>
    /// Total fees for this card brand.
    /// </summary>
    [JsonPropertyName("total")]
    public required BillingCountAndAmount Total
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CardBrandFees? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Interchange.ValueEquals(other.Interchange)
            && InterchangePrograms.ValueEquals(other.InterchangePrograms)
            && NetworkPassthrough.ValueEquals(other.NetworkPassthrough)
            && CompletedDomesticOnline.ValueEquals(other.CompletedDomesticOnline)
            && CompletedDomesticInPerson.ValueEquals(other.CompletedDomesticInPerson)
            && CompletedInternationalOnline.ValueEquals(other.CompletedInternationalOnline)
            && CompletedInternationalInPerson.ValueEquals(other.CompletedInternationalInPerson)
            && Declines.ValueEquals(other.Declines)
            && Refunds.ValueEquals(other.Refunds)
            && CardVoids.ValueEquals(other.CardVoids)
            && Total.ValueEquals(other.Total)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Interchange);
        hash.AddValue(InterchangePrograms);
        hash.AddValue(NetworkPassthrough);
        hash.AddValue(CompletedDomesticOnline);
        hash.AddValue(CompletedDomesticInPerson);
        hash.AddValue(CompletedInternationalOnline);
        hash.AddValue(CompletedInternationalInPerson);
        hash.AddValue(Declines);
        hash.AddValue(Refunds);
        hash.AddValue(CardVoids);
        hash.AddValue(Total);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
