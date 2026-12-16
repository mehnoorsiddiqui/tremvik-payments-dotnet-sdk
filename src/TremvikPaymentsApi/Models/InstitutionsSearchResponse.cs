using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record InstitutionsSearchResponse
{
    [JsonPropertyName("ach")]
    public required IReadOnlyList<AchInstitution>? Ach { get; init; }

    [JsonPropertyName("realtime")]
    public required IReadOnlyList<RealtimeInstitution>? Realtime { get; init; }

    [JsonPropertyName("wire")]
    public required IReadOnlyList<WireInstitution>? Wire { get; init; }

    [JsonPropertyName("fednow")]
    public required IReadOnlyList<FedNowInstitution>? Fednow { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstitutionsSearchResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ach.ValueEquals(other.Ach)
            && Realtime.ValueEquals(other.Realtime)
            && Wire.ValueEquals(other.Wire)
            && Fednow.ValueEquals(other.Fednow)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ach);
        hash.AddValue(Realtime);
        hash.AddValue(Wire);
        hash.AddValue(Fednow);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
