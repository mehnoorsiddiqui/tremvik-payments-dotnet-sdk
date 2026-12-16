using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Identifies the core banking source system that produced the deposit account payload.
/// <para>
/// The expected format of the request body depends on this value, so it must be supplied
/// in the <c>X-Source-System</c> header on every request.
/// </para>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceSystem>))]
public sealed class SourceSystem : OpenStringEnum<SourceSystem>
{
    private SourceSystem(string value) : base(value)
    {
    }

    public static readonly SourceSystem BankCoreA = new("bank_core_a");

    public static readonly SourceSystem BankCoreB = new("bank_core_b");

    public static readonly SourceSystem BankCoreC = new("bank_core_c");

    public TResult Match<TResult>(Func<TResult> onBankCoreA,
        Func<TResult> onBankCoreB,
        Func<TResult> onBankCoreC,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BankCoreA => onBankCoreA(),
            _ when this == BankCoreB => onBankCoreB(),
            _ when this == BankCoreC => onBankCoreC(),
            _ => otherwise(Value)
        };

    public void Match(Action onBankCoreA, Action onBankCoreB, Action onBankCoreC, Action<string> otherwise)
    {
        if (this == BankCoreA) onBankCoreA();
        else if (this == BankCoreB) onBankCoreB();
        else if (this == BankCoreC) onBankCoreC();
        else otherwise(Value);
    }
}
