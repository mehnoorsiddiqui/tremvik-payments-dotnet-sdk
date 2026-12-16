using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RemitScheduleFrequency>))]
public sealed class RemitScheduleFrequency : OpenStringEnum<RemitScheduleFrequency>
{
    private RemitScheduleFrequency(string value) : base(value)
    {
    }

    public static readonly RemitScheduleFrequency Daily = new("daily");

    public TResult Match<TResult>(Func<TResult> onDaily, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Daily => onDaily(),
            _ => otherwise(Value)
        };

    public void Match(Action onDaily, Action<string> otherwise)
    {
        if (this == Daily) onDaily();
        else otherwise(Value);
    }
}
