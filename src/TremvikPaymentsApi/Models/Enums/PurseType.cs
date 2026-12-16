using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Type of a purse.
///   - <c>default</c>: The system-generated purse automatically created when an account is granted the purse feature.
///   - <c>general</c>: An additional, user-defined purse created via API or Dashboard.
///   - <c>card-program</c>: The system-generated purse automatically created when an account is granted the card-program feature.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PurseType>))]
public sealed class PurseType : OpenStringEnum<PurseType>
{
    private PurseType(string value) : base(value)
    {
    }

    public static readonly PurseType Default = new("default");

    public static readonly PurseType General = new("general");

    public static readonly PurseType CardProgram = new("card-program");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onGeneral,
        Func<TResult> onCardProgram,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == General => onGeneral(),
            _ when this == CardProgram => onCardProgram(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onGeneral, Action onCardProgram, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == General) onGeneral();
        else if (this == CardProgram) onCardProgram();
        else otherwise(Value);
    }
}
