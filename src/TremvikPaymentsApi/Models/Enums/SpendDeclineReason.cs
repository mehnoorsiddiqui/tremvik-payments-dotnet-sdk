using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The reason an authorization or authorization event was declined. Only present if the
/// authorization or event has been declined.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpendDeclineReason>))]
public sealed class SpendDeclineReason : OpenStringEnum<SpendDeclineReason>
{
    private SpendDeclineReason(string value) : base(value)
    {
    }

    public static readonly SpendDeclineReason InsufficientFunds = new("insufficient-funds");

    public static readonly SpendDeclineReason CardNotActive = new("card-not-active");

    public static readonly SpendDeclineReason CardExpiration = new("card-expiration");

    public static readonly SpendDeclineReason SpendCutoffReached = new("spend-cutoff-reached");

    public static readonly SpendDeclineReason OutsideAllowedSchedule = new("outside-allowed-schedule");

    public static readonly SpendDeclineReason SpendLimitExceeded = new("spend-limit-exceeded");

    public static readonly SpendDeclineReason MerchantCategoryNotSupported = new("merchant-category-not-supported");

    public static readonly SpendDeclineReason MerchantCategoryRestricted = new("merchant-category-restricted");

    public static readonly SpendDeclineReason MerchantRestricted = new("merchant-restricted");

    public static readonly SpendDeclineReason MerchantCountryNotSupported = new("merchant-country-not-supported");

    public static readonly SpendDeclineReason UnsupportedTransaction = new("unsupported-transaction");

    public static readonly SpendDeclineReason NetworkStandIn = new("network-stand-in");

    public static readonly SpendDeclineReason DeclinedByIssuer = new("declined-by-issuer");

    public static readonly SpendDeclineReason InvalidRequest = new("invalid-request");

    public static readonly SpendDeclineReason SystemError = new("system-error");

    public TResult Match<TResult>(Func<TResult> onInsufficientFunds,
        Func<TResult> onCardNotActive,
        Func<TResult> onCardExpiration,
        Func<TResult> onSpendCutoffReached,
        Func<TResult> onOutsideAllowedSchedule,
        Func<TResult> onSpendLimitExceeded,
        Func<TResult> onMerchantCategoryNotSupported,
        Func<TResult> onMerchantCategoryRestricted,
        Func<TResult> onMerchantRestricted,
        Func<TResult> onMerchantCountryNotSupported,
        Func<TResult> onUnsupportedTransaction,
        Func<TResult> onNetworkStandIn,
        Func<TResult> onDeclinedByIssuer,
        Func<TResult> onInvalidRequest,
        Func<TResult> onSystemError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InsufficientFunds => onInsufficientFunds(),
            _ when this == CardNotActive => onCardNotActive(),
            _ when this == CardExpiration => onCardExpiration(),
            _ when this == SpendCutoffReached => onSpendCutoffReached(),
            _ when this == OutsideAllowedSchedule => onOutsideAllowedSchedule(),
            _ when this == SpendLimitExceeded => onSpendLimitExceeded(),
            _ when this == MerchantCategoryNotSupported => onMerchantCategoryNotSupported(),
            _ when this == MerchantCategoryRestricted => onMerchantCategoryRestricted(),
            _ when this == MerchantRestricted => onMerchantRestricted(),
            _ when this == MerchantCountryNotSupported => onMerchantCountryNotSupported(),
            _ when this == UnsupportedTransaction => onUnsupportedTransaction(),
            _ when this == NetworkStandIn => onNetworkStandIn(),
            _ when this == DeclinedByIssuer => onDeclinedByIssuer(),
            _ when this == InvalidRequest => onInvalidRequest(),
            _ when this == SystemError => onSystemError(),
            _ => otherwise(Value)
        };

    public void Match(Action onInsufficientFunds,
        Action onCardNotActive,
        Action onCardExpiration,
        Action onSpendCutoffReached,
        Action onOutsideAllowedSchedule,
        Action onSpendLimitExceeded,
        Action onMerchantCategoryNotSupported,
        Action onMerchantCategoryRestricted,
        Action onMerchantRestricted,
        Action onMerchantCountryNotSupported,
        Action onUnsupportedTransaction,
        Action onNetworkStandIn,
        Action onDeclinedByIssuer,
        Action onInvalidRequest,
        Action onSystemError,
        Action<string> otherwise)
    {
        if (this == InsufficientFunds) onInsufficientFunds();
        else if (this == CardNotActive) onCardNotActive();
        else if (this == CardExpiration) onCardExpiration();
        else if (this == SpendCutoffReached) onSpendCutoffReached();
        else if (this == OutsideAllowedSchedule) onOutsideAllowedSchedule();
        else if (this == SpendLimitExceeded) onSpendLimitExceeded();
        else if (this == MerchantCategoryNotSupported) onMerchantCategoryNotSupported();
        else if (this == MerchantCategoryRestricted) onMerchantCategoryRestricted();
        else if (this == MerchantRestricted) onMerchantRestricted();
        else if (this == MerchantCountryNotSupported) onMerchantCountryNotSupported();
        else if (this == UnsupportedTransaction) onUnsupportedTransaction();
        else if (this == NetworkStandIn) onNetworkStandIn();
        else if (this == DeclinedByIssuer) onDeclinedByIssuer();
        else if (this == InvalidRequest) onInvalidRequest();
        else if (this == SystemError) onSystemError();
        else otherwise(Value);
    }
}
