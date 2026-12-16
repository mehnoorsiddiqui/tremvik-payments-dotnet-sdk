using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Request body for creating a resolution link.
/// </summary>
public record CreateResolutionLink
{
    /// <summary>
    /// The recipient contact information for the resolution link.
    /// </summary>
    [JsonPropertyName("recipient")]
    public required ResolutionLinkRecipient Recipient
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
