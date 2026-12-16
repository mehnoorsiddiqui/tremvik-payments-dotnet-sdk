using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record FileUploadRequestMultiPart
{
    /// <summary>
    /// The file to upload. Valid types are <c>csv</c>, <c>png</c>, <c>jpeg</c>, <c>pdf</c>.
    /// </summary>
    [JsonPropertyName("file")]
    public required BinaryContent File
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The purpose of the file being uploaded.
    /// </summary>
    [JsonPropertyName("filePurpose")]
    public required FilePurpose FilePurpose
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional metadata to be stored with the file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public FileUploadMetadata? Metadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
