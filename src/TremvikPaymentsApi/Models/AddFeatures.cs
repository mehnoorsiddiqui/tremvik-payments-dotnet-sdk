using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record AddFeatures
{
    /// <summary>
    /// Features to request for the account. Request granular feature IDs that match your use case.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// The <c>disburse</c>, <c>receive</c>, and <c>purse</c> feature IDs are deprecated. Use granular values such as <c>disburse:ach</c>, <c>receive:card</c>, or <c>purse:balance</c> instead.
    /// </para>
    /// </summary>
    [JsonPropertyName("features")]
    public required IReadOnlyList<FeatureId> Features
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddFeatures? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Features.ValueEquals(other.Features)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Features);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
