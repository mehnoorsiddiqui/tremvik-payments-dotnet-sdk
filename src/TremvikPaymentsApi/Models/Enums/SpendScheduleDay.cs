using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SpendScheduleDay>))]
public sealed class SpendScheduleDay : OpenStringEnum<SpendScheduleDay>
{
    private SpendScheduleDay(string value) : base(value)
    {
    }

    public static readonly SpendScheduleDay Monday = new("monday");

    public static readonly SpendScheduleDay Tuesday = new("tuesday");

    public static readonly SpendScheduleDay Wednesday = new("wednesday");

    public static readonly SpendScheduleDay Thursday = new("thursday");

    public static readonly SpendScheduleDay Friday = new("friday");

    public static readonly SpendScheduleDay Saturday = new("saturday");

    public static readonly SpendScheduleDay Sunday = new("sunday");

    public TResult Match<TResult>(Func<TResult> onMonday,
        Func<TResult> onTuesday,
        Func<TResult> onWednesday,
        Func<TResult> onThursday,
        Func<TResult> onFriday,
        Func<TResult> onSaturday,
        Func<TResult> onSunday,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Monday => onMonday(),
            _ when this == Tuesday => onTuesday(),
            _ when this == Wednesday => onWednesday(),
            _ when this == Thursday => onThursday(),
            _ when this == Friday => onFriday(),
            _ when this == Saturday => onSaturday(),
            _ when this == Sunday => onSunday(),
            _ => otherwise(Value)
        };

    public void Match(Action onMonday,
        Action onTuesday,
        Action onWednesday,
        Action onThursday,
        Action onFriday,
        Action onSaturday,
        Action onSunday,
        Action<string> otherwise)
    {
        if (this == Monday) onMonday();
        else if (this == Tuesday) onTuesday();
        else if (this == Wednesday) onWednesday();
        else if (this == Thursday) onThursday();
        else if (this == Friday) onFriday();
        else if (this == Saturday) onSaturday();
        else if (this == Sunday) onSunday();
        else otherwise(Value);
    }
}
