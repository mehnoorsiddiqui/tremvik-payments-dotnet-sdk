using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Response from pinging a webhook.
/// </summary>
public record PingResponse
{
    /// <summary>
    /// The webhook that was pinged.
    /// </summary>
    [JsonPropertyName("webhook")]
    public required Webhook Webhook
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The request body sent to the target URL. It will contain an event type of <c>event.test</c> and an empty (null) data payload.
    /// </summary>
    [JsonPropertyName("requestBodySent")]
    public required IReadOnlyDictionary<string, JsonElement> RequestBodySent
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The response status code after sending a ping event to the URL.
    /// </summary>
    [JsonPropertyName("responseStatusCode")]
    public required int ResponseStatusCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PingResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Webhook.ValueEquals(other.Webhook)
            && RequestBodySent.ValueEquals(other.RequestBodySent)
            && ResponseStatusCode.ValueEquals(other.ResponseStatusCode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Webhook);
        hash.AddValue(RequestBodySent);
        hash.AddValue(ResponseStatusCode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
