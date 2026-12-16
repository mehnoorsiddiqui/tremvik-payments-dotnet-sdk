using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record QrCode
{
    /// <summary>
    /// A base64-encoded PNG image of the QR code.
    /// </summary>
    [JsonPropertyName("qrCode")]
    public required string QrCodeValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
