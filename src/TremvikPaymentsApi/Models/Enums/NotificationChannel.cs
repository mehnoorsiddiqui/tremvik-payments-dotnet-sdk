using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<NotificationChannel>))]
public sealed class NotificationChannel : OpenStringEnum<NotificationChannel>
{
    private NotificationChannel(string value) : base(value)
    {
    }

    public static readonly NotificationChannel Email = new("email");

    public TResult Match<TResult>(Func<TResult> onEmail, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Email => onEmail(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmail, Action<string> otherwise)
    {
        if (this == Email) onEmail();
        else otherwise(Value);
    }
}
