using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The reason the bank account status changed to the current value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BankAccountStatusReason>))]
public sealed class BankAccountStatusReason : OpenStringEnum<BankAccountStatusReason>
{
    private BankAccountStatusReason(string value) : base(value)
    {
    }

    public static readonly BankAccountStatusReason BankAccountCreated = new("bank-account-created");

    public static readonly BankAccountStatusReason VerificationInitiated = new("verification-initiated");

    public static readonly BankAccountStatusReason TrialDepositAttemptsExceeded = new(
        "trial-deposit-attempts-exceeded");

    public static readonly BankAccountStatusReason TrialDepositExpired = new("trial-deposit-expired");

    public static readonly BankAccountStatusReason MaxVerificationFailures = new("max-verification-failures");

    public static readonly BankAccountStatusReason VerificationAttemptsExceeded = new("verification-attempts-exceeded");

    public static readonly BankAccountStatusReason VerificationExpired = new("verification-expired");

    public static readonly BankAccountStatusReason VerificationSuccessful = new("verification-successful");

    public static readonly BankAccountStatusReason AchDebitReturn = new("ach-debit-return");

    public static readonly BankAccountStatusReason AchCreditReturn = new("ach-credit-return");

    public static readonly BankAccountStatusReason RealtimeCreditFailure = new("realtime-credit-failure");

    public static readonly BankAccountStatusReason FednowCreditFailure = new("fednow-credit-failure");

    public static readonly BankAccountStatusReason TrialDepositReturn = new("trial-deposit-return");

    public static readonly BankAccountStatusReason AdminAction = new("admin-action");

    public static readonly BankAccountStatusReason Other = new("other");

    public TResult Match<TResult>(Func<TResult> onBankAccountCreated,
        Func<TResult> onVerificationInitiated,
        Func<TResult> onTrialDepositAttemptsExceeded,
        Func<TResult> onTrialDepositExpired,
        Func<TResult> onMaxVerificationFailures,
        Func<TResult> onVerificationAttemptsExceeded,
        Func<TResult> onVerificationExpired,
        Func<TResult> onVerificationSuccessful,
        Func<TResult> onAchDebitReturn,
        Func<TResult> onAchCreditReturn,
        Func<TResult> onRealtimeCreditFailure,
        Func<TResult> onFednowCreditFailure,
        Func<TResult> onTrialDepositReturn,
        Func<TResult> onAdminAction,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BankAccountCreated => onBankAccountCreated(),
            _ when this == VerificationInitiated => onVerificationInitiated(),
            _ when this == TrialDepositAttemptsExceeded => onTrialDepositAttemptsExceeded(),
            _ when this == TrialDepositExpired => onTrialDepositExpired(),
            _ when this == MaxVerificationFailures => onMaxVerificationFailures(),
            _ when this == VerificationAttemptsExceeded => onVerificationAttemptsExceeded(),
            _ when this == VerificationExpired => onVerificationExpired(),
            _ when this == VerificationSuccessful => onVerificationSuccessful(),
            _ when this == AchDebitReturn => onAchDebitReturn(),
            _ when this == AchCreditReturn => onAchCreditReturn(),
            _ when this == RealtimeCreditFailure => onRealtimeCreditFailure(),
            _ when this == FednowCreditFailure => onFednowCreditFailure(),
            _ when this == TrialDepositReturn => onTrialDepositReturn(),
            _ when this == AdminAction => onAdminAction(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onBankAccountCreated,
        Action onVerificationInitiated,
        Action onTrialDepositAttemptsExceeded,
        Action onTrialDepositExpired,
        Action onMaxVerificationFailures,
        Action onVerificationAttemptsExceeded,
        Action onVerificationExpired,
        Action onVerificationSuccessful,
        Action onAchDebitReturn,
        Action onAchCreditReturn,
        Action onRealtimeCreditFailure,
        Action onFednowCreditFailure,
        Action onTrialDepositReturn,
        Action onAdminAction,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == BankAccountCreated) onBankAccountCreated();
        else if (this == VerificationInitiated) onVerificationInitiated();
        else if (this == TrialDepositAttemptsExceeded) onTrialDepositAttemptsExceeded();
        else if (this == TrialDepositExpired) onTrialDepositExpired();
        else if (this == MaxVerificationFailures) onMaxVerificationFailures();
        else if (this == VerificationAttemptsExceeded) onVerificationAttemptsExceeded();
        else if (this == VerificationExpired) onVerificationExpired();
        else if (this == VerificationSuccessful) onVerificationSuccessful();
        else if (this == AchDebitReturn) onAchDebitReturn();
        else if (this == AchCreditReturn) onAchCreditReturn();
        else if (this == RealtimeCreditFailure) onRealtimeCreditFailure();
        else if (this == FednowCreditFailure) onFednowCreditFailure();
        else if (this == TrialDepositReturn) onTrialDepositReturn();
        else if (this == AdminAction) onAdminAction();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
