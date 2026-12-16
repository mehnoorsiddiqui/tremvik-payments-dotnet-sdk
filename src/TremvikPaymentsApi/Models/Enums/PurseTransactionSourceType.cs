using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PurseTransactionSourceType>))]
public sealed class PurseTransactionSourceType : OpenStringEnum<PurseTransactionSourceType>
{
    private PurseTransactionSourceType(string value) : base(value)
    {
    }

    public static readonly PurseTransactionSourceType Payment = new("payment");

    public static readonly PurseTransactionSourceType Dispute = new("dispute");

    public static readonly PurseTransactionSourceType SpendCardTransaction = new("spend-card-transaction");

    public static readonly PurseTransactionSourceType SpendAuthorization = new("spend-authorization");

    public static readonly PurseTransactionSourceType Remit = new("remit");

    public static readonly PurseTransactionSourceType Adjustment = new("adjustment");

    public static readonly PurseTransactionSourceType Fee = new("fee");

    public static readonly PurseTransactionSourceType Residual = new("residual");

    public TResult Match<TResult>(Func<TResult> onPayment,
        Func<TResult> onDispute,
        Func<TResult> onSpendCardTransaction,
        Func<TResult> onSpendAuthorization,
        Func<TResult> onRemit,
        Func<TResult> onAdjustment,
        Func<TResult> onFee,
        Func<TResult> onResidual,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Payment => onPayment(),
            _ when this == Dispute => onDispute(),
            _ when this == SpendCardTransaction => onSpendCardTransaction(),
            _ when this == SpendAuthorization => onSpendAuthorization(),
            _ when this == Remit => onRemit(),
            _ when this == Adjustment => onAdjustment(),
            _ when this == Fee => onFee(),
            _ when this == Residual => onResidual(),
            _ => otherwise(Value)
        };

    public void Match(Action onPayment,
        Action onDispute,
        Action onSpendCardTransaction,
        Action onSpendAuthorization,
        Action onRemit,
        Action onAdjustment,
        Action onFee,
        Action onResidual,
        Action<string> otherwise)
    {
        if (this == Payment) onPayment();
        else if (this == Dispute) onDispute();
        else if (this == SpendCardTransaction) onSpendCardTransaction();
        else if (this == SpendAuthorization) onSpendAuthorization();
        else if (this == Remit) onRemit();
        else if (this == Adjustment) onAdjustment();
        else if (this == Fee) onFee();
        else if (this == Residual) onResidual();
        else otherwise(Value);
    }
}
