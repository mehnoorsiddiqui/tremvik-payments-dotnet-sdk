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
/// Request body for updating an existing webhook.
/// </summary>
public record UpdateWebhook
{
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
    /// The status of the webhook.
    /// </summary>
    [JsonPropertyName("status")]
    public required WebhookStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of event types this webhook should subscribe to.
    /// </summary>
    [JsonPropertyName("eventTypes")]
    public required IReadOnlyList<WebhookEventType> EventTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the webhook for reference. Can be an empty string.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateWebhook? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Url.ValueEquals(other.Url)
            && Status.ValueEquals(other.Status)
            && EventTypes.ValueEquals(other.EventTypes)
            && Description.ValueEquals(other.Description)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Url);
        hash.AddValue(Status);
        hash.AddValue(EventTypes);
        hash.AddValue(Description);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
