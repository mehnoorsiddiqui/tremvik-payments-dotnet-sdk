using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes the job responsibilities of a business principal.
/// </summary>
public record PrincipalResponsibilities
{
    /// <summary>
    /// Indicates whether this individual has significant management responsibilities within the business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isController")]
    public bool? IsController { get; init; }

    /// <summary>
    /// If <c>true</c>, this field indicates that the individual has a business ownership stake of at least 25% in the
    /// business. If the principal does not own at least 25% of the business, this field should be <c>false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isOwner")]
    public bool? IsOwner { get; init; }

    /// <summary>
    /// The percentage of ownership this individual has in the business (required if <c>isOwner</c> is <c>true</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownershipPercentage")]
    public int? OwnershipPercentage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTitle")]
    [MaxLength(64)]
    [RegularExpression("[a-zA-Z0-9,.\\/?:'\"|~!@#$%^&*()+_= -]+")]
    public string? JobTitle { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
