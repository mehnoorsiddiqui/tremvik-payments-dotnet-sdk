using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation;
using TremvikPaymentsApi.Core.Validation.Attributes;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A configured webhook endpoint that receives event notifications.
/// </summary>
public record Webhook
{
    /// <summary>
    /// Unique identifier for the webhook.
    /// </summary>
    [JsonPropertyName("webhookId")]
    public required string WebhookId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL where webhook events will be sent.
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of a webhook.
    /// </summary>
    [JsonPropertyName("status")]
    public required WebhookStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of event types this webhook is subscribed to.
    /// </summary>
    [JsonPropertyName("eventTypes")]
    public required IReadOnlyList<WebhookEventType> EventTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the webhook for reference.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Timestamp of when the webhook was created.
    /// </summary>
    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    /// <summary>
    /// Timestamp of when the webhook was last updated.
    /// </summary>
    [JsonPropertyName("updatedOn")]
    public required DateTimeOffset UpdatedOn { get; init; }

    /// <summary>
    /// Timestamp of when the webhook last received an event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUsedOn")]
    public DateTimeOffset? LastUsedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Webhook? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WebhookId.ValueEquals(other.WebhookId)
            && Url.ValueEquals(other.Url)
            && Status.ValueEquals(other.Status)
            && EventTypes.ValueEquals(other.EventTypes)
            && Description.ValueEquals(other.Description)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && UpdatedOn.ValueEquals(other.UpdatedOn)
            && LastUsedOn.ValueEquals(other.LastUsedOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WebhookId);
        hash.AddValue(Url);
        hash.AddValue(Status);
        hash.AddValue(EventTypes);
        hash.AddValue(Description);
        hash.AddValue(CreatedOn);
        hash.AddValue(UpdatedOn);
        hash.AddValue(LastUsedOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
