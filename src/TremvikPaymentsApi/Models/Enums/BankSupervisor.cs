using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// If the business is a financial institution, this field describes its bank supervisor.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BankSupervisor>))]
public sealed class BankSupervisor : OpenStringEnum<BankSupervisor>
{
    private BankSupervisor(string value) : base(value)
    {
    }

    public static readonly BankSupervisor Occ = new("OCC");

    public static readonly BankSupervisor Fdic = new("FDIC");

    public static readonly BankSupervisor Ncua = new("NCUA");

    public static readonly BankSupervisor Frb = new("FRB");

    public static readonly BankSupervisor StateCuSupervisor = new("state-cu-supervisor");

    public TResult Match<TResult>(Func<TResult> onOcc,
        Func<TResult> onFdic,
        Func<TResult> onNcua,
        Func<TResult> onFrb,
        Func<TResult> onStateCuSupervisor,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Occ => onOcc(),
            _ when this == Fdic => onFdic(),
            _ when this == Ncua => onNcua(),
            _ when this == Frb => onFrb(),
            _ when this == StateCuSupervisor => onStateCuSupervisor(),
            _ => otherwise(Value)
        };

    public void Match(Action onOcc,
        Action onFdic,
        Action onNcua,
        Action onFrb,
        Action onStateCuSupervisor,
        Action<string> otherwise)
    {
        if (this == Occ) onOcc();
        else if (this == Fdic) onFdic();
        else if (this == Ncua) onNcua();
        else if (this == Frb) onFrb();
        else if (this == StateCuSupervisor) onStateCuSupervisor();
        else otherwise(Value);
    }
}
