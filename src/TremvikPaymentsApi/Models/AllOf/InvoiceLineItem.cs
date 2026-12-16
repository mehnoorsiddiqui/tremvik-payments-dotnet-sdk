using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.AllOf;

/// <summary>
/// All Of InvoiceLineItemBase, InvoiceLineItem.
/// </summary>
[JsonConverter(typeof(InvoiceLineItemConverter))]
public record InvoiceLineItem
{
    public required InvoiceLineItemBase InvoiceLineItemBase
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required InvoiceLineItemProperties InvoiceLineItemProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public void Deconstruct(out InvoiceLineItemBase invoiceLineItemBase,
        out InvoiceLineItemProperties invoiceLineItemProperties)
    {
        invoiceLineItemBase = InvoiceLineItemBase;
        invoiceLineItemProperties = InvoiceLineItemProperties;
    }

    public static implicit operator InvoiceLineItemBase(InvoiceLineItem value) => value.InvoiceLineItemBase;

    public static implicit operator InvoiceLineItemProperties(InvoiceLineItem value) => value.InvoiceLineItemProperties;
}

file class InvoiceLineItemConverter : JsonConverter<InvoiceLineItem>
{
    public override InvoiceLineItem Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var invoiceLineItemBase = root.Deserialize<InvoiceLineItemBase>(options) ??
            throw new JsonException("Failed to deserialize InvoiceLineItemBase");
        var invoiceLineItemProperties = root.Deserialize<InvoiceLineItemProperties>(options) ??
            throw new JsonException("Failed to deserialize InvoiceLineItemProperties");
        var extras =
            AdditionalProperties.SharedBy(
                invoiceLineItemBase.AdditionalProperties,
                invoiceLineItemProperties.AdditionalProperties);
        invoiceLineItemBase.AdditionalProperties.Clear();
        invoiceLineItemProperties.AdditionalProperties.Clear();
        return new InvoiceLineItem
        {
            InvoiceLineItemBase = invoiceLineItemBase,
            InvoiceLineItemProperties = invoiceLineItemProperties,
            AdditionalProperties = extras,
        };
    }

    public override void Write(Utf8JsonWriter writer, InvoiceLineItem value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.InvoiceLineItemProperties, options), written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.InvoiceLineItemBase, options), written);
        writer.WriteUnwritten(value.AdditionalProperties, written);
        writer.WriteEndObject();
    }
}
