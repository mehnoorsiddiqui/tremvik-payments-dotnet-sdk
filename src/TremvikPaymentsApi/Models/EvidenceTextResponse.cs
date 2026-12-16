using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record EvidenceTextResponse
{
    [JsonPropertyName("evidenceId")]
    public required string EvidenceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("disputeId")]
    public required string DisputeId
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

    [JsonPropertyName("text")]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
