using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation.Attributes;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Represents a single line item in a payment link, including optional modifiers and quantity.
/// </summary>
public record CreatePaymentLinkLineItem
{
    /// <summary>
    /// The name of the item.
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(150, MinimumLength = 1)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The base price of the item before applying option modifiers.
    /// </summary>
    [JsonPropertyName("basePrice")]
    public required AmountDecimal BasePrice
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The quantity of this item.
    /// </summary>
    [JsonPropertyName("quantity")]
    [Minimum(1)]
    public required int Quantity { get; init; }

    /// <summary>
    /// Optional list of modifiers applied to this item (e.g., toppings, upgrades, customizations).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public IReadOnlyList<CreatePaymentLinkLineItemOption>? Options { get; init; }

    /// <summary>
    /// Optional list of images associated with this line item.
    ///   This field is being deprecated in favor using the images associated with a productId and will soon be unsupported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageIds")]
    public IReadOnlyList<string>? ImageIds { get; init; }

    /// <summary>
    /// Optional unique identifier associating the line item with a product.
    ///   When provided, images associated with the product will be included on the line item.
    ///   This does not populate other details of the line item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("productId")]
    public string? ProductId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreatePaymentLinkLineItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && BasePrice.ValueEquals(other.BasePrice)
            && Quantity.ValueEquals(other.Quantity)
            && Options.ValueEquals(other.Options)
            && ImageIds.ValueEquals(other.ImageIds)
            && ProductId.ValueEquals(other.ProductId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(BasePrice);
        hash.AddValue(Quantity);
        hash.AddValue(Options);
        hash.AddValue(ImageIds);
        hash.AddValue(ProductId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
