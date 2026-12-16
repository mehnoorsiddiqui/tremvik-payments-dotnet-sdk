using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation.Attributes;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Represents a group of product configuration options, such as size or color.
/// </summary>
public record ProductOptionGroup
{
    [JsonPropertyName("name")]
    [MaxLength(100)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A detailed description of the option group.
    /// <list type="bullet">
    ///   <item><description>Must be valid UTF-8 text</description></item>
    ///   <item><description>Supports Markdown for formatting</description></item>
    ///   <item><description>HTML is not permitted and will be rejected</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(500)]
    public string? Description { get; init; }

    /// <summary>
    /// The minimum number of options that must be selected from this group.
    /// <para>
    /// A value of 0 indicates that no selection from this group is required.
    /// </para>
    /// </summary>
    [JsonPropertyName("minSelect")]
    public required int MinSelect { get; init; }

    /// <summary>
    /// The maximum number of options that can be selected from this group.
    /// </summary>
    [JsonPropertyName("maxSelect")]
    [Minimum(1)]
    public required int MaxSelect { get; init; }

    /// <summary>
    /// The options available within this group.
    /// </summary>
    [JsonPropertyName("options")]
    public required IReadOnlyList<ProductOption> Options
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProductOptionGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && MinSelect.ValueEquals(other.MinSelect)
            && MaxSelect.ValueEquals(other.MaxSelect)
            && Options.ValueEquals(other.Options)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(MinSelect);
        hash.AddValue(MaxSelect);
        hash.AddValue(Options);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
