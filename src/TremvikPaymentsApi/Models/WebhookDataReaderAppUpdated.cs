using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record WebhookDataReaderAppUpdated
{
    [JsonPropertyName("readerAppId")]
    public required string ReaderAppId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Status of the reader app.
    /// </summary>
    [JsonPropertyName("status")]
    public required ReaderAppStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
