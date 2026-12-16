using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The rejection code of an Realtime transaction that caused the bank account status to change.
/// <list type="bullet">
///   <item><description>AC03: Account Invalid</description></item>
///   <item><description>AC04: Account Closed</description></item>
///   <item><description>AC06: Account Blocked</description></item>
///   <item><description>AC14: Creditor Account Type Invalid</description></item>
///   <item><description>AG01: Transactions Forbidden On Account</description></item>
///   <item><description>AG03: Transaction Type Not Supported</description></item>
///   <item><description>MD07: Customer Deceased</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RealtimeRejectionCode>))]
public sealed class RealtimeRejectionCode : OpenStringEnum<RealtimeRejectionCode>
{
    private RealtimeRejectionCode(string value) : base(value)
    {
    }

    public static readonly RealtimeRejectionCode Ac03 = new("AC03");

    public static readonly RealtimeRejectionCode Ac04 = new("AC04");

    public static readonly RealtimeRejectionCode Ac06 = new("AC06");

    public static readonly RealtimeRejectionCode Ac14 = new("AC14");

    public static readonly RealtimeRejectionCode Ag01 = new("AG01");

    public static readonly RealtimeRejectionCode Ag03 = new("AG03");

    public static readonly RealtimeRejectionCode Md07 = new("MD07");

    public TResult Match<TResult>(Func<TResult> onAc03,
        Func<TResult> onAc04,
        Func<TResult> onAc06,
        Func<TResult> onAc14,
        Func<TResult> onAg01,
        Func<TResult> onAg03,
        Func<TResult> onMd07,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ac03 => onAc03(),
            _ when this == Ac04 => onAc04(),
            _ when this == Ac06 => onAc06(),
            _ when this == Ac14 => onAc14(),
            _ when this == Ag01 => onAg01(),
            _ when this == Ag03 => onAg03(),
            _ when this == Md07 => onMd07(),
            _ => otherwise(Value)
        };

    public void Match(Action onAc03,
        Action onAc04,
        Action onAc06,
        Action onAc14,
        Action onAg01,
        Action onAg03,
        Action onMd07,
        Action<string> otherwise)
    {
        if (this == Ac03) onAc03();
        else if (this == Ac04) onAc04();
        else if (this == Ac06) onAc06();
        else if (this == Ac14) onAc14();
        else if (this == Ag01) onAg01();
        else if (this == Ag03) onAg03();
        else if (this == Md07) onMd07();
        else otherwise(Value);
    }
}
