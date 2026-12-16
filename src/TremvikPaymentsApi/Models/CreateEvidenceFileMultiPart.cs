using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record CreateEvidenceFileMultiPart
{
    /// <summary>
    /// The file to upload as evidence. Valid types are [jpeg, tiff, pdf] with a limit of 4MB per file.
    /// <para>
    ///     The <c>Content-Type</c> header for this form part must be one of the following:
    ///   - <c>image/jpeg</c>
    ///   - <c>image/tiff</c>
    ///   - <c>application/pdf</c>
    /// </para>
    /// </summary>
    [JsonPropertyName("file")]
    public required BinaryContent File
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("evidenceType")]
    public required EvidenceType EvidenceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
