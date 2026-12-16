using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes a file linked to a Tremvik account.
/// </summary>
public record FileDetails
{
    [JsonPropertyName("fileId")]
    public required string FileId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("fileName")]
    [MaxLength(64)]
    public required string FileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("accountId")]
    public required string AccountId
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
    /// The file's status.
    /// </summary>
    [JsonPropertyName("fileStatus")]
    public required FileStatus FileStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("metadata")]
    public required string Metadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("decisionReason")]
    public string? DecisionReason { get; init; }

    [JsonPropertyName("fileSizeBytes")]
    public required int FileSizeBytes { get; init; }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonPropertyName("updatedOn")]
    public required DateTimeOffset UpdatedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
