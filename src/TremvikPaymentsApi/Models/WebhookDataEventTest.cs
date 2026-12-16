using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The data payload sent for an <c>event.test</c> event, such as a webhook ping.
/// </summary>
public record WebhookDataEventTest
{
    [JsonPropertyName("ping")]
    public required bool Ping { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
