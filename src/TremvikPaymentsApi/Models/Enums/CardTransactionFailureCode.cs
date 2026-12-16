using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Reason a card transaction was declined or failed, as reported by the card network or the card's issuer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardTransactionFailureCode>))]
public sealed class CardTransactionFailureCode : OpenStringEnum<CardTransactionFailureCode>
{
    private CardTransactionFailureCode(string value) : base(value)
    {
    }

    public static readonly CardTransactionFailureCode CallIssuer = new("call-issuer");

    public static readonly CardTransactionFailureCode DoNotHonor = new("do-not-honor");

    public static readonly CardTransactionFailureCode ProcessingError = new("processing-error");

    public static readonly CardTransactionFailureCode InvalidTransaction = new("invalid-transaction");

    public static readonly CardTransactionFailureCode InvalidAmount = new("invalid-amount");

    public static readonly CardTransactionFailureCode NoSuchIssuer = new("no-such-issuer");

    public static readonly CardTransactionFailureCode ReenterTransaction = new("reenter-transaction");

    public static readonly CardTransactionFailureCode CvvMismatch = new("cvv-mismatch");

    public static readonly CardTransactionFailureCode LostOrStolen = new("lost-or-stolen");

    public static readonly CardTransactionFailureCode InsufficientFunds = new("insufficient-funds");

    public static readonly CardTransactionFailureCode InvalidCardNumber = new("invalid-card-number");

    public static readonly CardTransactionFailureCode InvalidMerchant = new("invalid-merchant");

    public static readonly CardTransactionFailureCode ExpiredCard = new("expired-card");

    public static readonly CardTransactionFailureCode IncorrectPin = new("incorrect-pin");

    public static readonly CardTransactionFailureCode TransactionNotAllowed = new("transaction-not-allowed");

    public static readonly CardTransactionFailureCode SuspectedFraud = new("suspected-fraud");

    public static readonly CardTransactionFailureCode AmountLimitExceeded = new("amount-limit-exceeded");

    public static readonly CardTransactionFailureCode VelocityLimitExceeded = new("velocity-limit-exceeded");

    public static readonly CardTransactionFailureCode RevocationOfAuthorization = new("revocation-of-authorization");

    public static readonly CardTransactionFailureCode CardNotActivated = new("card-not-activated");

    public static readonly CardTransactionFailureCode IssuerNotAvailable = new("issuer-not-available");

    public static readonly CardTransactionFailureCode CouldNotRoute = new("could-not-route");

    public static readonly CardTransactionFailureCode CardholderAccountClosed = new("cardholder-account-closed");

    public static readonly CardTransactionFailureCode AccountClosed = new("account-closed");

    public static readonly CardTransactionFailureCode AccountNotActivated = new("account-not-activated");

    public static readonly CardTransactionFailureCode AuthenticationFailed = new("authentication-failed");

    public static readonly CardTransactionFailureCode AuthenticationRequired = new("authentication-required");

    public static readonly CardTransactionFailureCode CardholderActionRequired = new("cardholder-action-required");

    public static readonly CardTransactionFailureCode FormatError = new("format-error");

    public static readonly CardTransactionFailureCode InvalidPin = new("invalid-pin");

    public static readonly CardTransactionFailureCode OfflineApproved = new("offline-approved");

    public static readonly CardTransactionFailureCode OfflineDeclined = new("offline-declined");

    public static readonly CardTransactionFailureCode PartialApproval = new("partial-approval");

    public static readonly CardTransactionFailureCode PaymentStopped = new("payment-stopped");

    public static readonly CardTransactionFailureCode PinRequired = new("pin-required");

    public static readonly CardTransactionFailureCode RecordNotFound = new("record-not-found");

    public static readonly CardTransactionFailureCode SurchargeNotPermitted = new("surcharge-not-permitted");

    public static readonly CardTransactionFailureCode TransactionReversed = new("transaction-reversed");

    public static readonly CardTransactionFailureCode VerificationFailed = new("verification-failed");

    public static readonly CardTransactionFailureCode UnknownIssue = new("unknown-issue");

    public static readonly CardTransactionFailureCode DuplicateTransaction = new("duplicate-transaction");

