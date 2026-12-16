using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.AllOf;

/// <summary>
/// All Of InvoiceLineItemOptionBase, InvoiceLineItemOption.
/// </summary>
[JsonConverter(typeof(InvoiceLineItemOptionConverter))]
public record InvoiceLineItemOption
{
    public required InvoiceLineItemOptionBase InvoiceLineItemOptionBase
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required InvoiceLineItemOptionProperties InvoiceLineItemOptionProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public void Deconstruct(out InvoiceLineItemOptionBase invoiceLineItemOptionBase,
        out InvoiceLineItemOptionProperties invoiceLineItemOptionProperties)
    {
        invoiceLineItemOptionBase = InvoiceLineItemOptionBase;
        invoiceLineItemOptionProperties = InvoiceLineItemOptionProperties;
    }

    public static implicit operator InvoiceLineItemOptionBase(InvoiceLineItemOption value) =>
        value.InvoiceLineItemOptionBase;

    public static implicit operator InvoiceLineItemOptionProperties(InvoiceLineItemOption value) =>
        value.InvoiceLineItemOptionProperties;
}

file class InvoiceLineItemOptionConverter : JsonConverter<InvoiceLineItemOption>
{
    public override InvoiceLineItemOption Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var invoiceLineItemOptionBase = root.Deserialize<InvoiceLineItemOptionBase>(options) ??
            throw new JsonException("Failed to deserialize InvoiceLineItemOptionBase");
        var invoiceLineItemOptionProperties = root.Deserialize<InvoiceLineItemOptionProperties>(options) ??
            throw new JsonException("Failed to deserialize InvoiceLineItemOptionProperties");
        var extras =
            AdditionalProperties.SharedBy(
                invoiceLineItemOptionBase.AdditionalProperties,
                invoiceLineItemOptionProperties.AdditionalProperties);
        invoiceLineItemOptionBase.AdditionalProperties.Clear();
        invoiceLineItemOptionProperties.AdditionalProperties.Clear();
        return new InvoiceLineItemOption
        {
            InvoiceLineItemOptionBase = invoiceLineItemOptionBase,
            InvoiceLineItemOptionProperties = invoiceLineItemOptionProperties,
            AdditionalProperties = extras,
        };
    }

    public override void Write(Utf8JsonWriter writer, InvoiceLineItemOption value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.InvoiceLineItemOptionProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.InvoiceLineItemOptionBase, options), written);
        writer.WriteUnwritten(value.AdditionalProperties, written);
        writer.WriteEndObject();
    }
}
