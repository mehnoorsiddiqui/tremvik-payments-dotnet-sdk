using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The status of a webhook.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WebhookStatus>))]
public sealed class WebhookStatus : OpenStringEnum<WebhookStatus>
{
    private WebhookStatus(string value) : base(value)
    {
    }

    public static readonly WebhookStatus Enabled = new("enabled");

    public static readonly WebhookStatus Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
