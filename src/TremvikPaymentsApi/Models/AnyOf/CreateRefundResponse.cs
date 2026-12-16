using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.AnyOf;

[JsonConverter(typeof(CreateRefundResponseConverter))]
public record CreateRefundResponse
{
    private readonly Optional<CardAcquiringRefund> _cardAcquiringRefundValue;

    private readonly Optional<AsyncCreatedRefund> _asyncCreatedRefundValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private CreateRefundResponse(Optional<CardAcquiringRefund> cardAcquiringRefundValue,
        Optional<AsyncCreatedRefund> asyncCreatedRefundValue,
        Optional<UnknownArm> unknownValue)
    {
        _cardAcquiringRefundValue = cardAcquiringRefundValue;
        _asyncCreatedRefundValue = asyncCreatedRefundValue;
        _unknownValue = unknownValue;
    }

    public static CreateRefundResponse CardAcquiringRefund(CardAcquiringRefund value) =>
        new(Optional<CardAcquiringRefund>.Some(value), default, default);

    public static CreateRefundResponse AsyncCreatedRefund(AsyncCreatedRefund value) =>
        new(default, Optional<AsyncCreatedRefund>.Some(value), default);

    internal static CreateRefundResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetCardAcquiringRefund([NotNullWhen(true)] out CardAcquiringRefund? value) =>
        _cardAcquiringRefundValue.TryGetValue(out value);

    public bool TryGetAsyncCreatedRefund([NotNullWhen(true)] out AsyncCreatedRefund? value) =>
        _asyncCreatedRefundValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator CreateRefundResponse(CardAcquiringRefund value) => CardAcquiringRefund(value);

    public static implicit operator CreateRefundResponse(AsyncCreatedRefund value) => AsyncCreatedRefund(value);

    public TResult Match<TResult>(Func<CardAcquiringRefund, TResult> onCardAcquiringRefund,
        Func<AsyncCreatedRefund, TResult> onAsyncCreatedRefund,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCardAcquiringRefund(out var cardAcquiringRefundValue) => onCardAcquiringRefund(
                cardAcquiringRefundValue),
            _ when TryGetAsyncCreatedRefund(out var asyncCreatedRefundValue) => onAsyncCreatedRefund(
                asyncCreatedRefundValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(CreateRefundResponse)} holds no value.")
        };

    public void Match(Action<CardAcquiringRefund> onCardAcquiringRefund,
        Action<AsyncCreatedRefund> onAsyncCreatedRefund,
        Action<JsonElement> otherwise)
    {
        if (TryGetCardAcquiringRefund(out var cardAcquiringRefundValue)) onCardAcquiringRefund(
            cardAcquiringRefundValue);
        else if (TryGetAsyncCreatedRefund(out var asyncCreatedRefundValue)) onAsyncCreatedRefund(
            asyncCreatedRefundValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(CreateRefundResponse)} holds no value.");
    }

    public virtual bool Equals(CreateRefundResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetCardAcquiringRefund(out var value) => other.TryGetCardAcquiringRefund(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAsyncCreatedRefund(out var value) => other.TryGetAsyncCreatedRefund(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetCardAcquiringRefund(out var cardAcquiringRefundValue))
        {
            hash.Add(0);
            hash.AddValue(cardAcquiringRefundValue);
        }
        else if (TryGetAsyncCreatedRefund(out var asyncCreatedRefundValue))
        {
            hash.Add(1);
            hash.AddValue(asyncCreatedRefundValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class CreateRefundResponseConverter : JsonConverter<CreateRefundResponse>
{
    public override CreateRefundResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<CardAcquiringRefund>(root, options, out var cardAcquiringRefundValue))
        {
            return CreateRefundResponse.CardAcquiringRefund(cardAcquiringRefundValue);
        }
        if (JsonSerializer.TryDeserialize<AsyncCreatedRefund>(root, options, out var asyncCreatedRefundValue))
        {
            return CreateRefundResponse.AsyncCreatedRefund(asyncCreatedRefundValue);
        }
        return CreateRefundResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, CreateRefundResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetCardAcquiringRefund(out var cardAcquiringRefundValue))
        {
            JsonSerializer.Serialize(writer, cardAcquiringRefundValue, options);
        }
        else if (value.TryGetAsyncCreatedRefund(out var asyncCreatedRefundValue))
        {
            JsonSerializer.Serialize(writer, asyncCreatedRefundValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(CreateRefundResponse)} contains no valid value to serialize.");
        }
    }
}
