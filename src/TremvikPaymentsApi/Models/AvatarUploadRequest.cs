using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record AvatarUploadRequest
{
    /// <summary>
    /// A JPEG, PNG, or WebP image file to upload as an avatar.
    /// </summary>
    [JsonPropertyName("file")]
    public required BinaryContent File
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
