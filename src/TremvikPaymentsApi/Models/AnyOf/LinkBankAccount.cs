using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.AnyOf;

[JsonConverter(typeof(LinkBankAccountConverter))]
public record LinkBankAccount
{
    private readonly Optional<BankAccountPayload> _bankAccountPayloadValue;

    private readonly Optional<IReadOnlyDictionary<string, JsonElement>> _mapOfJsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private LinkBankAccount(Optional<BankAccountPayload> bankAccountPayloadValue,
        Optional<IReadOnlyDictionary<string, JsonElement>> mapOfJsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _bankAccountPayloadValue = bankAccountPayloadValue;
        _mapOfJsonElementValue = mapOfJsonElementValue;
        _unknownValue = unknownValue;
    }

    public static LinkBankAccount BankAccountPayload(BankAccountPayload value) =>
        new(Optional<BankAccountPayload>.Some(value), default, default);

    public static LinkBankAccount MapOfJsonElement(IReadOnlyDictionary<string, JsonElement> value) =>
        new(default, Optional<IReadOnlyDictionary<string, JsonElement>>.Some(value.ToOrdinalDictionary()), default);

    internal static LinkBankAccount Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetBankAccountPayload([NotNullWhen(true)] out BankAccountPayload? value) =>
        _bankAccountPayloadValue.TryGetValue(out value);

    public bool TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value) =>
        _mapOfJsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator LinkBankAccount(BankAccountPayload value) => BankAccountPayload(value);

    public TResult Match<TResult>(Func<BankAccountPayload, TResult> onBankAccountPayload,
        Func<IReadOnlyDictionary<string, JsonElement>, TResult> onMapOfJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBankAccountPayload(out var bankAccountPayloadValue) => onBankAccountPayload(
                bankAccountPayloadValue),
            _ when TryGetMapOfJsonElement(out var mapOfJsonElementValue) => onMapOfJsonElement(mapOfJsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(LinkBankAccount)} holds no value.")
        };

    public void Match(Action<BankAccountPayload> onBankAccountPayload,
        Action<IReadOnlyDictionary<string, JsonElement>> onMapOfJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetBankAccountPayload(out var bankAccountPayloadValue)) onBankAccountPayload(bankAccountPayloadValue);
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue)) onMapOfJsonElement(mapOfJsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(LinkBankAccount)} holds no value.");
    }

    public virtual bool Equals(LinkBankAccount? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetBankAccountPayload(out var value) => other.TryGetBankAccountPayload(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMapOfJsonElement(out var value) => other.TryGetMapOfJsonElement(out var otherValue)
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

        if (TryGetBankAccountPayload(out var bankAccountPayloadValue))
        {
            hash.Add(0);
            hash.AddValue(bankAccountPayloadValue);
        }
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue))
        {
            hash.Add(1);
            hash.AddValue(mapOfJsonElementValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class LinkBankAccountConverter : JsonConverter<LinkBankAccount>
{
    public override LinkBankAccount Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<BankAccountPayload>(root, options, out var bankAccountPayloadValue))
        {
            return LinkBankAccount.BankAccountPayload(bankAccountPayloadValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyDictionary<string, JsonElement>>(
            root,
            options,
            out var mapOfJsonElementValue))
        {
            return LinkBankAccount.MapOfJsonElement(mapOfJsonElementValue);
        }
        return LinkBankAccount.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, LinkBankAccount value, JsonSerializerOptions options)
    {
        if (value.TryGetBankAccountPayload(out var bankAccountPayloadValue))
        {
            JsonSerializer.Serialize(writer, bankAccountPayloadValue, options);
        }
        else if (value.TryGetMapOfJsonElement(out var mapOfJsonElementValue))
        {
            JsonSerializer.Serialize(writer, mapOfJsonElementValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(LinkBankAccount)} contains no valid value to serialize.");
        }
    }
}
