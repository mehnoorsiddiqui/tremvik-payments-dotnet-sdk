using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record ItemListNextPage
{
    /// <summary>
    /// The cursor value to use for the next page of items.
    /// </summary>
    [JsonPropertyName("cursor")]
    public required string Cursor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
