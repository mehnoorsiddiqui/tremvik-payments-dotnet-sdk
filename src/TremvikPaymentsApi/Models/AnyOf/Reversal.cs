using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.AnyOf;

/// <summary>
/// Contains either a void or refund, depending on the method used to reverse the payment.
/// </summary>
[JsonConverter(typeof(ReversalConverter))]
public record Reversal
{
    private readonly Optional<ReversedWithVoid> _reversedWithVoidValue;

    private readonly Optional<ReversedWithRefund> _reversedWithRefundValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Reversal(Optional<ReversedWithVoid> reversedWithVoidValue,
        Optional<ReversedWithRefund> reversedWithRefundValue,
        Optional<UnknownArm> unknownValue)
    {
        _reversedWithVoidValue = reversedWithVoidValue;
        _reversedWithRefundValue = reversedWithRefundValue;
        _unknownValue = unknownValue;
    }

    public static Reversal ReversedWithVoid(ReversedWithVoid value) =>
        new(Optional<ReversedWithVoid>.Some(value), default, default);

    public static Reversal ReversedWithRefund(ReversedWithRefund value) =>
        new(default, Optional<ReversedWithRefund>.Some(value), default);

    internal static Reversal Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetReversedWithVoid([NotNullWhen(true)] out ReversedWithVoid? value) =>
        _reversedWithVoidValue.TryGetValue(out value);

    public bool TryGetReversedWithRefund([NotNullWhen(true)] out ReversedWithRefund? value) =>
        _reversedWithRefundValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Reversal(ReversedWithVoid value) => ReversedWithVoid(value);

    public static implicit operator Reversal(ReversedWithRefund value) => ReversedWithRefund(value);

    public TResult Match<TResult>(Func<ReversedWithVoid, TResult> onReversedWithVoid,
        Func<ReversedWithRefund, TResult> onReversedWithRefund,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetReversedWithVoid(out var reversedWithVoidValue) => onReversedWithVoid(reversedWithVoidValue),
            _ when TryGetReversedWithRefund(out var reversedWithRefundValue) => onReversedWithRefund(
                reversedWithRefundValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Reversal)} holds no value.")
        };

    public void Match(Action<ReversedWithVoid> onReversedWithVoid,
        Action<ReversedWithRefund> onReversedWithRefund,
        Action<JsonElement> otherwise)
    {
        if (TryGetReversedWithVoid(out var reversedWithVoidValue)) onReversedWithVoid(reversedWithVoidValue);
        else if (TryGetReversedWithRefund(out var reversedWithRefundValue)) onReversedWithRefund(
            reversedWithRefundValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Reversal)} holds no value.");
    }

    public virtual bool Equals(Reversal? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetReversedWithVoid(out var value) => other.TryGetReversedWithVoid(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetReversedWithRefund(out var value) => other.TryGetReversedWithRefund(out var otherValue)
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

        if (TryGetReversedWithVoid(out var reversedWithVoidValue))
        {
            hash.Add(0);
            hash.AddValue(reversedWithVoidValue);
        }
        else if (TryGetReversedWithRefund(out var reversedWithRefundValue))
        {
            hash.Add(1);
            hash.AddValue(reversedWithRefundValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ReversalConverter : JsonConverter<Reversal>
{
    public override Reversal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ReversedWithVoid>(root, options, out var reversedWithVoidValue))
        {
            return Reversal.ReversedWithVoid(reversedWithVoidValue);
        }
        if (JsonSerializer.TryDeserialize<ReversedWithRefund>(root, options, out var reversedWithRefundValue))
        {
            return Reversal.ReversedWithRefund(reversedWithRefundValue);
        }
        return Reversal.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Reversal value, JsonSerializerOptions options)
    {
        if (value.TryGetReversedWithVoid(out var reversedWithVoidValue))
        {
            JsonSerializer.Serialize(writer, reversedWithVoidValue, options);
        }
        else if (value.TryGetReversedWithRefund(out var reversedWithRefundValue))
        {
            JsonSerializer.Serialize(writer, reversedWithRefundValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Reversal)} contains no valid value to serialize.");
        }
    }
}
