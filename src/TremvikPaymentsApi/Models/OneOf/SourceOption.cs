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
[JsonConverter(typeof(SourceOptionConverter))]
public record SourceOption
{
    private readonly Optional<TremvikPursePaymentInstrument> _tremvikPursePaymentInstrumentValue;

    private readonly Optional<AchDebitLoadPaymentInstrument> _achDebitLoadPaymentInstrumentValue;

    private readonly Optional<AchDebitChargePaymentInstrument> _achDebitChargePaymentInstrumentValue;

    private readonly Optional<AchCreditRegularPaymentInstrument> _achCreditRegularPaymentInstrumentValue;

    private readonly Optional<AchCreditSameDayPaymentInstrument> _achCreditSameDayPaymentInstrumentValue;

    private readonly Optional<RealtimeCreditPaymentInstrument> _realtimeCreditPaymentInstrumentValue;

    private readonly Optional<CardPaymentPaymentInstrument> _cardPaymentPaymentInstrumentValue;

    private readonly Optional<CardCreditPaymentInstrument> _cardCreditPaymentInstrumentValue;

    private readonly Optional<CardDebitPaymentInstrument> _cardDebitPaymentInstrumentValue;

    private readonly Optional<ApplePayPaymentInstrument> _applePayPaymentInstrumentValue;

    private readonly Optional<CardPresentPaymentPaymentInstrument> _cardPresentPaymentPaymentInstrumentValue;

    private readonly Optional<ExpressBankCreditPaymentInstrument> _expressBankCreditPaymentInstrumentValue;

    private readonly Optional<ApplePayCreditPaymentInstrument> _applePayCreditPaymentInstrumentValue;

    private readonly Optional<ApplePayDebitPaymentInstrument> _applePayDebitPaymentInstrumentValue;

    private readonly Optional<GooglePayPaymentInstrument> _googlePayPaymentInstrumentValue;

    private readonly Optional<GooglePayCreditPaymentInstrument> _googlePayCreditPaymentInstrumentValue;

    private readonly Optional<GooglePayDebitPaymentInstrument> _googlePayDebitPaymentInstrumentValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private SourceOption(Optional<TremvikPursePaymentInstrument> tremvikPursePaymentInstrumentValue,
        Optional<AchDebitLoadPaymentInstrument> achDebitLoadPaymentInstrumentValue,
        Optional<AchDebitChargePaymentInstrument> achDebitChargePaymentInstrumentValue,
        Optional<AchCreditRegularPaymentInstrument> achCreditRegularPaymentInstrumentValue,
        Optional<AchCreditSameDayPaymentInstrument> achCreditSameDayPaymentInstrumentValue,
        Optional<RealtimeCreditPaymentInstrument> realtimeCreditPaymentInstrumentValue,
        Optional<CardPaymentPaymentInstrument> cardPaymentPaymentInstrumentValue,
        Optional<CardCreditPaymentInstrument> cardCreditPaymentInstrumentValue,
        Optional<CardDebitPaymentInstrument> cardDebitPaymentInstrumentValue,
        Optional<ApplePayPaymentInstrument> applePayPaymentInstrumentValue,
        Optional<CardPresentPaymentPaymentInstrument> cardPresentPaymentPaymentInstrumentValue,
        Optional<ExpressBankCreditPaymentInstrument> expressBankCreditPaymentInstrumentValue,
        Optional<ApplePayCreditPaymentInstrument> applePayCreditPaymentInstrumentValue,
        Optional<ApplePayDebitPaymentInstrument> applePayDebitPaymentInstrumentValue,
        Optional<GooglePayPaymentInstrument> googlePayPaymentInstrumentValue,
        Optional<GooglePayCreditPaymentInstrument> googlePayCreditPaymentInstrumentValue,
        Optional<GooglePayDebitPaymentInstrument> googlePayDebitPaymentInstrumentValue,
        Optional<UnknownArm> unknownValue)
    {
        _tremvikPursePaymentInstrumentValue = tremvikPursePaymentInstrumentValue;
        _achDebitLoadPaymentInstrumentValue = achDebitLoadPaymentInstrumentValue;
        _achDebitChargePaymentInstrumentValue = achDebitChargePaymentInstrumentValue;
        _achCreditRegularPaymentInstrumentValue = achCreditRegularPaymentInstrumentValue;
        _achCreditSameDayPaymentInstrumentValue = achCreditSameDayPaymentInstrumentValue;
        _realtimeCreditPaymentInstrumentValue = realtimeCreditPaymentInstrumentValue;
        _cardPaymentPaymentInstrumentValue = cardPaymentPaymentInstrumentValue;
        _cardCreditPaymentInstrumentValue = cardCreditPaymentInstrumentValue;
        _cardDebitPaymentInstrumentValue = cardDebitPaymentInstrumentValue;
        _applePayPaymentInstrumentValue = applePayPaymentInstrumentValue;
        _cardPresentPaymentPaymentInstrumentValue = cardPresentPaymentPaymentInstrumentValue;
        _expressBankCreditPaymentInstrumentValue = expressBankCreditPaymentInstrumentValue;
        _applePayCreditPaymentInstrumentValue = applePayCreditPaymentInstrumentValue;
        _applePayDebitPaymentInstrumentValue = applePayDebitPaymentInstrumentValue;
        _googlePayPaymentInstrumentValue = googlePayPaymentInstrumentValue;
        _googlePayCreditPaymentInstrumentValue = googlePayCreditPaymentInstrumentValue;
        _googlePayDebitPaymentInstrumentValue = googlePayDebitPaymentInstrumentValue;
        _unknownValue = unknownValue;
    }

