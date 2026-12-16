using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<UpdateInvoiceStatus>))]
public sealed class UpdateInvoiceStatus : OpenStringEnum<UpdateInvoiceStatus>
{
    private UpdateInvoiceStatus(string value) : base(value)
    {
    }

    public static readonly UpdateInvoiceStatus Unpaid = new("unpaid");

    public static readonly UpdateInvoiceStatus Canceled = new("canceled");

    public TResult Match<TResult>(Func<TResult> onUnpaid, Func<TResult> onCanceled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unpaid => onUnpaid(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnpaid, Action onCanceled, Action<string> otherwise)
    {
        if (this == Unpaid) onUnpaid();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
