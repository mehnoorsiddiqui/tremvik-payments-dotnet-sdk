using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.OneOf;

/// <summary>
/// A method of sending money
/// </summary>
[JsonConverter(typeof(PaymentMethodConverter))]
public record PaymentMethod
{
    private readonly Optional<TremvikPursePaymentMethod> _tremvikPursePaymentMethodValue;

    private readonly Optional<AchDebitLoadPaymentMethod> _achDebitLoadPaymentMethodValue;

    private readonly Optional<AchDebitChargePaymentMethod> _achDebitChargePaymentMethodValue;

    private readonly Optional<AchCreditRegularPaymentMethod> _achCreditRegularPaymentMethodValue;

    private readonly Optional<AchCreditSameDayPaymentMethod> _achCreditSameDayPaymentMethodValue;

    private readonly Optional<RealtimeCreditPaymentMethod> _realtimeCreditPaymentMethodValue;

    private readonly Optional<CardPaymentPaymentMethod> _cardPaymentPaymentMethodValue;

    private readonly Optional<CardCreditPaymentMethod> _cardCreditPaymentMethodValue;

    private readonly Optional<CardDebitPaymentMethod> _cardDebitPaymentMethodValue;

    private readonly Optional<ApplePayPaymentMethod> _applePayPaymentMethodValue;

    private readonly Optional<CardPresentPaymentPaymentMethod> _cardPresentPaymentPaymentMethodValue;

    private readonly Optional<ExpressBankCreditPaymentMethod> _expressBankCreditPaymentMethodValue;

    private readonly Optional<ApplePayCreditPaymentMethod> _applePayCreditPaymentMethodValue;

    private readonly Optional<ApplePayDebitPaymentMethod> _applePayDebitPaymentMethodValue;

    private readonly Optional<GooglePayPaymentMethod> _googlePayPaymentMethodValue;

    private readonly Optional<GooglePayCreditPaymentMethod> _googlePayCreditPaymentMethodValue;

    private readonly Optional<GooglePayDebitPaymentMethod> _googlePayDebitPaymentMethodValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private PaymentMethod(Optional<TremvikPursePaymentMethod> tremvikPursePaymentMethodValue,
        Optional<AchDebitLoadPaymentMethod> achDebitLoadPaymentMethodValue,
        Optional<AchDebitChargePaymentMethod> achDebitChargePaymentMethodValue,
        Optional<AchCreditRegularPaymentMethod> achCreditRegularPaymentMethodValue,
        Optional<AchCreditSameDayPaymentMethod> achCreditSameDayPaymentMethodValue,
        Optional<RealtimeCreditPaymentMethod> realtimeCreditPaymentMethodValue,
        Optional<CardPaymentPaymentMethod> cardPaymentPaymentMethodValue,
        Optional<CardCreditPaymentMethod> cardCreditPaymentMethodValue,
        Optional<CardDebitPaymentMethod> cardDebitPaymentMethodValue,
        Optional<ApplePayPaymentMethod> applePayPaymentMethodValue,
        Optional<CardPresentPaymentPaymentMethod> cardPresentPaymentPaymentMethodValue,
        Optional<ExpressBankCreditPaymentMethod> expressBankCreditPaymentMethodValue,
        Optional<ApplePayCreditPaymentMethod> applePayCreditPaymentMethodValue,
        Optional<ApplePayDebitPaymentMethod> applePayDebitPaymentMethodValue,
        Optional<GooglePayPaymentMethod> googlePayPaymentMethodValue,
        Optional<GooglePayCreditPaymentMethod> googlePayCreditPaymentMethodValue,
        Optional<GooglePayDebitPaymentMethod> googlePayDebitPaymentMethodValue,
        Optional<UnknownArm> unknownValue)
    {
        _tremvikPursePaymentMethodValue = tremvikPursePaymentMethodValue;
        _achDebitLoadPaymentMethodValue = achDebitLoadPaymentMethodValue;
        _achDebitChargePaymentMethodValue = achDebitChargePaymentMethodValue;
        _achCreditRegularPaymentMethodValue = achCreditRegularPaymentMethodValue;
        _achCreditSameDayPaymentMethodValue = achCreditSameDayPaymentMethodValue;
        _realtimeCreditPaymentMethodValue = realtimeCreditPaymentMethodValue;
        _cardPaymentPaymentMethodValue = cardPaymentPaymentMethodValue;
        _cardCreditPaymentMethodValue = cardCreditPaymentMethodValue;
        _cardDebitPaymentMethodValue = cardDebitPaymentMethodValue;
        _applePayPaymentMethodValue = applePayPaymentMethodValue;
        _cardPresentPaymentPaymentMethodValue = cardPresentPaymentPaymentMethodValue;
        _expressBankCreditPaymentMethodValue = expressBankCreditPaymentMethodValue;
        _applePayCreditPaymentMethodValue = applePayCreditPaymentMethodValue;
        _applePayDebitPaymentMethodValue = applePayDebitPaymentMethodValue;
        _googlePayPaymentMethodValue = googlePayPaymentMethodValue;
        _googlePayCreditPaymentMethodValue = googlePayCreditPaymentMethodValue;
        _googlePayDebitPaymentMethodValue = googlePayDebitPaymentMethodValue;
        _unknownValue = unknownValue;
    }

