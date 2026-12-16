using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes a Tremvik account profile. A profile will have a business, individual, or guest depending on the account's type.
/// </summary>
public record Profile
{
    /// <summary>
    /// Describes an individual.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("individual")]
    public IndividualProfile? Individual { get; init; }

    /// <summary>
    /// Describes a business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("business")]
    public BusinessProfile? Business { get; init; }

    /// <summary>
    /// Describes a guest account profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guest")]
    public GuestProfile? Guest { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
