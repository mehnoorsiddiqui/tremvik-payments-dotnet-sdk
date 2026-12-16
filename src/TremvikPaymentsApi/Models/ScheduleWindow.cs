using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A window of time during which authorizations on the card can be approved.
/// </summary>
public record ScheduleWindow
{
    /// <summary>
    /// The days of the week this window applies to.
    /// </summary>
    [JsonPropertyName("days")]
    public required IReadOnlyList<SpendScheduleDay> Days
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Inclusive window start time in 24-hour <c>HH:MM</c> format.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required string StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exclusive window end time in 24-hour <c>HH:MM</c> format. If earlier than <c>startTime</c>, the window wraps past midnight.
    /// </summary>
    [JsonPropertyName("endTime")]
    public required string EndTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScheduleWindow? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Days.ValueEquals(other.Days)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Days);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
