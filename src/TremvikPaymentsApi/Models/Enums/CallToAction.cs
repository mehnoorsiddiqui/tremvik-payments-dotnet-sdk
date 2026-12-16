using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The text to be displayed on web form's submit button.
/// <para>
/// If set to "auto" the UI will automatically select between
/// "pay" and "confirm" for payments and payouts respectively.
/// </para>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CallToAction>))]
public sealed class CallToAction : OpenStringEnum<CallToAction>
{
    private CallToAction(string value) : base(value)
    {
    }

    public static readonly CallToAction Pay = new("pay");

    public static readonly CallToAction Book = new("book");

    public static readonly CallToAction Subscribe = new("subscribe");

    public static readonly CallToAction Donate = new("donate");

    public static readonly CallToAction Confirm = new("confirm");

    public static readonly CallToAction Auto = new("auto");

    public TResult Match<TResult>(Func<TResult> onPay,
        Func<TResult> onBook,
        Func<TResult> onSubscribe,
        Func<TResult> onDonate,
        Func<TResult> onConfirm,
        Func<TResult> onAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pay => onPay(),
            _ when this == Book => onBook(),
            _ when this == Subscribe => onSubscribe(),
            _ when this == Donate => onDonate(),
            _ when this == Confirm => onConfirm(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onPay,
        Action onBook,
        Action onSubscribe,
        Action onDonate,
        Action onConfirm,
        Action onAuto,
        Action<string> otherwise)
    {
        if (this == Pay) onPay();
        else if (this == Book) onBook();
        else if (this == Subscribe) onSubscribe();
        else if (this == Donate) onDonate();
        else if (this == Confirm) onConfirm();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
