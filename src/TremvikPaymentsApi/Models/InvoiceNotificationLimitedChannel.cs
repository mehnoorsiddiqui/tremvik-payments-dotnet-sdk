using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record InvoiceNotificationLimitedChannel
{
    [JsonInclude]
    [JsonPropertyName("channel")]
    public string Channel { get; private init; } = "email";

    /// <summary>
    /// When a notification to the channel can be sent again.
    /// </summary>
    [JsonPropertyName("availableOn")]
    public required DateTimeOffset AvailableOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
