using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes a create reader app request.
/// </summary>
public record CreateReaderApp
{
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
    /// The app bundle identifier of the reader app. Required if platform is <c>ios</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appBundleId")]
    public string? AppBundleId { get; init; }

    /// <summary>
    /// The app package name of the reader app. Required if platform is <c>android</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packageName")]
    public string? PackageName { get; init; }

    /// <summary>
    /// The SHA-256 digest of the signing key for the application. Required if platform is <c>android</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sha256Digest")]
    public string? Sha256Digest { get; init; }

    /// <summary>
    /// The version code of the Android application. Required if platform is <c>android</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("versionCode")]
    public string? VersionCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