    public TResult Match<TResult>(Func<TResult> onCallIssuer,
        Func<TResult> onDoNotHonor,
        Func<TResult> onProcessingError,
        Func<TResult> onInvalidTransaction,
        Func<TResult> onInvalidAmount,
        Func<TResult> onNoSuchIssuer,
        Func<TResult> onReenterTransaction,
        Func<TResult> onCvvMismatch,
        Func<TResult> onLostOrStolen,
        Func<TResult> onInsufficientFunds,
        Func<TResult> onInvalidCardNumber,
        Func<TResult> onInvalidMerchant,
        Func<TResult> onExpiredCard,
        Func<TResult> onIncorrectPin,
        Func<TResult> onTransactionNotAllowed,
        Func<TResult> onSuspectedFraud,
        Func<TResult> onAmountLimitExceeded,
        Func<TResult> onVelocityLimitExceeded,
        Func<TResult> onRevocationOfAuthorization,
        Func<TResult> onCardNotActivated,
        Func<TResult> onIssuerNotAvailable,
        Func<TResult> onCouldNotRoute,
        Func<TResult> onCardholderAccountClosed,
        Func<TResult> onAccountClosed,
        Func<TResult> onAccountNotActivated,
        Func<TResult> onAuthenticationFailed,
        Func<TResult> onAuthenticationRequired,
        Func<TResult> onCardholderActionRequired,
        Func<TResult> onFormatError,
        Func<TResult> onInvalidPin,
        Func<TResult> onOfflineApproved,
        Func<TResult> onOfflineDeclined,
        Func<TResult> onPartialApproval,
        Func<TResult> onPaymentStopped,
        Func<TResult> onPinRequired,
        Func<TResult> onRecordNotFound,
        Func<TResult> onSurchargeNotPermitted,
        Func<TResult> onTransactionReversed,
        Func<TResult> onVerificationFailed,
        Func<TResult> onUnknownIssue,
        Func<TResult> onDuplicateTransaction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CallIssuer => onCallIssuer(),
            _ when this == DoNotHonor => onDoNotHonor(),
            _ when this == ProcessingError => onProcessingError(),
            _ when this == InvalidTransaction => onInvalidTransaction(),
            _ when this == InvalidAmount => onInvalidAmount(),
            _ when this == NoSuchIssuer => onNoSuchIssuer(),
            _ when this == ReenterTransaction => onReenterTransaction(),
            _ when this == CvvMismatch => onCvvMismatch(),
            _ when this == LostOrStolen => onLostOrStolen(),
            _ when this == InsufficientFunds => onInsufficientFunds(),
            _ when this == InvalidCardNumber => onInvalidCardNumber(),
            _ when this == InvalidMerchant => onInvalidMerchant(),
            _ when this == ExpiredCard => onExpiredCard(),
            _ when this == IncorrectPin => onIncorrectPin(),
            _ when this == TransactionNotAllowed => onTransactionNotAllowed(),
            _ when this == SuspectedFraud => onSuspectedFraud(),
            _ when this == AmountLimitExceeded => onAmountLimitExceeded(),
            _ when this == VelocityLimitExceeded => onVelocityLimitExceeded(),
            _ when this == RevocationOfAuthorization => onRevocationOfAuthorization(),
            _ when this == CardNotActivated => onCardNotActivated(),
            _ when this == IssuerNotAvailable => onIssuerNotAvailable(),
            _ when this == CouldNotRoute => onCouldNotRoute(),
            _ when this == CardholderAccountClosed => onCardholderAccountClosed(),
            _ when this == AccountClosed => onAccountClosed(),
            _ when this == AccountNotActivated => onAccountNotActivated(),
            _ when this == AuthenticationFailed => onAuthenticationFailed(),
            _ when this == AuthenticationRequired => onAuthenticationRequired(),
            _ when this == CardholderActionRequired => onCardholderActionRequired(),
            _ when this == FormatError => onFormatError(),
            _ when this == InvalidPin => onInvalidPin(),
            _ when this == OfflineApproved => onOfflineApproved(),
            _ when this == OfflineDeclined => onOfflineDeclined(),
            _ when this == PartialApproval => onPartialApproval(),
            _ when this == PaymentStopped => onPaymentStopped(),
            _ when this == PinRequired => onPinRequired(),
            _ when this == RecordNotFound => onRecordNotFound(),
            _ when this == SurchargeNotPermitted => onSurchargeNotPermitted(),
            _ when this == TransactionReversed => onTransactionReversed(),
            _ when this == VerificationFailed => onVerificationFailed(),
            _ when this == UnknownIssue => onUnknownIssue(),
            _ when this == DuplicateTransaction => onDuplicateTransaction(),
            _ => otherwise(Value)
        };

