using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes an <see href="https://datatracker.ietf.org/doc/html/rfc7517">RFC7517</see> web key.
/// </summary>
public record JsonWebKey
{
    /// <summary>
    /// The cryptographic algorithm family used with the key (e.g., 'RSA', 'EC', 'oct').
    /// </summary>
    [JsonPropertyName("kty")]
    public required string Kty
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The intended use of the key. 'sig' for signature, 'enc' for encryption.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("use")]
    public Use? Use { get; init; }

    /// <summary>
    /// The permitted operations for the key, e.g., 'sign', 'verify', 'encrypt', 'decrypt'.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("key_ops")]
    public IReadOnlyList<string>? KeyOps { get; init; }

    /// <summary>
    /// The algorithm intended for use with the key, e.g., 'RS256' or 'ES256'.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alg")]
    public string? Alg { get; init; }

    /// <summary>
    /// A unique identifier for the key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kid")]
    public string? Kid { get; init; }

    /// <summary>
    /// The curve for Elliptic Curve keys, e.g., 'P-256', 'P-384', or 'P-521'.
    /// <para>
    /// This field is required when <c>kty</c> is 'EC'.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crv")]
    public string? Crv { get; init; }

    /// <summary>
    /// The x coordinate for Elliptic Curve keys.
    /// <para>
    /// This field is required when <c>kty</c> is 'EC'.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("x")]
    public string? X { get; init; }

    /// <summary>
    /// The y coordinate for Elliptic Curve keys.
    /// <para>
    /// This field is required when <c>kty</c> is 'EC'.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("y")]
    public string? Y { get; init; }

    /// <summary>
    /// The modulus value for RSA keys.
    /// <para>
    /// This field is required when <c>kty</c> is 'RSA'.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("n")]
    public string? N { get; init; }

    /// <summary>
    /// The exponent value for RSA keys.
    /// <para>
    /// This field is required when <c>kty</c> is 'RSA'.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("e")]
    public string? E { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JsonWebKey? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Kty.ValueEquals(other.Kty)
            && Use.ValueEquals(other.Use)
            && KeyOps.ValueEquals(other.KeyOps)
            && Alg.ValueEquals(other.Alg)
            && Kid.ValueEquals(other.Kid)
            && Crv.ValueEquals(other.Crv)
            && X.ValueEquals(other.X)
            && Y.ValueEquals(other.Y)
            && N.ValueEquals(other.N)
            && E.ValueEquals(other.E)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Kty);
        hash.AddValue(Use);
        hash.AddValue(KeyOps);
        hash.AddValue(Alg);
        hash.AddValue(Kid);
        hash.AddValue(Crv);
        hash.AddValue(X);
        hash.AddValue(Y);
        hash.AddValue(N);
        hash.AddValue(E);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
