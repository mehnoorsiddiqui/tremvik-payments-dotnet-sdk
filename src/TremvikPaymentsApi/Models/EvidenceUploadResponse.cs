using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Details of a successfully uploaded evidence file.
/// </summary>
public record EvidenceUploadResponse
{
    /// <summary>
    /// The ID of the evidence.
    /// </summary>
    [JsonPropertyName("evidenceId")]
    public required string EvidenceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the dispute the evidence is associated with.
    /// </summary>
    [JsonPropertyName("disputeId")]
    public required string DisputeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the evidence file.
    /// </summary>
    [JsonPropertyName("filename")]
    public required string Filename
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The MIME type of the evidence file.
    /// </summary>
    [JsonPropertyName("mimeType")]
    public required string MimeType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The size of the evidence file.
    /// </summary>
    [JsonPropertyName("size")]
    public required long Size { get; init; }

    [JsonPropertyName("evidenceType")]
    public required EvidenceType EvidenceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time the evidence was uploaded.
    /// </summary>
    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
