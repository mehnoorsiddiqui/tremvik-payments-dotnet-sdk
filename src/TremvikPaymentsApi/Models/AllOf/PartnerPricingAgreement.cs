using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.AllOf;

/// <summary>
/// All Of FeePlanAgreement, PartnerPricingAgreement.
/// </summary>
[JsonConverter(typeof(PartnerPricingAgreementConverter))]
public record PartnerPricingAgreement
{
    public required FeePlanAgreement FeePlanAgreement
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required PartnerPricingAgreementProperties PartnerPricingAgreementProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public void Deconstruct(out FeePlanAgreement feePlanAgreement,
        out PartnerPricingAgreementProperties partnerPricingAgreementProperties)
    {
        feePlanAgreement = FeePlanAgreement;
        partnerPricingAgreementProperties = PartnerPricingAgreementProperties;
    }

    public static implicit operator FeePlanAgreement(PartnerPricingAgreement value) => value.FeePlanAgreement;

    public static implicit operator PartnerPricingAgreementProperties(PartnerPricingAgreement value) =>
        value.PartnerPricingAgreementProperties;
}

file class PartnerPricingAgreementConverter : JsonConverter<PartnerPricingAgreement>
{
    public override PartnerPricingAgreement Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var feePlanAgreement = root.Deserialize<FeePlanAgreement>(options) ??
            throw new JsonException("Failed to deserialize FeePlanAgreement");
        var partnerPricingAgreementProperties = root.Deserialize<PartnerPricingAgreementProperties>(options) ??
            throw new JsonException("Failed to deserialize PartnerPricingAgreementProperties");
        var extras =
            AdditionalProperties.SharedBy(
                feePlanAgreement.AdditionalProperties,
                partnerPricingAgreementProperties.AdditionalProperties);
        feePlanAgreement.AdditionalProperties.Clear();
        partnerPricingAgreementProperties.AdditionalProperties.Clear();
        return new PartnerPricingAgreement
        {
            FeePlanAgreement = feePlanAgreement,
            PartnerPricingAgreementProperties = partnerPricingAgreementProperties,
            AdditionalProperties = extras,
        };
    }

    public override void Write(Utf8JsonWriter writer, PartnerPricingAgreement value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.PartnerPricingAgreementProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.FeePlanAgreement, options), written);
        writer.WriteUnwritten(value.AdditionalProperties, written);
        writer.WriteEndObject();
    }
}
