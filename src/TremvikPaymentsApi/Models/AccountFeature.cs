using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes an action or set of actions that an account is permitted to perform.
/// <para>
/// Renamed in this version: <c>status</c> is <c>state</c>.
/// </para>
/// </summary>
public record AccountFeature
{
    [JsonPropertyName("feature")]
    public required string Feature
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("state")]
    public required string State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
