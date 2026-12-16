using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record CreatePaymentLineItemValidationError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("productId")]
    public string? ProductId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basePrice")]
    public AmountDecimalValidationError? BasePrice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public IReadOnlyDictionary<string, CreatePaymentLineItemOptionValidationError>? Options
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quantity")]
    public string? Quantity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageIds")]
    public string? ImageIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreatePaymentLineItemValidationError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProductId.ValueEquals(other.ProductId)
            && Name.ValueEquals(other.Name)
            && BasePrice.ValueEquals(other.BasePrice)
            && Options.ValueEquals(other.Options)
            && Quantity.ValueEquals(other.Quantity)
            && ImageIds.ValueEquals(other.ImageIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProductId);
        hash.AddValue(Name);
        hash.AddValue(BasePrice);
        hash.AddValue(Options);
        hash.AddValue(Quantity);
        hash.AddValue(ImageIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
