using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes the fields available when patching a Tremvik account.
/// </summary>
public record PatchAccount
{
    /// <summary>
    /// Describes the fields available when patching a profile.
    /// Each object can be patched independent of patching the other fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profile")]
    public PatchProfile? Profile { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAgreement")]
    public ServiceAgreementPayloadUpdate? ServiceAgreement { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("foreignId")]
    public string? ForeignId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerSupport")]
    public CustomerSupportUpdate? CustomerSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("settings")]
    public CreateAccountSettings? Settings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PatchAccount? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Profile.ValueEquals(other.Profile)
            && Metadata.ValueEquals(other.Metadata)
            && ServiceAgreement.ValueEquals(other.ServiceAgreement)
            && ForeignId.ValueEquals(other.ForeignId)
            && CustomerSupport.ValueEquals(other.CustomerSupport)
            && Settings.ValueEquals(other.Settings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Profile);
        hash.AddValue(Metadata);
        hash.AddValue(ServiceAgreement);
        hash.AddValue(ForeignId);
        hash.AddValue(CustomerSupport);
        hash.AddValue(Settings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
