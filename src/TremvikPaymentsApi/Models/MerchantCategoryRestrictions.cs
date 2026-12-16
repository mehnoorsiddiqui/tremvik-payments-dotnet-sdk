using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Restricts card usage by merchant category. When not set, all categories are allowed.
/// </summary>
public record MerchantCategoryRestrictions
{
    /// <summary>
    /// Whether the listed items should be allowed (<c>allow</c>) or blocked (<c>block</c>).
    /// </summary>
    [JsonPropertyName("mode")]
    public required SpendControlsRestrictionMode Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Predefined category groups to allow or block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("categories")]
    public IReadOnlyList<SpendMerchantCategory>? Categories { get; init; }

    /// <summary>
    /// Individual merchant category codes (MCCs) to allow or block, for codes not covered by a predefined category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customMCCs")]
    public IReadOnlyList<string>? CustomMcCs { get; init; }

    /// <summary>
    /// Merchants that are exempt from category restrictions regardless of their category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exemptMerchants")]
    public IReadOnlyList<MerchantEntry>? ExemptMerchants { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MerchantCategoryRestrictions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mode.ValueEquals(other.Mode)
            && Categories.ValueEquals(other.Categories)
            && CustomMcCs.ValueEquals(other.CustomMcCs)
            && ExemptMerchants.ValueEquals(other.ExemptMerchants)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Mode);
        hash.AddValue(Categories);
        hash.AddValue(CustomMcCs);
        hash.AddValue(ExemptMerchants);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
