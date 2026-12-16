using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes a reader app.
/// </summary>
public record ReaderApp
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

    /// <summary>
    /// Status of the reader app.
    /// </summary>
    [JsonPropertyName("status")]
    public required ReaderAppStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Platform of the reader app.
    /// </summary>
    [JsonPropertyName("platform")]
    public required ReaderAppPlatform Platform
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The app bundle identifier of the reader app. Will be returned if platform is <c>ios</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appBundleId")]
    public string? AppBundleId { get; init; }

    /// <summary>
    /// The app package name of the reader app. Will be returned if platform is <c>android</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packageName")]
    [RegularExpression("^[a-z][a-zA-Z0-9_]*(\\.[a-zA-Z][a-zA-Z0-9_]*)+$")]
    public string? PackageName { get; init; }

    /// <summary>
    /// A cryptographic hash of the signing key for the application. Will be returned if platform is <c>android</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sha256Digest")]
    public string? Sha256Digest { get; init; }

    /// <summary>
    /// The app version code of the reader app. Will be returned if platform is <c>android</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("versionCode")]
    public string? VersionCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
