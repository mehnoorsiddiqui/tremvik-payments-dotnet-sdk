using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Limits card usage to specific days and times.
/// </summary>
public record AllowedSchedule
{
    /// <summary>
    /// IANA timezone string used to evaluate window boundaries against the authorization time.
    /// </summary>
    [JsonPropertyName("timezone")]
    public required string Timezone
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Time windows during which authorizations on the card can be approved. Any matching window allows the transaction.
    /// </summary>
    [JsonPropertyName("windows")]
    public required IReadOnlyList<ScheduleWindow> Windows
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AllowedSchedule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Timezone.ValueEquals(other.Timezone)
            && Windows.ValueEquals(other.Windows)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Timezone);
        hash.AddValue(Windows);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
