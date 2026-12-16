using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SubmissionIntent>))]
public sealed class SubmissionIntent : OpenStringEnum<SubmissionIntent>
{
    private SubmissionIntent(string value) : base(value)
    {
    }

    public static readonly SubmissionIntent Wait = new("wait");

    public static readonly SubmissionIntent Submit = new("submit");

    public TResult Match<TResult>(Func<TResult> onWait, Func<TResult> onSubmit, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Wait => onWait(),
            _ when this == Submit => onSubmit(),
            _ => otherwise(Value)
        };

    public void Match(Action onWait, Action onSubmit, Action<string> otherwise)
    {
        if (this == Wait) onWait();
        else if (this == Submit) onSubmit();
        else otherwise(Value);
    }
}
