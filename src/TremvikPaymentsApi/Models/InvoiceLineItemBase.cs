using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation.Attributes;

namespace TremvikPaymentsApi.Models;

public record InvoiceLineItemBase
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
    /// Optional unique identifier associating the line item with a product.
    ///   When provided, images associated with the product will be included on the line item.
    ///   This does not populate other details of the line item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("productId")]
    [MaxLength(36)]
    public string? ProductId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
