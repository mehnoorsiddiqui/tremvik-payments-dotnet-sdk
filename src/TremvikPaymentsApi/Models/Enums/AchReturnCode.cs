using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The return code of an ACH transaction that caused the bank account status to change.
/// <list type="bullet">
///   <item><description>R02: Account Closed</description></item>
///   <item><description>R03: No Account/Unable to Locate Account</description></item>
///   <item><description>R04: Invalid Account Number</description></item>
///   <item><description>R05: Improper Debit to Consumer Account</description></item>
///   <item><description>R07: Authorization Revoked by Customer</description></item>
///   <item><description>R08: Payment Stopped</description></item>
///   <item><description>R10: Customer Advises Originator is Not Known or Authorized to Receiver</description></item>
///   <item><description>R11: Customer Advises Entry Not in Accordance with the Terms of the Authorization</description></item>
///   <item><description>R12: Branch Sold to Another DFI</description></item>
///   <item><description>R13: RDFI not qualified to participate</description></item>
///   <item><description>R14: Principal payee deceased or unable to continue in that capacity</description></item>
///   <item><description>R15: Beneficiary or bank account holder</description></item>
///   <item><description>R16: Bank account frozen</description></item>
///   <item><description>R17: Entry with Invalid Account Number Initiated Under Questionable Circumstances</description></item>
///   <item><description>R20: Non-payment bank account</description></item>
///   <item><description>R23: Credit entry refused by receiver</description></item>
///   <item><description>R29: Corporate customer advises not authorized</description></item>
///   <item><description>R34: Limited participation RDFI</description></item>
///   <item><description>R38: Stop Payment on Source Document (Adjustment Entry)</description></item>
///   <item><description>R39: Improper Source Document</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AchReturnCode>))]
public sealed class AchReturnCode : OpenStringEnum<AchReturnCode>
{
    private AchReturnCode(string value) : base(value)
    {
    }

    public static readonly AchReturnCode R02 = new("R02");

    public static readonly AchReturnCode R03 = new("R03");

    public static readonly AchReturnCode R04 = new("R04");

    public static readonly AchReturnCode R05 = new("R05");

    public static readonly AchReturnCode R07 = new("R07");

    public static readonly AchReturnCode R08 = new("R08");

    public static readonly AchReturnCode R10 = new("R10");

    public static readonly AchReturnCode R11 = new("R11");

    public static readonly AchReturnCode R12 = new("R12");

    public static readonly AchReturnCode R13 = new("R13");

    public static readonly AchReturnCode R14 = new("R14");

    public static readonly AchReturnCode R15 = new("R15");

    public static readonly AchReturnCode R16 = new("R16");

    public static readonly AchReturnCode R17 = new("R17");

    public static readonly AchReturnCode R20 = new("R20");

    public static readonly AchReturnCode R23 = new("R23");

    public static readonly AchReturnCode R29 = new("R29");

    public static readonly AchReturnCode R34 = new("R34");

    public static readonly AchReturnCode R38 = new("R38");

    public static readonly AchReturnCode R39 = new("R39");

    public TResult Match<TResult>(Func<TResult> onR02,
        Func<TResult> onR03,
        Func<TResult> onR04,
        Func<TResult> onR05,
        Func<TResult> onR07,
        Func<TResult> onR08,
        Func<TResult> onR10,
        Func<TResult> onR11,
        Func<TResult> onR12,
        Func<TResult> onR13,
        Func<TResult> onR14,
        Func<TResult> onR15,
        Func<TResult> onR16,
        Func<TResult> onR17,
        Func<TResult> onR20,
        Func<TResult> onR23,
        Func<TResult> onR29,
        Func<TResult> onR34,
        Func<TResult> onR38,
        Func<TResult> onR39,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == R02 => onR02(),
            _ when this == R03 => onR03(),
            _ when this == R04 => onR04(),
            _ when this == R05 => onR05(),
            _ when this == R07 => onR07(),
            _ when this == R08 => onR08(),
            _ when this == R10 => onR10(),
            _ when this == R11 => onR11(),
            _ when this == R12 => onR12(),
            _ when this == R13 => onR13(),
            _ when this == R14 => onR14(),
            _ when this == R15 => onR15(),
            _ when this == R16 => onR16(),
            _ when this == R17 => onR17(),
            _ when this == R20 => onR20(),
            _ when this == R23 => onR23(),
            _ when this == R29 => onR29(),
            _ when this == R34 => onR34(),
            _ when this == R38 => onR38(),
            _ when this == R39 => onR39(),
            _ => otherwise(Value)
        };

    public void Match(Action onR02,
        Action onR03,
        Action onR04,
        Action onR05,
        Action onR07,
        Action onR08,
        Action onR10,
        Action onR11,
        Action onR12,
        Action onR13,
        Action onR14,
        Action onR15,
        Action onR16,
        Action onR17,
        Action onR20,
        Action onR23,
        Action onR29,
        Action onR34,
        Action onR38,
        Action onR39,
        Action<string> otherwise)
    {
        if (this == R02) onR02();
        else if (this == R03) onR03();
        else if (this == R04) onR04();
        else if (this == R05) onR05();
        else if (this == R07) onR07();
        else if (this == R08) onR08();
        else if (this == R10) onR10();
        else if (this == R11) onR11();
        else if (this == R12) onR12();
        else if (this == R13) onR13();
        else if (this == R14) onR14();
        else if (this == R15) onR15();
        else if (this == R16) onR16();
        else if (this == R17) onR17();
        else if (this == R20) onR20();
        else if (this == R23) onR23();
        else if (this == R29) onR29();
        else if (this == R34) onR34();
        else if (this == R38) onR38();
        else if (this == R39) onR39();
        else otherwise(Value);
    }
}
