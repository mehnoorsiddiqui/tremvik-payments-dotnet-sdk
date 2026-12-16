using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The secret used to verify webhook payloads.
/// </summary>
public record WebhookSecret
{
    /// <summary>
    /// The secret key used to sign webhook payloads. Use this to verify the authenticity of incoming webhooks.
    /// </summary>
    [JsonPropertyName("secret")]
    public required string Secret
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