    public static PaymentMethod TremvikPursePaymentMethod(TremvikPursePaymentMethod value) =>
        new(
            Optional<TremvikPursePaymentMethod>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static PaymentMethod AchDebitLoadPaymentMethod(AchDebitLoadPaymentMethod value) =>
        new(
            default,
            Optional<AchDebitLoadPaymentMethod>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static PaymentMethod AchDebitChargePaymentMethod(AchDebitChargePaymentMethod value) =>
        new(
            default,
            default,
            Optional<AchDebitChargePaymentMethod>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static PaymentMethod AchCreditRegularPaymentMethod(AchCreditRegularPaymentMethod value) =>
        new(
            default,
            default,
            default,
            Optional<AchCreditRegularPaymentMethod>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static PaymentMethod AchCreditSameDayPaymentMethod(AchCreditSameDayPaymentMethod value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<AchCreditSameDayPaymentMethod>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static PaymentMethod RealtimeCreditPaymentMethod(RealtimeCreditPaymentMethod value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<RealtimeCreditPaymentMethod>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static PaymentMethod CardPaymentPaymentMethod(CardPaymentPaymentMethod value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CardPaymentPaymentMethod>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static PaymentMethod CardCreditPaymentMethod(CardCreditPaymentMethod value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CardCreditPaymentMethod>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static PaymentMethod CardDebitPaymentMethod(CardDebitPaymentMethod value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CardDebitPaymentMethod>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static PaymentMethod ApplePayPaymentMethod(ApplePayPaymentMethod value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ApplePayPaymentMethod>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static PaymentMethod CardPresentPaymentPaymentMethod(CardPresentPaymentPaymentMethod value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CardPresentPaymentPaymentMethod>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static PaymentMethod ExpressBankCreditPaymentMethod(ExpressBankCreditPaymentMethod value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ExpressBankCreditPaymentMethod>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    public static PaymentMethod ApplePayCreditPaymentMethod(ApplePayCreditPaymentMethod value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ApplePayCreditPaymentMethod>.Some(value),
            default,
            default,
            default,
            default,
            default);

    public static PaymentMethod ApplePayDebitPaymentMethod(ApplePayDebitPaymentMethod value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ApplePayDebitPaymentMethod>.Some(value),
            default,
            default,
            default,
            default);

    public static PaymentMethod GooglePayPaymentMethod(GooglePayPaymentMethod value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<GooglePayPaymentMethod>.Some(value),
            default,
            default,
            default);

    public static PaymentMethod GooglePayCreditPaymentMethod(GooglePayCreditPaymentMethod value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<GooglePayCreditPaymentMethod>.Some(value),
            default,
            default);

    public static PaymentMethod GooglePayDebitPaymentMethod(GooglePayDebitPaymentMethod value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<GooglePayDebitPaymentMethod>.Some(value),
            default);

    internal static PaymentMethod Unknown(JsonElement value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetTremvikPursePaymentMethod([NotNullWhen(true)] out TremvikPursePaymentMethod? value) =>
        _tremvikPursePaymentMethodValue.TryGetValue(out value);

    public bool TryGetAchDebitLoadPaymentMethod([NotNullWhen(true)] out AchDebitLoadPaymentMethod? value) =>
        _achDebitLoadPaymentMethodValue.TryGetValue(out value);

    public bool TryGetAchDebitChargePaymentMethod([NotNullWhen(true)] out AchDebitChargePaymentMethod? value) =>
        _achDebitChargePaymentMethodValue.TryGetValue(out value);

    public bool TryGetAchCreditRegularPaymentMethod([NotNullWhen(true)] out AchCreditRegularPaymentMethod? value) =>
        _achCreditRegularPaymentMethodValue.TryGetValue(out value);

    public bool TryGetAchCreditSameDayPaymentMethod([NotNullWhen(true)] out AchCreditSameDayPaymentMethod? value) =>
        _achCreditSameDayPaymentMethodValue.TryGetValue(out value);

    public bool TryGetRealtimeCreditPaymentMethod([NotNullWhen(true)] out RealtimeCreditPaymentMethod? value) =>
        _realtimeCreditPaymentMethodValue.TryGetValue(out value);

    public bool TryGetCardPaymentPaymentMethod([NotNullWhen(true)] out CardPaymentPaymentMethod? value) =>
        _cardPaymentPaymentMethodValue.TryGetValue(out value);

    public bool TryGetCardCreditPaymentMethod([NotNullWhen(true)] out CardCreditPaymentMethod? value) =>
        _cardCreditPaymentMethodValue.TryGetValue(out value);

    public bool TryGetCardDebitPaymentMethod([NotNullWhen(true)] out CardDebitPaymentMethod? value) =>
        _cardDebitPaymentMethodValue.TryGetValue(out value);

    public bool TryGetApplePayPaymentMethod([NotNullWhen(true)] out ApplePayPaymentMethod? value) =>
        _applePayPaymentMethodValue.TryGetValue(out value);

    public bool TryGetCardPresentPaymentPaymentMethod([NotNullWhen(true)] out CardPresentPaymentPaymentMethod? value) =>
        _cardPresentPaymentPaymentMethodValue.TryGetValue(out value);

    public bool TryGetExpressBankCreditPaymentMethod([NotNullWhen(true)] out ExpressBankCreditPaymentMethod? value) =>
        _expressBankCreditPaymentMethodValue.TryGetValue(out value);

    public bool TryGetApplePayCreditPaymentMethod([NotNullWhen(true)] out ApplePayCreditPaymentMethod? value) =>
        _applePayCreditPaymentMethodValue.TryGetValue(out value);

    public bool TryGetApplePayDebitPaymentMethod([NotNullWhen(true)] out ApplePayDebitPaymentMethod? value) =>
        _applePayDebitPaymentMethodValue.TryGetValue(out value);

    public bool TryGetGooglePayPaymentMethod([NotNullWhen(true)] out GooglePayPaymentMethod? value) =>
        _googlePayPaymentMethodValue.TryGetValue(out value);

    public bool TryGetGooglePayCreditPaymentMethod([NotNullWhen(true)] out GooglePayCreditPaymentMethod? value) =>
        _googlePayCreditPaymentMethodValue.TryGetValue(out value);

    public bool TryGetGooglePayDebitPaymentMethod([NotNullWhen(true)] out GooglePayDebitPaymentMethod? value) =>
        _googlePayDebitPaymentMethodValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator PaymentMethod(TremvikPursePaymentMethod value) => TremvikPursePaymentMethod(value);

    public static implicit operator PaymentMethod(AchDebitLoadPaymentMethod value) => AchDebitLoadPaymentMethod(value);

    public static implicit operator PaymentMethod(AchDebitChargePaymentMethod value) =>
        AchDebitChargePaymentMethod(value);

    public static implicit operator PaymentMethod(AchCreditRegularPaymentMethod value) =>
        AchCreditRegularPaymentMethod(value);

    public static implicit operator PaymentMethod(AchCreditSameDayPaymentMethod value) =>
        AchCreditSameDayPaymentMethod(value);

    public static implicit operator PaymentMethod(RealtimeCreditPaymentMethod value) =>
        RealtimeCreditPaymentMethod(value);

    public static implicit operator PaymentMethod(CardPaymentPaymentMethod value) => CardPaymentPaymentMethod(value);

    public static implicit operator PaymentMethod(CardCreditPaymentMethod value) => CardCreditPaymentMethod(value);

    public static implicit operator PaymentMethod(CardDebitPaymentMethod value) => CardDebitPaymentMethod(value);

    public static implicit operator PaymentMethod(ApplePayPaymentMethod value) => ApplePayPaymentMethod(value);

    public static implicit operator PaymentMethod(CardPresentPaymentPaymentMethod value) =>
        CardPresentPaymentPaymentMethod(value);

    public static implicit operator PaymentMethod(ExpressBankCreditPaymentMethod value) =>
        ExpressBankCreditPaymentMethod(value);

    public static implicit operator PaymentMethod(ApplePayCreditPaymentMethod value) =>
        ApplePayCreditPaymentMethod(value);

    public static implicit operator PaymentMethod(ApplePayDebitPaymentMethod value) =>
        ApplePayDebitPaymentMethod(value);

    public static implicit operator PaymentMethod(GooglePayPaymentMethod value) => GooglePayPaymentMethod(value);

    public static implicit operator PaymentMethod(GooglePayCreditPaymentMethod value) =>
        GooglePayCreditPaymentMethod(value);

    public static implicit operator PaymentMethod(GooglePayDebitPaymentMethod value) =>
        GooglePayDebitPaymentMethod(value);

    public TResult Match<TResult>(Func<TremvikPursePaymentMethod, TResult> onTremvikPursePaymentMethod,
        Func<AchDebitLoadPaymentMethod, TResult> onAchDebitLoadPaymentMethod,
        Func<AchDebitChargePaymentMethod, TResult> onAchDebitChargePaymentMethod,
        Func<AchCreditRegularPaymentMethod, TResult> onAchCreditRegularPaymentMethod,
        Func<AchCreditSameDayPaymentMethod, TResult> onAchCreditSameDayPaymentMethod,
        Func<RealtimeCreditPaymentMethod, TResult> onRealtimeCreditPaymentMethod,
        Func<CardPaymentPaymentMethod, TResult> onCardPaymentPaymentMethod,
        Func<CardCreditPaymentMethod, TResult> onCardCreditPaymentMethod,
        Func<CardDebitPaymentMethod, TResult> onCardDebitPaymentMethod,
        Func<ApplePayPaymentMethod, TResult> onApplePayPaymentMethod,
        Func<CardPresentPaymentPaymentMethod, TResult> onCardPresentPaymentPaymentMethod,
        Func<ExpressBankCreditPaymentMethod, TResult> onExpressBankCreditPaymentMethod,
        Func<ApplePayCreditPaymentMethod, TResult> onApplePayCreditPaymentMethod,
        Func<ApplePayDebitPaymentMethod, TResult> onApplePayDebitPaymentMethod,
        Func<GooglePayPaymentMethod, TResult> onGooglePayPaymentMethod,
        Func<GooglePayCreditPaymentMethod, TResult> onGooglePayCreditPaymentMethod,
        Func<GooglePayDebitPaymentMethod, TResult> onGooglePayDebitPaymentMethod,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTremvikPursePaymentMethod(
                out var tremvikPursePaymentMethodValue) => onTremvikPursePaymentMethod(tremvikPursePaymentMethodValue),
            _ when TryGetAchDebitLoadPaymentMethod(
                out var achDebitLoadPaymentMethodValue) => onAchDebitLoadPaymentMethod(achDebitLoadPaymentMethodValue),
            _ when TryGetAchDebitChargePaymentMethod(
                out var achDebitChargePaymentMethodValue) => onAchDebitChargePaymentMethod(
                achDebitChargePaymentMethodValue),
            _ when TryGetAchCreditRegularPaymentMethod(
                out var achCreditRegularPaymentMethodValue) => onAchCreditRegularPaymentMethod(
                achCreditRegularPaymentMethodValue),
            _ when TryGetAchCreditSameDayPaymentMethod(
                out var achCreditSameDayPaymentMethodValue) => onAchCreditSameDayPaymentMethod(
                achCreditSameDayPaymentMethodValue),
            _ when TryGetRealtimeCreditPaymentMethod(
                out var realtimeCreditPaymentMethodValue) => onRealtimeCreditPaymentMethod(
                realtimeCreditPaymentMethodValue),
            _ when TryGetCardPaymentPaymentMethod(out var cardPaymentPaymentMethodValue) => onCardPaymentPaymentMethod(
                cardPaymentPaymentMethodValue),
            _ when TryGetCardCreditPaymentMethod(out var cardCreditPaymentMethodValue) => onCardCreditPaymentMethod(
                cardCreditPaymentMethodValue),
            _ when TryGetCardDebitPaymentMethod(out var cardDebitPaymentMethodValue) => onCardDebitPaymentMethod(
                cardDebitPaymentMethodValue),
            _ when TryGetApplePayPaymentMethod(out var applePayPaymentMethodValue) => onApplePayPaymentMethod(
                applePayPaymentMethodValue),
            _ when TryGetCardPresentPaymentPaymentMethod(
                out var cardPresentPaymentPaymentMethodValue) => onCardPresentPaymentPaymentMethod(
                cardPresentPaymentPaymentMethodValue),
            _ when TryGetExpressBankCreditPaymentMethod(
                out var expressBankCreditPaymentMethodValue) => onExpressBankCreditPaymentMethod(
                expressBankCreditPaymentMethodValue),
            _ when TryGetApplePayCreditPaymentMethod(
                out var applePayCreditPaymentMethodValue) => onApplePayCreditPaymentMethod(
                applePayCreditPaymentMethodValue),
            _ when TryGetApplePayDebitPaymentMethod(
                out var applePayDebitPaymentMethodValue) => onApplePayDebitPaymentMethod(
                applePayDebitPaymentMethodValue),
            _ when TryGetGooglePayPaymentMethod(out var googlePayPaymentMethodValue) => onGooglePayPaymentMethod(
                googlePayPaymentMethodValue),
            _ when TryGetGooglePayCreditPaymentMethod(
                out var googlePayCreditPaymentMethodValue) => onGooglePayCreditPaymentMethod(
                googlePayCreditPaymentMethodValue),
            _ when TryGetGooglePayDebitPaymentMethod(
                out var googlePayDebitPaymentMethodValue) => onGooglePayDebitPaymentMethod(
                googlePayDebitPaymentMethodValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(PaymentMethod)} holds no value.")
        };

    public void Match(Action<TremvikPursePaymentMethod> onTremvikPursePaymentMethod,
        Action<AchDebitLoadPaymentMethod> onAchDebitLoadPaymentMethod,
        Action<AchDebitChargePaymentMethod> onAchDebitChargePaymentMethod,
        Action<AchCreditRegularPaymentMethod> onAchCreditRegularPaymentMethod,
        Action<AchCreditSameDayPaymentMethod> onAchCreditSameDayPaymentMethod,
        Action<RealtimeCreditPaymentMethod> onRealtimeCreditPaymentMethod,
        Action<CardPaymentPaymentMethod> onCardPaymentPaymentMethod,
        Action<CardCreditPaymentMethod> onCardCreditPaymentMethod,
        Action<CardDebitPaymentMethod> onCardDebitPaymentMethod,
        Action<ApplePayPaymentMethod> onApplePayPaymentMethod,
        Action<CardPresentPaymentPaymentMethod> onCardPresentPaymentPaymentMethod,
        Action<ExpressBankCreditPaymentMethod> onExpressBankCreditPaymentMethod,
        Action<ApplePayCreditPaymentMethod> onApplePayCreditPaymentMethod,
        Action<ApplePayDebitPaymentMethod> onApplePayDebitPaymentMethod,
        Action<GooglePayPaymentMethod> onGooglePayPaymentMethod,
        Action<GooglePayCreditPaymentMethod> onGooglePayCreditPaymentMethod,
        Action<GooglePayDebitPaymentMethod> onGooglePayDebitPaymentMethod,
        Action<JsonElement> otherwise)
    {
        if (TryGetTremvikPursePaymentMethod(out var tremvikPursePaymentMethodValue)) onTremvikPursePaymentMethod(
            tremvikPursePaymentMethodValue);
        else if (TryGetAchDebitLoadPaymentMethod(out var achDebitLoadPaymentMethodValue)) onAchDebitLoadPaymentMethod(
            achDebitLoadPaymentMethodValue);
        else if (TryGetAchDebitChargePaymentMethod(
            out var achDebitChargePaymentMethodValue)) onAchDebitChargePaymentMethod(achDebitChargePaymentMethodValue);
        else if (TryGetAchCreditRegularPaymentMethod(
            out var achCreditRegularPaymentMethodValue)) onAchCreditRegularPaymentMethod(
            achCreditRegularPaymentMethodValue);
        else if (TryGetAchCreditSameDayPaymentMethod(
            out var achCreditSameDayPaymentMethodValue)) onAchCreditSameDayPaymentMethod(
            achCreditSameDayPaymentMethodValue);
        else if (TryGetRealtimeCreditPaymentMethod(
            out var realtimeCreditPaymentMethodValue)) onRealtimeCreditPaymentMethod(realtimeCreditPaymentMethodValue);
        else if (TryGetCardPaymentPaymentMethod(out var cardPaymentPaymentMethodValue)) onCardPaymentPaymentMethod(
            cardPaymentPaymentMethodValue);
        else if (TryGetCardCreditPaymentMethod(out var cardCreditPaymentMethodValue)) onCardCreditPaymentMethod(
            cardCreditPaymentMethodValue);
        else if (TryGetCardDebitPaymentMethod(out var cardDebitPaymentMethodValue)) onCardDebitPaymentMethod(
            cardDebitPaymentMethodValue);
        else if (TryGetApplePayPaymentMethod(out var applePayPaymentMethodValue)) onApplePayPaymentMethod(
            applePayPaymentMethodValue);
        else if (TryGetCardPresentPaymentPaymentMethod(
            out var cardPresentPaymentPaymentMethodValue)) onCardPresentPaymentPaymentMethod(
            cardPresentPaymentPaymentMethodValue);
        else if (TryGetExpressBankCreditPaymentMethod(
            out var expressBankCreditPaymentMethodValue)) onExpressBankCreditPaymentMethod(
            expressBankCreditPaymentMethodValue);
        else if (TryGetApplePayCreditPaymentMethod(
            out var applePayCreditPaymentMethodValue)) onApplePayCreditPaymentMethod(applePayCreditPaymentMethodValue);
        else if (TryGetApplePayDebitPaymentMethod(
            out var applePayDebitPaymentMethodValue)) onApplePayDebitPaymentMethod(applePayDebitPaymentMethodValue);
        else if (TryGetGooglePayPaymentMethod(out var googlePayPaymentMethodValue)) onGooglePayPaymentMethod(
            googlePayPaymentMethodValue);
        else if (TryGetGooglePayCreditPaymentMethod(
            out var googlePayCreditPaymentMethodValue)) onGooglePayCreditPaymentMethod(
            googlePayCreditPaymentMethodValue);
        else if (TryGetGooglePayDebitPaymentMethod(
            out var googlePayDebitPaymentMethodValue)) onGooglePayDebitPaymentMethod(googlePayDebitPaymentMethodValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(PaymentMethod)} holds no value.");
    }

    public virtual bool Equals(PaymentMethod? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetTremvikPursePaymentMethod(out var value) => other.TryGetTremvikPursePaymentMethod(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAchDebitLoadPaymentMethod(out var value) => other.TryGetAchDebitLoadPaymentMethod(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAchDebitChargePaymentMethod(out var value) => other.TryGetAchDebitChargePaymentMethod(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAchCreditRegularPaymentMethod(out var value) => other.TryGetAchCreditRegularPaymentMethod(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAchCreditSameDayPaymentMethod(out var value) => other.TryGetAchCreditSameDayPaymentMethod(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetRealtimeCreditPaymentMethod(out var value) => other.TryGetRealtimeCreditPaymentMethod(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCardPaymentPaymentMethod(out var value) => other.TryGetCardPaymentPaymentMethod(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCardCreditPaymentMethod(out var value) => other.TryGetCardCreditPaymentMethod(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCardDebitPaymentMethod(out var value) => other.TryGetCardDebitPaymentMethod(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetApplePayPaymentMethod(out var value) => other.TryGetApplePayPaymentMethod(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCardPresentPaymentPaymentMethod(out var value) => other.TryGetCardPresentPaymentPaymentMethod(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetExpressBankCreditPaymentMethod(out var value) => other.TryGetExpressBankCreditPaymentMethod(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetApplePayCreditPaymentMethod(out var value) => other.TryGetApplePayCreditPaymentMethod(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetApplePayDebitPaymentMethod(out var value) => other.TryGetApplePayDebitPaymentMethod(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGooglePayPaymentMethod(out var value) => other.TryGetGooglePayPaymentMethod(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGooglePayCreditPaymentMethod(out var value) => other.TryGetGooglePayCreditPaymentMethod(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGooglePayDebitPaymentMethod(out var value) => other.TryGetGooglePayDebitPaymentMethod(
                    out var otherValue)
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

        if (TryGetTremvikPursePaymentMethod(out var tremvikPursePaymentMethodValue))
        {
            hash.Add(0);
            hash.AddValue(tremvikPursePaymentMethodValue);
        }
        else if (TryGetAchDebitLoadPaymentMethod(out var achDebitLoadPaymentMethodValue))
        {
            hash.Add(1);
            hash.AddValue(achDebitLoadPaymentMethodValue);
        }
        else if (TryGetAchDebitChargePaymentMethod(out var achDebitChargePaymentMethodValue))
        {
            hash.Add(2);
            hash.AddValue(achDebitChargePaymentMethodValue);
        }
        else if (TryGetAchCreditRegularPaymentMethod(out var achCreditRegularPaymentMethodValue))
        {
            hash.Add(3);
            hash.AddValue(achCreditRegularPaymentMethodValue);
        }
        else if (TryGetAchCreditSameDayPaymentMethod(out var achCreditSameDayPaymentMethodValue))
        {
            hash.Add(4);
            hash.AddValue(achCreditSameDayPaymentMethodValue);
        }
        else if (TryGetRealtimeCreditPaymentMethod(out var realtimeCreditPaymentMethodValue))
        {
            hash.Add(5);
            hash.AddValue(realtimeCreditPaymentMethodValue);
        }
        else if (TryGetCardPaymentPaymentMethod(out var cardPaymentPaymentMethodValue))
        {
            hash.Add(6);
            hash.AddValue(cardPaymentPaymentMethodValue);
        }
        else if (TryGetCardCreditPaymentMethod(out var cardCreditPaymentMethodValue))
        {
            hash.Add(7);
            hash.AddValue(cardCreditPaymentMethodValue);
        }
        else if (TryGetCardDebitPaymentMethod(out var cardDebitPaymentMethodValue))
        {
            hash.Add(8);
            hash.AddValue(cardDebitPaymentMethodValue);
        }
        else if (TryGetApplePayPaymentMethod(out var applePayPaymentMethodValue))
        {
            hash.Add(9);
            hash.AddValue(applePayPaymentMethodValue);
        }
        else if (TryGetCardPresentPaymentPaymentMethod(out var cardPresentPaymentPaymentMethodValue))
        {
            hash.Add(10);
            hash.AddValue(cardPresentPaymentPaymentMethodValue);
        }
        else if (TryGetExpressBankCreditPaymentMethod(out var expressBankCreditPaymentMethodValue))
        {
            hash.Add(11);
            hash.AddValue(expressBankCreditPaymentMethodValue);
        }
        else if (TryGetApplePayCreditPaymentMethod(out var applePayCreditPaymentMethodValue))
        {
            hash.Add(12);
            hash.AddValue(applePayCreditPaymentMethodValue);
        }
        else if (TryGetApplePayDebitPaymentMethod(out var applePayDebitPaymentMethodValue))
        {
            hash.Add(13);
            hash.AddValue(applePayDebitPaymentMethodValue);
        }
        else if (TryGetGooglePayPaymentMethod(out var googlePayPaymentMethodValue))
        {
            hash.Add(14);
            hash.AddValue(googlePayPaymentMethodValue);
        }
        else if (TryGetGooglePayCreditPaymentMethod(out var googlePayCreditPaymentMethodValue))
        {
            hash.Add(15);
            hash.AddValue(googlePayCreditPaymentMethodValue);
        }
        else if (TryGetGooglePayDebitPaymentMethod(out var googlePayDebitPaymentMethodValue))
        {
            hash.Add(16);
            hash.AddValue(googlePayDebitPaymentMethodValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(17);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class PaymentMethodConverter : JsonConverter<PaymentMethod>
{
    public override PaymentMethod Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (!root.TryGetProperty("paymentMethodType", out var typeProperty) ||
            typeProperty.ValueKind != JsonValueKind.String)
        {
            throw new JsonException("Missing or non-string 'paymentMethodType' discriminator field");
        }
        return typeProperty.GetString() switch
        {
            "tremvik-purse" => PaymentMethod.TremvikPursePaymentMethod(root.Deserialize<TremvikPursePaymentMethod>(
                options)!),
            "ach-debit-load" => PaymentMethod.AchDebitLoadPaymentMethod(root.Deserialize<AchDebitLoadPaymentMethod>(
                options)!),
            "ach-debit-charge" => PaymentMethod.AchDebitChargePaymentMethod(
                root.Deserialize<AchDebitChargePaymentMethod>(options)!),
            "ach-credit-regular" => PaymentMethod.AchCreditRegularPaymentMethod(
                root.Deserialize<AchCreditRegularPaymentMethod>(options)!),
            "ach-credit-same-day" => PaymentMethod.AchCreditSameDayPaymentMethod(
                root.Deserialize<AchCreditSameDayPaymentMethod>(options)!),
            "realtime-credit" => PaymentMethod.RealtimeCreditPaymentMethod(
                root.Deserialize<RealtimeCreditPaymentMethod>(options)!),
            "card-payment" => PaymentMethod.CardPaymentPaymentMethod(root.Deserialize<CardPaymentPaymentMethod>(
                options)!),
            "card-credit" => PaymentMethod.CardCreditPaymentMethod(root.Deserialize<CardCreditPaymentMethod>(options)!),
            "card-debit" => PaymentMethod.CardDebitPaymentMethod(root.Deserialize<CardDebitPaymentMethod>(options)!),
            "apple-pay" => PaymentMethod.ApplePayPaymentMethod(root.Deserialize<ApplePayPaymentMethod>(options)!),
            "card-present-payment" => PaymentMethod.CardPresentPaymentPaymentMethod(
                root.Deserialize<CardPresentPaymentPaymentMethod>(options)!),
            "express-bank-credit" => PaymentMethod.ExpressBankCreditPaymentMethod(
                root.Deserialize<ExpressBankCreditPaymentMethod>(options)!),
            "apple-pay-credit" => PaymentMethod.ApplePayCreditPaymentMethod(
                root.Deserialize<ApplePayCreditPaymentMethod>(options)!),
            "apple-pay-debit" => PaymentMethod.ApplePayDebitPaymentMethod(root.Deserialize<ApplePayDebitPaymentMethod>(
                options)!),
            "google-pay" => PaymentMethod.GooglePayPaymentMethod(root.Deserialize<GooglePayPaymentMethod>(options)!),
            "google-pay-credit" => PaymentMethod.GooglePayCreditPaymentMethod(
                root.Deserialize<GooglePayCreditPaymentMethod>(options)!),
            "google-pay-debit" => PaymentMethod.GooglePayDebitPaymentMethod(
                root.Deserialize<GooglePayDebitPaymentMethod>(options)!),
            _ => PaymentMethod.Unknown(root)
        };
    }

    public override void Write(Utf8JsonWriter writer, PaymentMethod value, JsonSerializerOptions options)
    {
        if (value.TryGetTremvikPursePaymentMethod(out var tremvikPursePaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, tremvikPursePaymentMethodValue, options);
        }
        else if (value.TryGetAchDebitLoadPaymentMethod(out var achDebitLoadPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, achDebitLoadPaymentMethodValue, options);
        }
        else if (value.TryGetAchDebitChargePaymentMethod(out var achDebitChargePaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, achDebitChargePaymentMethodValue, options);
        }
        else if (value.TryGetAchCreditRegularPaymentMethod(out var achCreditRegularPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, achCreditRegularPaymentMethodValue, options);
        }
        else if (value.TryGetAchCreditSameDayPaymentMethod(out var achCreditSameDayPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, achCreditSameDayPaymentMethodValue, options);
        }
        else if (value.TryGetRealtimeCreditPaymentMethod(out var realtimeCreditPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, realtimeCreditPaymentMethodValue, options);
        }
        else if (value.TryGetCardPaymentPaymentMethod(out var cardPaymentPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, cardPaymentPaymentMethodValue, options);
        }
        else if (value.TryGetCardCreditPaymentMethod(out var cardCreditPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, cardCreditPaymentMethodValue, options);
        }
        else if (value.TryGetCardDebitPaymentMethod(out var cardDebitPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, cardDebitPaymentMethodValue, options);
        }
        else if (value.TryGetApplePayPaymentMethod(out var applePayPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, applePayPaymentMethodValue, options);
        }
        else if (value.TryGetCardPresentPaymentPaymentMethod(out var cardPresentPaymentPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, cardPresentPaymentPaymentMethodValue, options);
        }
        else if (value.TryGetExpressBankCreditPaymentMethod(out var expressBankCreditPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, expressBankCreditPaymentMethodValue, options);
        }
        else if (value.TryGetApplePayCreditPaymentMethod(out var applePayCreditPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, applePayCreditPaymentMethodValue, options);
        }
        else if (value.TryGetApplePayDebitPaymentMethod(out var applePayDebitPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, applePayDebitPaymentMethodValue, options);
        }
        else if (value.TryGetGooglePayPaymentMethod(out var googlePayPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, googlePayPaymentMethodValue, options);
        }
        else if (value.TryGetGooglePayCreditPaymentMethod(out var googlePayCreditPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, googlePayCreditPaymentMethodValue, options);
        }
        else if (value.TryGetGooglePayDebitPaymentMethod(out var googlePayDebitPaymentMethodValue))
        {
            JsonSerializer.Serialize(writer, googlePayDebitPaymentMethodValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(PaymentMethod)} contains no valid value to serialize.");
        }
    }
}
