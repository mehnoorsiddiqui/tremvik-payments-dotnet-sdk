using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InvoiceStatus>))]
public sealed class InvoiceStatus : OpenStringEnum<InvoiceStatus>
{
    private InvoiceStatus(string value) : base(value)
    {
    }

    public static readonly InvoiceStatus Draft = new("draft");

    public static readonly InvoiceStatus Unpaid = new("unpaid");

    public static readonly InvoiceStatus PaymentPending = new("payment-pending");

    public static readonly InvoiceStatus Paid = new("paid");

    public static readonly InvoiceStatus Overdue = new("overdue");

    public static readonly InvoiceStatus Canceled = new("canceled");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onUnpaid,
        Func<TResult> onPaymentPending,
        Func<TResult> onPaid,
        Func<TResult> onOverdue,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Unpaid => onUnpaid(),
            _ when this == PaymentPending => onPaymentPending(),
            _ when this == Paid => onPaid(),
            _ when this == Overdue => onOverdue(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onUnpaid,
        Action onPaymentPending,
        Action onPaid,
        Action onOverdue,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Unpaid) onUnpaid();
        else if (this == PaymentPending) onPaymentPending();
        else if (this == Paid) onPaid();
        else if (this == Overdue) onOverdue();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
