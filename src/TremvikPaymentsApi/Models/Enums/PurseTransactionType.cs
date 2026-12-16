using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PurseTransactionType>))]
public sealed class PurseTransactionType : OpenStringEnum<PurseTransactionType>
{
    private PurseTransactionType(string value) : base(value)
    {
    }

    public static readonly PurseTransactionType AccountFunding = new("account-funding");

    public static readonly PurseTransactionType AchReversal = new("ach-reversal");

    public static readonly PurseTransactionType AutoRemit = new("auto-remit");

    public static readonly PurseTransactionType CardPayment = new("card-payment");

    public static readonly PurseTransactionType CardDecline = new("card-decline");

    public static readonly PurseTransactionType CardReversal = new("card-reversal");

    public static readonly PurseTransactionType CashOut = new("cash-out");

    public static readonly PurseTransactionType Dispute = new("dispute");

    public static readonly PurseTransactionType DisputeReversal = new("dispute-reversal");

    public static readonly PurseTransactionType PlatformFee = new("platform-fee");

    public static readonly PurseTransactionType SpendRefund = new("spend-refund");

    public static readonly PurseTransactionType SpendTransaction = new("spend-transaction");

    public static readonly PurseTransactionType SpendTransactionAdjustment = new("spend-transaction-adjustment");

    public static readonly PurseTransactionType SpendAuthHold = new("spend-auth-hold");

    public static readonly PurseTransactionType SpendAuthRelease = new("spend-auth-release");

    public static readonly PurseTransactionType SpendDecline = new("spend-decline");

    public static readonly PurseTransactionType TremvikFee = new("tremvik-fee");

    public static readonly PurseTransactionType Payment = new("payment");

    public static readonly PurseTransactionType Payout = new("payout");

    public static readonly PurseTransactionType Refund = new("refund");

    public static readonly PurseTransactionType RefundFailure = new("refund-failure");

    public static readonly PurseTransactionType RealtimeFailure = new("realtime-failure");

    public static readonly PurseTransactionType TopUp = new("top-up");

    public static readonly PurseTransactionType PursePayment = new("purse-payment");

    public static readonly PurseTransactionType Adjustment = new("adjustment");

    public static readonly PurseTransactionType FeeRevenue = new("fee-revenue");

    public static readonly PurseTransactionType Residual = new("residual");

    public static readonly PurseTransactionType ExpressBankFailure = new("express-bank-failure");

    public TResult Match<TResult>(Func<TResult> onAccountFunding,
        Func<TResult> onAchReversal,
        Func<TResult> onAutoRemit,
        Func<TResult> onCardPayment,
        Func<TResult> onCardDecline,
        Func<TResult> onCardReversal,
        Func<TResult> onCashOut,
        Func<TResult> onDispute,
        Func<TResult> onDisputeReversal,
        Func<TResult> onPlatformFee,
        Func<TResult> onSpendRefund,
        Func<TResult> onSpendTransaction,
        Func<TResult> onSpendTransactionAdjustment,
        Func<TResult> onSpendAuthHold,
        Func<TResult> onSpendAuthRelease,
        Func<TResult> onSpendDecline,
        Func<TResult> onTremvikFee,
        Func<TResult> onPayment,
        Func<TResult> onPayout,
        Func<TResult> onRefund,
        Func<TResult> onRefundFailure,
        Func<TResult> onRealtimeFailure,
        Func<TResult> onTopUp,
        Func<TResult> onPursePayment,
        Func<TResult> onAdjustment,
        Func<TResult> onFeeRevenue,
        Func<TResult> onResidual,
        Func<TResult> onExpressBankFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountFunding => onAccountFunding(),
            _ when this == AchReversal => onAchReversal(),
            _ when this == AutoRemit => onAutoRemit(),
            _ when this == CardPayment => onCardPayment(),
            _ when this == CardDecline => onCardDecline(),
            _ when this == CardReversal => onCardReversal(),
            _ when this == CashOut => onCashOut(),
            _ when this == Dispute => onDispute(),
            _ when this == DisputeReversal => onDisputeReversal(),
            _ when this == PlatformFee => onPlatformFee(),
            _ when this == SpendRefund => onSpendRefund(),
            _ when this == SpendTransaction => onSpendTransaction(),
            _ when this == SpendTransactionAdjustment => onSpendTransactionAdjustment(),
            _ when this == SpendAuthHold => onSpendAuthHold(),
            _ when this == SpendAuthRelease => onSpendAuthRelease(),
            _ when this == SpendDecline => onSpendDecline(),
            _ when this == TremvikFee => onTremvikFee(),
            _ when this == Payment => onPayment(),
            _ when this == Payout => onPayout(),
            _ when this == Refund => onRefund(),
            _ when this == RefundFailure => onRefundFailure(),
            _ when this == RealtimeFailure => onRealtimeFailure(),
            _ when this == TopUp => onTopUp(),
            _ when this == PursePayment => onPursePayment(),
            _ when this == Adjustment => onAdjustment(),
            _ when this == FeeRevenue => onFeeRevenue(),
            _ when this == Residual => onResidual(),
            _ when this == ExpressBankFailure => onExpressBankFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountFunding,
        Action onAchReversal,
        Action onAutoRemit,
        Action onCardPayment,
        Action onCardDecline,
        Action onCardReversal,
        Action onCashOut,
        Action onDispute,
        Action onDisputeReversal,
        Action onPlatformFee,
        Action onSpendRefund,
        Action onSpendTransaction,
        Action onSpendTransactionAdjustment,
        Action onSpendAuthHold,
        Action onSpendAuthRelease,
        Action onSpendDecline,
        Action onTremvikFee,
        Action onPayment,
        Action onPayout,
        Action onRefund,
        Action onRefundFailure,
        Action onRealtimeFailure,
        Action onTopUp,
        Action onPursePayment,
        Action onAdjustment,
        Action onFeeRevenue,
        Action onResidual,
        Action onExpressBankFailure,
        Action<string> otherwise)
    {
        if (this == AccountFunding) onAccountFunding();
        else if (this == AchReversal) onAchReversal();
        else if (this == AutoRemit) onAutoRemit();
        else if (this == CardPayment) onCardPayment();
        else if (this == CardDecline) onCardDecline();
        else if (this == CardReversal) onCardReversal();
        else if (this == CashOut) onCashOut();
        else if (this == Dispute) onDispute();
        else if (this == DisputeReversal) onDisputeReversal();
        else if (this == PlatformFee) onPlatformFee();
        else if (this == SpendRefund) onSpendRefund();
        else if (this == SpendTransaction) onSpendTransaction();
        else if (this == SpendTransactionAdjustment) onSpendTransactionAdjustment();
        else if (this == SpendAuthHold) onSpendAuthHold();
        else if (this == SpendAuthRelease) onSpendAuthRelease();
        else if (this == SpendDecline) onSpendDecline();
        else if (this == TremvikFee) onTremvikFee();
        else if (this == Payment) onPayment();
        else if (this == Payout) onPayout();
        else if (this == Refund) onRefund();
        else if (this == RefundFailure) onRefundFailure();
        else if (this == RealtimeFailure) onRealtimeFailure();
        else if (this == TopUp) onTopUp();
        else if (this == PursePayment) onPursePayment();
        else if (this == Adjustment) onAdjustment();
        else if (this == FeeRevenue) onFeeRevenue();
        else if (this == Residual) onResidual();
        else if (this == ExpressBankFailure) onExpressBankFailure();
        else otherwise(Value);
    }
}
