using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation.Attributes;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Represents a modifier or option applied to a scheduled payment line item.
/// </summary>
public record CreateScheduledPaymentLineItemOption
{
    /// <summary>
    /// The name of the option or modifier.
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(150, MinimumLength = 1)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The quantity of this option.
    /// </summary>
    [JsonPropertyName("quantity")]
    [Minimum(1)]
    public required int Quantity { get; init; }

    /// <summary>
    /// Optional price modification applied by this option. Can be positive, negative, or zero.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priceModifier")]
    public AmountDecimal? PriceModifier { get; init; }

    /// <summary>
    /// Optional group identifier to categorize related options (e.g., 'toppings').
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    [MaxLength(100)]
    public string? Group { get; init; }

    /// <summary>
    /// Optional list of images associated with this line item option.
    ///   This field is being deprecated in favor using the images associated with a productId and will soon be unsupported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageIds")]
    public IReadOnlyList<string>? ImageIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateScheduledPaymentLineItemOption? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Quantity.ValueEquals(other.Quantity)
            && PriceModifier.ValueEquals(other.PriceModifier)
            && Group.ValueEquals(other.Group)
            && ImageIds.ValueEquals(other.ImageIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Quantity);
        hash.AddValue(PriceModifier);
        hash.AddValue(Group);
        hash.AddValue(ImageIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
