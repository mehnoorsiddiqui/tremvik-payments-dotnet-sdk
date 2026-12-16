using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.AnyOf;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Webhook events are sent to your webhook URL when certain actions occur in the Tremvik API. You can subscribe to these events to receive real-time notifications.
/// </summary>
public record WebhookEventModel
{
    /// <summary>
    /// Unique identifier for the webhook event.
    /// </summary>
    [JsonPropertyName("eventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of event that occurred.
    /// </summary>
    [JsonPropertyName("type")]
    public required WebhookEventType Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data for the webhook event. The contents are based on the event type.
    /// </summary>
    [JsonPropertyName("data")]
    public required WebhookData Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
