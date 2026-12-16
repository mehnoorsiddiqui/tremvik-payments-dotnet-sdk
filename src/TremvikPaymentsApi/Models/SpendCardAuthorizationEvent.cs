using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record SpendCardAuthorizationEvent
{
    /// <summary>
    /// The identifier for this event. Use the <c>eventType</c> field to determine what resource is identified by this ID (<c>authorization</c>, <c>reversal</c>, etc.).
    /// </summary>
    [JsonPropertyName("eventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of event that occurred on the card.
    /// </summary>
    [JsonPropertyName("eventType")]
    public required SpendCardEventType EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A decimal-formatted numerical string that represents up to 2 decimal place precision. In USD for example, 12.34 is $12.34 and 0.99 is $0.99.
    /// </summary>
    [JsonPropertyName("amount")]
    public required string Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The result of an event.
    /// </summary>
    [JsonPropertyName("result")]
    public required SpendCardAuthorizationEventResult Result
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    /// <summary>
    /// The reason an authorization or authorization event was declined. Only present if the
    /// authorization or event has been declined.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("declineReason")]
    public SpendDeclineReason? DeclineReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
