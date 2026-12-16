using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Request to create or update a product.
/// </summary>
public record ProductRequest
{
    /// <summary>
    /// Name of the product as buyers see it.
    /// </summary>
    [JsonPropertyName("title")]
    [MaxLength(150)]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A detailed description of the product.
    /// <list type="bullet">
    ///   <item><description>Must be valid UTF-8 text</description></item>
    ///   <item><description>Supports Markdown for formatting</description></item>
    ///   <item><description>HTML is not permitted and will be rejected</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(5000)]
    public string? Description { get; init; }

    /// <summary>
    /// A product's starting price, before applying modifiers.
    /// </summary>
    [JsonPropertyName("basePrice")]
    public required AmountDecimal BasePrice
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether applicable tax rules may be applied to this product. The value can be used to determine how to populate the tax amount on a payment (Tremvik does not compute or assess tax). true means a tax amount can be included; false means it should not. Omitted values default to true on creation and preserve the existing setting on update. This setting does not determine jurisdiction-specific taxability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isTaxable")]
    public bool? IsTaxable { get; init; }

    /// <summary>
    /// Assign previously uploaded images to a product or option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("images")]
    public IReadOnlyList<AssignProductImage>? Images { get; init; }

    /// <summary>
    /// Optional configuration options for a product, such as size or color.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optionGroups")]
    public IReadOnlyList<CreateProductOptionGroup>? OptionGroups { get; init; }

    /// <summary>
    /// The ID of a product taxonomy category to associate with the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("categoryId")]
    public string? CategoryId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProductRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && BasePrice.ValueEquals(other.BasePrice)
            && IsTaxable.ValueEquals(other.IsTaxable)
            && Images.ValueEquals(other.Images)
            && OptionGroups.ValueEquals(other.OptionGroups)
            && CategoryId.ValueEquals(other.CategoryId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(BasePrice);
        hash.AddValue(IsTaxable);
        hash.AddValue(Images);
        hash.AddValue(OptionGroups);
        hash.AddValue(CategoryId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
