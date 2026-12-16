using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation;
using TremvikPaymentsApi.Core.Validation.Attributes;

namespace TremvikPaymentsApi.Models;

public record ProductImageMetadata
{
    /// <summary>
    /// Unique identifier for a product or product option image resource.
    /// </summary>
    [JsonPropertyName("imageId")]
    public required string ImageId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Alternative text for the image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("altText")]
    [MaxLength(125)]
    public string? AltText { get; init; }

    /// <summary>
    /// The image's public URL.
    /// </summary>
    [JsonPropertyName("link")]
    [Format(FormatKind.Uri)]
    public required string Link
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The public ID used to access the image.
    /// </summary>
    [JsonPropertyName("publicId")]
    public required string PublicId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
