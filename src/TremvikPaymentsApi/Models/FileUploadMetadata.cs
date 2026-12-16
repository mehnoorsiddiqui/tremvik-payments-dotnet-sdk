using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Additional metadata to be stored with the file.
/// </summary>
public record FileUploadMetadata
{
    /// <summary>
    /// The principal ID that the file is for. Required when filePurpose is <c>principalVerification</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("principal_id")]
    public string? PrincipalId { get; init; }

    /// <summary>
    /// Comments or notes about the file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
