using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes the scopes being shared from a subject account to a principal account.
/// </summary>
public record ShareScopes
{
    /// <summary>
    /// The account ID that will receive access to the scopes.
    /// </summary>
    [JsonPropertyName("principalAccountId")]
    public required string PrincipalAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of scopes to share with the principal account. If none are provided, all intersecting scopes are added.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowScopes")]
    public IReadOnlyList<ApplicationScope>? AllowScopes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ShareScopes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PrincipalAccountId.ValueEquals(other.PrincipalAccountId)
            && AllowScopes.ValueEquals(other.AllowScopes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PrincipalAccountId);
        hash.AddValue(AllowScopes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