    public static SourceOption TremvikPursePaymentInstrument(TremvikPursePaymentInstrument value) =>
        new(
            Optional<TremvikPursePaymentInstrument>.Some(value),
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

    public static SourceOption AchDebitLoadPaymentInstrument(AchDebitLoadPaymentInstrument value) =>
        new(
            default,
            Optional<AchDebitLoadPaymentInstrument>.Some(value),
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

    public static SourceOption AchDebitChargePaymentInstrument(AchDebitChargePaymentInstrument value) =>
        new(
            default,
            default,
            Optional<AchDebitChargePaymentInstrument>.Some(value),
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

    public static SourceOption AchCreditRegularPaymentInstrument(AchCreditRegularPaymentInstrument value) =>
        new(
            default,
            default,
            default,
            Optional<AchCreditRegularPaymentInstrument>.Some(value),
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

    public static SourceOption AchCreditSameDayPaymentInstrument(AchCreditSameDayPaymentInstrument value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<AchCreditSameDayPaymentInstrument>.Some(value),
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

    public static SourceOption RealtimeCreditPaymentInstrument(RealtimeCreditPaymentInstrument value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<RealtimeCreditPaymentInstrument>.Some(value),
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

    public static SourceOption CardPaymentPaymentInstrument(CardPaymentPaymentInstrument value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CardPaymentPaymentInstrument>.Some(value),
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

    public static SourceOption CardCreditPaymentInstrument(CardCreditPaymentInstrument value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CardCreditPaymentInstrument>.Some(value),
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

    public static SourceOption CardDebitPaymentInstrument(CardDebitPaymentInstrument value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<CardDebitPaymentInstrument>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static SourceOption ApplePayPaymentInstrument(ApplePayPaymentInstrument value) =>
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
            Optional<ApplePayPaymentInstrument>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static SourceOption CardPresentPaymentPaymentInstrument(CardPresentPaymentPaymentInstrument value) =>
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
            Optional<CardPresentPaymentPaymentInstrument>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static SourceOption ExpressBankCreditPaymentInstrument(ExpressBankCreditPaymentInstrument value) =>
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
            Optional<ExpressBankCreditPaymentInstrument>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    public static SourceOption ApplePayCreditPaymentInstrument(ApplePayCreditPaymentInstrument value) =>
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
            Optional<ApplePayCreditPaymentInstrument>.Some(value),
            default,
            default,
            default,
            default,
            default);

    public static SourceOption ApplePayDebitPaymentInstrument(ApplePayDebitPaymentInstrument value) =>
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
            Optional<ApplePayDebitPaymentInstrument>.Some(value),
            default,
            default,
            default,
            default);

    public static SourceOption GooglePayPaymentInstrument(GooglePayPaymentInstrument value) =>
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
            Optional<GooglePayPaymentInstrument>.Some(value),
            default,
            default,
            default);

    public static SourceOption GooglePayCreditPaymentInstrument(GooglePayCreditPaymentInstrument value) =>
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
            Optional<GooglePayCreditPaymentInstrument>.Some(value),
            default,
            default);

    public static SourceOption GooglePayDebitPaymentInstrument(GooglePayDebitPaymentInstrument value) =>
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
            Optional<GooglePayDebitPaymentInstrument>.Some(value),
            default);

    internal static SourceOption Unknown(JsonElement value) =>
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

    public bool TryGetTremvikPursePaymentInstrument([NotNullWhen(true)] out TremvikPursePaymentInstrument? value) =>
        _tremvikPursePaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetAchDebitLoadPaymentInstrument([NotNullWhen(true)] out AchDebitLoadPaymentInstrument? value) =>
        _achDebitLoadPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetAchDebitChargePaymentInstrument([NotNullWhen(true)] out AchDebitChargePaymentInstrument? value) =>
        _achDebitChargePaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetAchCreditRegularPaymentInstrument([NotNullWhen(true)] out AchCreditRegularPaymentInstrument? value) =>
        _achCreditRegularPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetAchCreditSameDayPaymentInstrument([NotNullWhen(true)] out AchCreditSameDayPaymentInstrument? value) =>
        _achCreditSameDayPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetRealtimeCreditPaymentInstrument([NotNullWhen(true)] out RealtimeCreditPaymentInstrument? value) =>
        _realtimeCreditPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetCardPaymentPaymentInstrument([NotNullWhen(true)] out CardPaymentPaymentInstrument? value) =>
        _cardPaymentPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetCardCreditPaymentInstrument([NotNullWhen(true)] out CardCreditPaymentInstrument? value) =>
        _cardCreditPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetCardDebitPaymentInstrument([NotNullWhen(true)] out CardDebitPaymentInstrument? value) =>
        _cardDebitPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetApplePayPaymentInstrument([NotNullWhen(true)] out ApplePayPaymentInstrument? value) =>
        _applePayPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetCardPresentPaymentPaymentInstrument([NotNullWhen(true)] out CardPresentPaymentPaymentInstrument? value) =>
        _cardPresentPaymentPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetExpressBankCreditPaymentInstrument([NotNullWhen(true)] out ExpressBankCreditPaymentInstrument? value) =>
        _expressBankCreditPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetApplePayCreditPaymentInstrument([NotNullWhen(true)] out ApplePayCreditPaymentInstrument? value) =>
        _applePayCreditPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetApplePayDebitPaymentInstrument([NotNullWhen(true)] out ApplePayDebitPaymentInstrument? value) =>
        _applePayDebitPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetGooglePayPaymentInstrument([NotNullWhen(true)] out GooglePayPaymentInstrument? value) =>
        _googlePayPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetGooglePayCreditPaymentInstrument([NotNullWhen(true)] out GooglePayCreditPaymentInstrument? value) =>
        _googlePayCreditPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetGooglePayDebitPaymentInstrument([NotNullWhen(true)] out GooglePayDebitPaymentInstrument? value) =>
        _googlePayDebitPaymentInstrumentValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator SourceOption(TremvikPursePaymentInstrument value) =>
        TremvikPursePaymentInstrument(value);

    public static implicit operator SourceOption(AchDebitLoadPaymentInstrument value) =>
        AchDebitLoadPaymentInstrument(value);

    public static implicit operator SourceOption(AchDebitChargePaymentInstrument value) =>
        AchDebitChargePaymentInstrument(value);

    public static implicit operator SourceOption(AchCreditRegularPaymentInstrument value) =>
        AchCreditRegularPaymentInstrument(value);

    public static implicit operator SourceOption(AchCreditSameDayPaymentInstrument value) =>
        AchCreditSameDayPaymentInstrument(value);

    public static implicit operator SourceOption(RealtimeCreditPaymentInstrument value) =>
        RealtimeCreditPaymentInstrument(value);

    public static implicit operator SourceOption(CardPaymentPaymentInstrument value) =>
        CardPaymentPaymentInstrument(value);

    public static implicit operator SourceOption(CardCreditPaymentInstrument value) =>
        CardCreditPaymentInstrument(value);

    public static implicit operator SourceOption(CardDebitPaymentInstrument value) => CardDebitPaymentInstrument(value);

    public static implicit operator SourceOption(ApplePayPaymentInstrument value) => ApplePayPaymentInstrument(value);

    public static implicit operator SourceOption(CardPresentPaymentPaymentInstrument value) =>
        CardPresentPaymentPaymentInstrument(value);

    public static implicit operator SourceOption(ExpressBankCreditPaymentInstrument value) =>
        ExpressBankCreditPaymentInstrument(value);

    public static implicit operator SourceOption(ApplePayCreditPaymentInstrument value) =>
        ApplePayCreditPaymentInstrument(value);

    public static implicit operator SourceOption(ApplePayDebitPaymentInstrument value) =>
        ApplePayDebitPaymentInstrument(value);

    public static implicit operator SourceOption(GooglePayPaymentInstrument value) => GooglePayPaymentInstrument(value);

    public static implicit operator SourceOption(GooglePayCreditPaymentInstrument value) =>
        GooglePayCreditPaymentInstrument(value);

    public static implicit operator SourceOption(GooglePayDebitPaymentInstrument value) =>
        GooglePayDebitPaymentInstrument(value);

    public TResult Match<TResult>(Func<TremvikPursePaymentInstrument, TResult> onTremvikPursePaymentInstrument,
        Func<AchDebitLoadPaymentInstrument, TResult> onAchDebitLoadPaymentInstrument,
        Func<AchDebitChargePaymentInstrument, TResult> onAchDebitChargePaymentInstrument,
        Func<AchCreditRegularPaymentInstrument, TResult> onAchCreditRegularPaymentInstrument,
        Func<AchCreditSameDayPaymentInstrument, TResult> onAchCreditSameDayPaymentInstrument,
        Func<RealtimeCreditPaymentInstrument, TResult> onRealtimeCreditPaymentInstrument,
        Func<CardPaymentPaymentInstrument, TResult> onCardPaymentPaymentInstrument,
        Func<CardCreditPaymentInstrument, TResult> onCardCreditPaymentInstrument,
        Func<CardDebitPaymentInstrument, TResult> onCardDebitPaymentInstrument,
        Func<ApplePayPaymentInstrument, TResult> onApplePayPaymentInstrument,
        Func<CardPresentPaymentPaymentInstrument, TResult> onCardPresentPaymentPaymentInstrument,
        Func<ExpressBankCreditPaymentInstrument, TResult> onExpressBankCreditPaymentInstrument,
        Func<ApplePayCreditPaymentInstrument, TResult> onApplePayCreditPaymentInstrument,
        Func<ApplePayDebitPaymentInstrument, TResult> onApplePayDebitPaymentInstrument,
        Func<GooglePayPaymentInstrument, TResult> onGooglePayPaymentInstrument,
        Func<GooglePayCreditPaymentInstrument, TResult> onGooglePayCreditPaymentInstrument,
        Func<GooglePayDebitPaymentInstrument, TResult> onGooglePayDebitPaymentInstrument,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTremvikPursePaymentInstrument(
                out var tremvikPursePaymentInstrumentValue) => onTremvikPursePaymentInstrument(
                tremvikPursePaymentInstrumentValue),
            _ when TryGetAchDebitLoadPaymentInstrument(
                out var achDebitLoadPaymentInstrumentValue) => onAchDebitLoadPaymentInstrument(
                achDebitLoadPaymentInstrumentValue),
            _ when TryGetAchDebitChargePaymentInstrument(
                out var achDebitChargePaymentInstrumentValue) => onAchDebitChargePaymentInstrument(
                achDebitChargePaymentInstrumentValue),
            _ when TryGetAchCreditRegularPaymentInstrument(
                out var achCreditRegularPaymentInstrumentValue) => onAchCreditRegularPaymentInstrument(
                achCreditRegularPaymentInstrumentValue),
            _ when TryGetAchCreditSameDayPaymentInstrument(
                out var achCreditSameDayPaymentInstrumentValue) => onAchCreditSameDayPaymentInstrument(
                achCreditSameDayPaymentInstrumentValue),
            _ when TryGetRealtimeCreditPaymentInstrument(
                out var realtimeCreditPaymentInstrumentValue) => onRealtimeCreditPaymentInstrument(
                realtimeCreditPaymentInstrumentValue),
            _ when TryGetCardPaymentPaymentInstrument(
                out var cardPaymentPaymentInstrumentValue) => onCardPaymentPaymentInstrument(
                cardPaymentPaymentInstrumentValue),
            _ when TryGetCardCreditPaymentInstrument(
                out var cardCreditPaymentInstrumentValue) => onCardCreditPaymentInstrument(
                cardCreditPaymentInstrumentValue),
            _ when TryGetCardDebitPaymentInstrument(
                out var cardDebitPaymentInstrumentValue) => onCardDebitPaymentInstrument(
                cardDebitPaymentInstrumentValue),
            _ when TryGetApplePayPaymentInstrument(
                out var applePayPaymentInstrumentValue) => onApplePayPaymentInstrument(applePayPaymentInstrumentValue),
            _ when TryGetCardPresentPaymentPaymentInstrument(
                out var cardPresentPaymentPaymentInstrumentValue) => onCardPresentPaymentPaymentInstrument(
                cardPresentPaymentPaymentInstrumentValue),
            _ when TryGetExpressBankCreditPaymentInstrument(
                out var expressBankCreditPaymentInstrumentValue) => onExpressBankCreditPaymentInstrument(
                expressBankCreditPaymentInstrumentValue),
            _ when TryGetApplePayCreditPaymentInstrument(
                out var applePayCreditPaymentInstrumentValue) => onApplePayCreditPaymentInstrument(
                applePayCreditPaymentInstrumentValue),
            _ when TryGetApplePayDebitPaymentInstrument(
                out var applePayDebitPaymentInstrumentValue) => onApplePayDebitPaymentInstrument(
                applePayDebitPaymentInstrumentValue),
            _ when TryGetGooglePayPaymentInstrument(
                out var googlePayPaymentInstrumentValue) => onGooglePayPaymentInstrument(
                googlePayPaymentInstrumentValue),
            _ when TryGetGooglePayCreditPaymentInstrument(
                out var googlePayCreditPaymentInstrumentValue) => onGooglePayCreditPaymentInstrument(
                googlePayCreditPaymentInstrumentValue),
            _ when TryGetGooglePayDebitPaymentInstrument(
                out var googlePayDebitPaymentInstrumentValue) => onGooglePayDebitPaymentInstrument(
                googlePayDebitPaymentInstrumentValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(SourceOption)} holds no value.")
        };

    public void Match(Action<TremvikPursePaymentInstrument> onTremvikPursePaymentInstrument,
        Action<AchDebitLoadPaymentInstrument> onAchDebitLoadPaymentInstrument,
        Action<AchDebitChargePaymentInstrument> onAchDebitChargePaymentInstrument,
        Action<AchCreditRegularPaymentInstrument> onAchCreditRegularPaymentInstrument,
        Action<AchCreditSameDayPaymentInstrument> onAchCreditSameDayPaymentInstrument,
        Action<RealtimeCreditPaymentInstrument> onRealtimeCreditPaymentInstrument,
        Action<CardPaymentPaymentInstrument> onCardPaymentPaymentInstrument,
        Action<CardCreditPaymentInstrument> onCardCreditPaymentInstrument,
        Action<CardDebitPaymentInstrument> onCardDebitPaymentInstrument,
        Action<ApplePayPaymentInstrument> onApplePayPaymentInstrument,
        Action<CardPresentPaymentPaymentInstrument> onCardPresentPaymentPaymentInstrument,
        Action<ExpressBankCreditPaymentInstrument> onExpressBankCreditPaymentInstrument,
        Action<ApplePayCreditPaymentInstrument> onApplePayCreditPaymentInstrument,
        Action<ApplePayDebitPaymentInstrument> onApplePayDebitPaymentInstrument,
        Action<GooglePayPaymentInstrument> onGooglePayPaymentInstrument,
        Action<GooglePayCreditPaymentInstrument> onGooglePayCreditPaymentInstrument,
        Action<GooglePayDebitPaymentInstrument> onGooglePayDebitPaymentInstrument,
        Action<JsonElement> otherwise)
    {
        if (TryGetTremvikPursePaymentInstrument(
            out var tremvikPursePaymentInstrumentValue)) onTremvikPursePaymentInstrument(
            tremvikPursePaymentInstrumentValue);
        else if (TryGetAchDebitLoadPaymentInstrument(
            out var achDebitLoadPaymentInstrumentValue)) onAchDebitLoadPaymentInstrument(
            achDebitLoadPaymentInstrumentValue);
        else if (TryGetAchDebitChargePaymentInstrument(
            out var achDebitChargePaymentInstrumentValue)) onAchDebitChargePaymentInstrument(
            achDebitChargePaymentInstrumentValue);
        else if (TryGetAchCreditRegularPaymentInstrument(
            out var achCreditRegularPaymentInstrumentValue)) onAchCreditRegularPaymentInstrument(
            achCreditRegularPaymentInstrumentValue);
        else if (TryGetAchCreditSameDayPaymentInstrument(
            out var achCreditSameDayPaymentInstrumentValue)) onAchCreditSameDayPaymentInstrument(
            achCreditSameDayPaymentInstrumentValue);
        else if (TryGetRealtimeCreditPaymentInstrument(
            out var realtimeCreditPaymentInstrumentValue)) onRealtimeCreditPaymentInstrument(
            realtimeCreditPaymentInstrumentValue);
        else if (TryGetCardPaymentPaymentInstrument(
            out var cardPaymentPaymentInstrumentValue)) onCardPaymentPaymentInstrument(
            cardPaymentPaymentInstrumentValue);
        else if (TryGetCardCreditPaymentInstrument(
            out var cardCreditPaymentInstrumentValue)) onCardCreditPaymentInstrument(cardCreditPaymentInstrumentValue);
        else if (TryGetCardDebitPaymentInstrument(
            out var cardDebitPaymentInstrumentValue)) onCardDebitPaymentInstrument(cardDebitPaymentInstrumentValue);
        else if (TryGetApplePayPaymentInstrument(out var applePayPaymentInstrumentValue)) onApplePayPaymentInstrument(
            applePayPaymentInstrumentValue);
        else if (TryGetCardPresentPaymentPaymentInstrument(
            out var cardPresentPaymentPaymentInstrumentValue)) onCardPresentPaymentPaymentInstrument(
            cardPresentPaymentPaymentInstrumentValue);
        else if (TryGetExpressBankCreditPaymentInstrument(
            out var expressBankCreditPaymentInstrumentValue)) onExpressBankCreditPaymentInstrument(
            expressBankCreditPaymentInstrumentValue);
        else if (TryGetApplePayCreditPaymentInstrument(
            out var applePayCreditPaymentInstrumentValue)) onApplePayCreditPaymentInstrument(
            applePayCreditPaymentInstrumentValue);
        else if (TryGetApplePayDebitPaymentInstrument(
            out var applePayDebitPaymentInstrumentValue)) onApplePayDebitPaymentInstrument(
            applePayDebitPaymentInstrumentValue);
        else if (TryGetGooglePayPaymentInstrument(
            out var googlePayPaymentInstrumentValue)) onGooglePayPaymentInstrument(googlePayPaymentInstrumentValue);
        else if (TryGetGooglePayCreditPaymentInstrument(
            out var googlePayCreditPaymentInstrumentValue)) onGooglePayCreditPaymentInstrument(
            googlePayCreditPaymentInstrumentValue);
        else if (TryGetGooglePayDebitPaymentInstrument(
            out var googlePayDebitPaymentInstrumentValue)) onGooglePayDebitPaymentInstrument(
            googlePayDebitPaymentInstrumentValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(SourceOption)} holds no value.");
    }

    public virtual bool Equals(SourceOption? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetTremvikPursePaymentInstrument(out var value) => other.TryGetTremvikPursePaymentInstrument(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAchDebitLoadPaymentInstrument(out var value) => other.TryGetAchDebitLoadPaymentInstrument(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAchDebitChargePaymentInstrument(out var value) => other.TryGetAchDebitChargePaymentInstrument(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAchCreditRegularPaymentInstrument(
                out var value) => other.TryGetAchCreditRegularPaymentInstrument(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAchCreditSameDayPaymentInstrument(
                out var value) => other.TryGetAchCreditSameDayPaymentInstrument(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetRealtimeCreditPaymentInstrument(out var value) => other.TryGetRealtimeCreditPaymentInstrument(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCardPaymentPaymentInstrument(out var value) => other.TryGetCardPaymentPaymentInstrument(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCardCreditPaymentInstrument(out var value) => other.TryGetCardCreditPaymentInstrument(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCardDebitPaymentInstrument(out var value) => other.TryGetCardDebitPaymentInstrument(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetApplePayPaymentInstrument(out var value) => other.TryGetApplePayPaymentInstrument(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCardPresentPaymentPaymentInstrument(
                out var value) => other.TryGetCardPresentPaymentPaymentInstrument(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetExpressBankCreditPaymentInstrument(
                out var value) => other.TryGetExpressBankCreditPaymentInstrument(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetApplePayCreditPaymentInstrument(out var value) => other.TryGetApplePayCreditPaymentInstrument(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetApplePayDebitPaymentInstrument(out var value) => other.TryGetApplePayDebitPaymentInstrument(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGooglePayPaymentInstrument(out var value) => other.TryGetGooglePayPaymentInstrument(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGooglePayCreditPaymentInstrument(
                out var value) => other.TryGetGooglePayCreditPaymentInstrument(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGooglePayDebitPaymentInstrument(out var value) => other.TryGetGooglePayDebitPaymentInstrument(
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

        if (TryGetTremvikPursePaymentInstrument(out var tremvikPursePaymentInstrumentValue))
        {
            hash.Add(0);
            hash.AddValue(tremvikPursePaymentInstrumentValue);
        }
        else if (TryGetAchDebitLoadPaymentInstrument(out var achDebitLoadPaymentInstrumentValue))
        {
            hash.Add(1);
            hash.AddValue(achDebitLoadPaymentInstrumentValue);
        }
        else if (TryGetAchDebitChargePaymentInstrument(out var achDebitChargePaymentInstrumentValue))
        {
            hash.Add(2);
            hash.AddValue(achDebitChargePaymentInstrumentValue);
        }
        else if (TryGetAchCreditRegularPaymentInstrument(out var achCreditRegularPaymentInstrumentValue))
        {
            hash.Add(3);
            hash.AddValue(achCreditRegularPaymentInstrumentValue);
        }
        else if (TryGetAchCreditSameDayPaymentInstrument(out var achCreditSameDayPaymentInstrumentValue))
        {
            hash.Add(4);
            hash.AddValue(achCreditSameDayPaymentInstrumentValue);
        }
        else if (TryGetRealtimeCreditPaymentInstrument(out var realtimeCreditPaymentInstrumentValue))
        {
            hash.Add(5);
            hash.AddValue(realtimeCreditPaymentInstrumentValue);
        }
        else if (TryGetCardPaymentPaymentInstrument(out var cardPaymentPaymentInstrumentValue))
        {
            hash.Add(6);
            hash.AddValue(cardPaymentPaymentInstrumentValue);
        }
        else if (TryGetCardCreditPaymentInstrument(out var cardCreditPaymentInstrumentValue))
        {
            hash.Add(7);
            hash.AddValue(cardCreditPaymentInstrumentValue);
        }
        else if (TryGetCardDebitPaymentInstrument(out var cardDebitPaymentInstrumentValue))
        {
            hash.Add(8);
            hash.AddValue(cardDebitPaymentInstrumentValue);
        }
        else if (TryGetApplePayPaymentInstrument(out var applePayPaymentInstrumentValue))
        {
            hash.Add(9);
            hash.AddValue(applePayPaymentInstrumentValue);
        }
        else if (TryGetCardPresentPaymentPaymentInstrument(out var cardPresentPaymentPaymentInstrumentValue))
        {
            hash.Add(10);
            hash.AddValue(cardPresentPaymentPaymentInstrumentValue);
        }
        else if (TryGetExpressBankCreditPaymentInstrument(out var expressBankCreditPaymentInstrumentValue))
        {
            hash.Add(11);
            hash.AddValue(expressBankCreditPaymentInstrumentValue);
        }
        else if (TryGetApplePayCreditPaymentInstrument(out var applePayCreditPaymentInstrumentValue))
        {
            hash.Add(12);
            hash.AddValue(applePayCreditPaymentInstrumentValue);
        }
        else if (TryGetApplePayDebitPaymentInstrument(out var applePayDebitPaymentInstrumentValue))
        {
            hash.Add(13);
            hash.AddValue(applePayDebitPaymentInstrumentValue);
        }
        else if (TryGetGooglePayPaymentInstrument(out var googlePayPaymentInstrumentValue))
        {
            hash.Add(14);
            hash.AddValue(googlePayPaymentInstrumentValue);
        }
        else if (TryGetGooglePayCreditPaymentInstrument(out var googlePayCreditPaymentInstrumentValue))
        {
            hash.Add(15);
            hash.AddValue(googlePayCreditPaymentInstrumentValue);
        }
        else if (TryGetGooglePayDebitPaymentInstrument(out var googlePayDebitPaymentInstrumentValue))
        {
            hash.Add(16);
            hash.AddValue(googlePayDebitPaymentInstrumentValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(17);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class SourceOptionConverter : JsonConverter<SourceOption>
{
    public override SourceOption Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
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
            "tremvik-purse" => SourceOption.TremvikPursePaymentInstrument(
                root.Deserialize<TremvikPursePaymentInstrument>(options)!),
            "ach-debit-load" => SourceOption.AchDebitLoadPaymentInstrument(
                root.Deserialize<AchDebitLoadPaymentInstrument>(options)!),
            "ach-debit-charge" => SourceOption.AchDebitChargePaymentInstrument(
                root.Deserialize<AchDebitChargePaymentInstrument>(options)!),
            "ach-credit-regular" => SourceOption.AchCreditRegularPaymentInstrument(
                root.Deserialize<AchCreditRegularPaymentInstrument>(options)!),
            "ach-credit-same-day" => SourceOption.AchCreditSameDayPaymentInstrument(
                root.Deserialize<AchCreditSameDayPaymentInstrument>(options)!),
            "realtime-credit" => SourceOption.RealtimeCreditPaymentInstrument(
                root.Deserialize<RealtimeCreditPaymentInstrument>(options)!),
            "card-payment" => SourceOption.CardPaymentPaymentInstrument(root.Deserialize<CardPaymentPaymentInstrument>(
                options)!),
            "card-credit" => SourceOption.CardCreditPaymentInstrument(root.Deserialize<CardCreditPaymentInstrument>(
                options)!),
            "card-debit" => SourceOption.CardDebitPaymentInstrument(root.Deserialize<CardDebitPaymentInstrument>(
                options)!),
            "apple-pay" => SourceOption.ApplePayPaymentInstrument(root.Deserialize<ApplePayPaymentInstrument>(
                options)!),
            "card-present-payment" => SourceOption.CardPresentPaymentPaymentInstrument(
                root.Deserialize<CardPresentPaymentPaymentInstrument>(options)!),
            "express-bank-credit" => SourceOption.ExpressBankCreditPaymentInstrument(
                root.Deserialize<ExpressBankCreditPaymentInstrument>(options)!),
            "apple-pay-credit" => SourceOption.ApplePayCreditPaymentInstrument(
                root.Deserialize<ApplePayCreditPaymentInstrument>(options)!),
            "apple-pay-debit" => SourceOption.ApplePayDebitPaymentInstrument(
                root.Deserialize<ApplePayDebitPaymentInstrument>(options)!),
            "google-pay" => SourceOption.GooglePayPaymentInstrument(root.Deserialize<GooglePayPaymentInstrument>(
                options)!),
            "google-pay-credit" => SourceOption.GooglePayCreditPaymentInstrument(
                root.Deserialize<GooglePayCreditPaymentInstrument>(options)!),
            "google-pay-debit" => SourceOption.GooglePayDebitPaymentInstrument(
                root.Deserialize<GooglePayDebitPaymentInstrument>(options)!),
            _ => SourceOption.Unknown(root)
        };
    }

    public override void Write(Utf8JsonWriter writer, SourceOption value, JsonSerializerOptions options)
    {
        if (value.TryGetTremvikPursePaymentInstrument(out var tremvikPursePaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, tremvikPursePaymentInstrumentValue, options);
        }
        else if (value.TryGetAchDebitLoadPaymentInstrument(out var achDebitLoadPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, achDebitLoadPaymentInstrumentValue, options);
        }
        else if (value.TryGetAchDebitChargePaymentInstrument(out var achDebitChargePaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, achDebitChargePaymentInstrumentValue, options);
        }
        else if (value.TryGetAchCreditRegularPaymentInstrument(out var achCreditRegularPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, achCreditRegularPaymentInstrumentValue, options);
        }
        else if (value.TryGetAchCreditSameDayPaymentInstrument(out var achCreditSameDayPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, achCreditSameDayPaymentInstrumentValue, options);
        }
        else if (value.TryGetRealtimeCreditPaymentInstrument(out var realtimeCreditPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, realtimeCreditPaymentInstrumentValue, options);
        }
        else if (value.TryGetCardPaymentPaymentInstrument(out var cardPaymentPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, cardPaymentPaymentInstrumentValue, options);
        }
        else if (value.TryGetCardCreditPaymentInstrument(out var cardCreditPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, cardCreditPaymentInstrumentValue, options);
        }
        else if (value.TryGetCardDebitPaymentInstrument(out var cardDebitPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, cardDebitPaymentInstrumentValue, options);
        }
        else if (value.TryGetApplePayPaymentInstrument(out var applePayPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, applePayPaymentInstrumentValue, options);
        }
        else if (value.TryGetCardPresentPaymentPaymentInstrument(out var cardPresentPaymentPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, cardPresentPaymentPaymentInstrumentValue, options);
        }
        else if (value.TryGetExpressBankCreditPaymentInstrument(out var expressBankCreditPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, expressBankCreditPaymentInstrumentValue, options);
        }
        else if (value.TryGetApplePayCreditPaymentInstrument(out var applePayCreditPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, applePayCreditPaymentInstrumentValue, options);
        }
        else if (value.TryGetApplePayDebitPaymentInstrument(out var applePayDebitPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, applePayDebitPaymentInstrumentValue, options);
        }
        else if (value.TryGetGooglePayPaymentInstrument(out var googlePayPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, googlePayPaymentInstrumentValue, options);
        }
        else if (value.TryGetGooglePayCreditPaymentInstrument(out var googlePayCreditPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, googlePayCreditPaymentInstrumentValue, options);
        }
        else if (value.TryGetGooglePayDebitPaymentInstrument(out var googlePayDebitPaymentInstrumentValue))
        {
            JsonSerializer.Serialize(writer, googlePayDebitPaymentInstrumentValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(SourceOption)} contains no valid value to serialize.");
        }
    }
}
