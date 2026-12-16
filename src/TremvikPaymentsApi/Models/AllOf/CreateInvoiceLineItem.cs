using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.AllOf;

/// <summary>
/// All Of InvoiceLineItemBase, CreateInvoiceLineItem.
/// </summary>
[JsonConverter(typeof(CreateInvoiceLineItemConverter))]
public record CreateInvoiceLineItem
{
    public required InvoiceLineItemBase InvoiceLineItemBase
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CreateInvoiceLineItemProperties CreateInvoiceLineItemProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public void Deconstruct(out InvoiceLineItemBase invoiceLineItemBase,
        out CreateInvoiceLineItemProperties createInvoiceLineItemProperties)
    {
        invoiceLineItemBase = InvoiceLineItemBase;
        createInvoiceLineItemProperties = CreateInvoiceLineItemProperties;
    }

    public static implicit operator InvoiceLineItemBase(CreateInvoiceLineItem value) => value.InvoiceLineItemBase;

    public static implicit operator CreateInvoiceLineItemProperties(CreateInvoiceLineItem value) =>
        value.CreateInvoiceLineItemProperties;
}

file class CreateInvoiceLineItemConverter : JsonConverter<CreateInvoiceLineItem>
{
    public override CreateInvoiceLineItem Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var invoiceLineItemBase = root.Deserialize<InvoiceLineItemBase>(options) ??
            throw new JsonException("Failed to deserialize InvoiceLineItemBase");
        var createInvoiceLineItemProperties = root.Deserialize<CreateInvoiceLineItemProperties>(options) ??
            throw new JsonException("Failed to deserialize CreateInvoiceLineItemProperties");
        var extras =
            AdditionalProperties.SharedBy(
                invoiceLineItemBase.AdditionalProperties,
                createInvoiceLineItemProperties.AdditionalProperties);
        invoiceLineItemBase.AdditionalProperties.Clear();
        createInvoiceLineItemProperties.AdditionalProperties.Clear();
        return new CreateInvoiceLineItem
        {
            InvoiceLineItemBase = invoiceLineItemBase,
            CreateInvoiceLineItemProperties = createInvoiceLineItemProperties,
            AdditionalProperties = extras,
        };
    }

    public override void Write(Utf8JsonWriter writer, CreateInvoiceLineItem value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.CreateInvoiceLineItemProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.InvoiceLineItemBase, options), written);
        writer.WriteUnwritten(value.AdditionalProperties, written);
        writer.WriteEndObject();
    }
}
