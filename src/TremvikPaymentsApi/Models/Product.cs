using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A good or service offered by a merchant.
/// </summary>
public record Product
{
    /// <summary>
    /// ID of the product.
    /// </summary>
    [JsonPropertyName("productId")]
    public required string ProductId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    [JsonPropertyName("isTaxable")]
    public required bool IsTaxable { get; init; }

    /// <summary>
    /// Optional configuration options for a product, such as size or color.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optionGroups")]
    public IReadOnlyList<ProductOptionGroup>? OptionGroups { get; init; }

    /// <summary>
    /// Optional images associated with the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("images")]
    [MaxLength(20)]
    public IReadOnlyList<ProductImageMetadata>? Images { get; init; }

    /// <summary>
    /// The product taxonomy category associated with the product, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public ProductCategory? Category { get; init; }

    /// <summary>
    /// The date and time when the product was added.
    /// </summary>
    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    /// <summary>
    /// The date and time when the product was last updated.
    /// </summary>
    [JsonPropertyName("updatedOn")]
    public required DateTimeOffset UpdatedOn { get; init; }

    /// <summary>
    /// The date and time when the product was disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disabledOn")]
    public DateTimeOffset? DisabledOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Product? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProductId.ValueEquals(other.ProductId)
            && Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && BasePrice.ValueEquals(other.BasePrice)
            && IsTaxable.ValueEquals(other.IsTaxable)
            && OptionGroups.ValueEquals(other.OptionGroups)
            && Images.ValueEquals(other.Images)
            && Category.ValueEquals(other.Category)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && UpdatedOn.ValueEquals(other.UpdatedOn)
            && DisabledOn.ValueEquals(other.DisabledOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProductId);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(BasePrice);
        hash.AddValue(IsTaxable);
        hash.AddValue(OptionGroups);
        hash.AddValue(Images);
        hash.AddValue(Category);
        hash.AddValue(CreatedOn);
        hash.AddValue(UpdatedOn);
        hash.AddValue(DisabledOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
