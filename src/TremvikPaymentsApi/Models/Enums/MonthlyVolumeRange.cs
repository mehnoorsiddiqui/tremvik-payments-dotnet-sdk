using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The low value in each range is included. The high value in each range is excluded.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MonthlyVolumeRange>))]
public sealed class MonthlyVolumeRange : OpenStringEnum<MonthlyVolumeRange>
{
    private MonthlyVolumeRange(string value) : base(value)
    {
    }

    public static readonly MonthlyVolumeRange Under10K = new("under-10k");

    public static readonly MonthlyVolumeRange _10K50K = new("10k-50k");

    public static readonly MonthlyVolumeRange _50K100K = new("50k-100k");

    public static readonly MonthlyVolumeRange _100K250K = new("100k-250k");

    public static readonly MonthlyVolumeRange _250K500K = new("250k-500k");

    public static readonly MonthlyVolumeRange _500K1M = new("500k-1m");

    public static readonly MonthlyVolumeRange _1M5M = new("1m-5m");

    public static readonly MonthlyVolumeRange Over5M = new("over-5m");

    public TResult Match<TResult>(Func<TResult> onUnder10K,
        Func<TResult> on_10K50K,
        Func<TResult> on_50K100K,
        Func<TResult> on_100K250K,
        Func<TResult> on_250K500K,
        Func<TResult> on_500K1M,
        Func<TResult> on_1M5M,
        Func<TResult> onOver5M,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Under10K => onUnder10K(),
            _ when this == _10K50K => on_10K50K(),
            _ when this == _50K100K => on_50K100K(),
            _ when this == _100K250K => on_100K250K(),
            _ when this == _250K500K => on_250K500K(),
            _ when this == _500K1M => on_500K1M(),
            _ when this == _1M5M => on_1M5M(),
            _ when this == Over5M => onOver5M(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnder10K,
        Action on_10K50K,
        Action on_50K100K,
        Action on_100K250K,
        Action on_250K500K,
        Action on_500K1M,
        Action on_1M5M,
        Action onOver5M,
        Action<string> otherwise)
    {
        if (this == Under10K) onUnder10K();
        else if (this == _10K50K) on_10K50K();
        else if (this == _50K100K) on_50K100K();
        else if (this == _100K250K) on_100K250K();
        else if (this == _250K500K) on_250K500K();
        else if (this == _500K1M) on_500K1M();
        else if (this == _1M5M) on_1M5M();
        else if (this == Over5M) onOver5M();
        else otherwise(Value);
    }
}
