using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record PaymentLinkCustomerOptions
{
    /// <summary>
    /// If true, a billing address is required when completing the payment form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requireAddress")]
    public bool? RequireAddress { get; init; }

    /// <summary>
    /// If true, a phone number is required when completing the payment form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requirePhone")]
    public bool? RequirePhone { get; init; }

    /// <summary>
    /// If true, tipping is enabled on the payment form. Defaults to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tippingEnabled")]
    public bool? TippingEnabled { get; init; }

    /// <summary>
    /// Optional free-form metadata for the Tremvik account that will represent this customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PaymentLinkCustomerOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RequireAddress.ValueEquals(other.RequireAddress)
            && RequirePhone.ValueEquals(other.RequirePhone)
            && TippingEnabled.ValueEquals(other.TippingEnabled)
            && Metadata.ValueEquals(other.Metadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RequireAddress);
        hash.AddValue(RequirePhone);
        hash.AddValue(TippingEnabled);
        hash.AddValue(Metadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
