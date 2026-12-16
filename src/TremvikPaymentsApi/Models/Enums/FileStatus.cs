using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The file's status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileStatus>))]
public sealed class FileStatus : OpenStringEnum<FileStatus>
{
    private FileStatus(string value) : base(value)
    {
    }

    public static readonly FileStatus Pending = new("pending");

    public static readonly FileStatus Approved = new("approved");

    public static readonly FileStatus Rejected = new("rejected");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onApproved,
        Func<TResult> onRejected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Approved => onApproved(),
            _ when this == Rejected => onRejected(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onApproved, Action onRejected, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Approved) onApproved();
        else if (this == Rejected) onRejected();
        else otherwise(Value);
    }
}
