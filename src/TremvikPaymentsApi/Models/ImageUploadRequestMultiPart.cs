using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record ImageUploadRequestMultiPart
{
    /// <summary>
    /// A PNG, JPEG, or WebP image file to upload.
    /// </summary>
    [JsonPropertyName("image")]
    public required BinaryContent Image
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional, json-encoded metadata to associate with the uploaded image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public ImageMetadataRequest? Metadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
