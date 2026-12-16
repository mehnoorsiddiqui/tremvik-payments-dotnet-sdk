using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes a request to link an account with a reader app.
/// </summary>
public record LinkAccountReaderApp
{
    /// <summary>
    /// ID of the reader app.
    /// </summary>
    [JsonPropertyName("readerAppId")]
    public required string ReaderAppId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