    public void Match(Action onCallIssuer,
        Action onDoNotHonor,
        Action onProcessingError,
        Action onInvalidTransaction,
        Action onInvalidAmount,
        Action onNoSuchIssuer,
        Action onReenterTransaction,
        Action onCvvMismatch,
        Action onLostOrStolen,
        Action onInsufficientFunds,
        Action onInvalidCardNumber,
        Action onInvalidMerchant,
        Action onExpiredCard,
        Action onIncorrectPin,
        Action onTransactionNotAllowed,
        Action onSuspectedFraud,
        Action onAmountLimitExceeded,
        Action onVelocityLimitExceeded,
        Action onRevocationOfAuthorization,
        Action onCardNotActivated,
        Action onIssuerNotAvailable,
        Action onCouldNotRoute,
        Action onCardholderAccountClosed,
        Action onAccountClosed,
        Action onAccountNotActivated,
        Action onAuthenticationFailed,
        Action onAuthenticationRequired,
        Action onCardholderActionRequired,
        Action onFormatError,
        Action onInvalidPin,
        Action onOfflineApproved,
        Action onOfflineDeclined,
        Action onPartialApproval,
        Action onPaymentStopped,
        Action onPinRequired,
        Action onRecordNotFound,
        Action onSurchargeNotPermitted,
        Action onTransactionReversed,
        Action onVerificationFailed,
        Action onUnknownIssue,
        Action onDuplicateTransaction,
        Action<string> otherwise)
    {
        if (this == CallIssuer) onCallIssuer();
        else if (this == DoNotHonor) onDoNotHonor();
        else if (this == ProcessingError) onProcessingError();
        else if (this == InvalidTransaction) onInvalidTransaction();
        else if (this == InvalidAmount) onInvalidAmount();
        else if (this == NoSuchIssuer) onNoSuchIssuer();
        else if (this == ReenterTransaction) onReenterTransaction();
        else if (this == CvvMismatch) onCvvMismatch();
        else if (this == LostOrStolen) onLostOrStolen();
        else if (this == InsufficientFunds) onInsufficientFunds();
        else if (this == InvalidCardNumber) onInvalidCardNumber();
        else if (this == InvalidMerchant) onInvalidMerchant();
        else if (this == ExpiredCard) onExpiredCard();
        else if (this == IncorrectPin) onIncorrectPin();
        else if (this == TransactionNotAllowed) onTransactionNotAllowed();
        else if (this == SuspectedFraud) onSuspectedFraud();
        else if (this == AmountLimitExceeded) onAmountLimitExceeded();
        else if (this == VelocityLimitExceeded) onVelocityLimitExceeded();
        else if (this == RevocationOfAuthorization) onRevocationOfAuthorization();
        else if (this == CardNotActivated) onCardNotActivated();
        else if (this == IssuerNotAvailable) onIssuerNotAvailable();
        else if (this == CouldNotRoute) onCouldNotRoute();
        else if (this == CardholderAccountClosed) onCardholderAccountClosed();
        else if (this == AccountClosed) onAccountClosed();
        else if (this == AccountNotActivated) onAccountNotActivated();
        else if (this == AuthenticationFailed) onAuthenticationFailed();
        else if (this == AuthenticationRequired) onAuthenticationRequired();
        else if (this == CardholderActionRequired) onCardholderActionRequired();
        else if (this == FormatError) onFormatError();
        else if (this == InvalidPin) onInvalidPin();
        else if (this == OfflineApproved) onOfflineApproved();
        else if (this == OfflineDeclined) onOfflineDeclined();
        else if (this == PartialApproval) onPartialApproval();
        else if (this == PaymentStopped) onPaymentStopped();
        else if (this == PinRequired) onPinRequired();
        else if (this == RecordNotFound) onRecordNotFound();
        else if (this == SurchargeNotPermitted) onSurchargeNotPermitted();
        else if (this == TransactionReversed) onTransactionReversed();
        else if (this == VerificationFailed) onVerificationFailed();
        else if (this == UnknownIssue) onUnknownIssue();
        else if (this == DuplicateTransaction) onDuplicateTransaction();
        else otherwise(Value);
    }
}
