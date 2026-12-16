using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The type of receipt being requested.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReceiptKind>))]
public sealed class ReceiptKind : OpenStringEnum<ReceiptKind>
{
    private ReceiptKind(string value) : base(value)
    {
    }

    public static readonly ReceiptKind SaleCustomerV1 = new("sale.customer.v1");

    public TResult Match<TResult>(Func<TResult> onSaleCustomerV1, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SaleCustomerV1 => onSaleCustomerV1(),
            _ => otherwise(Value)
        };

    public void Match(Action onSaleCustomerV1, Action<string> otherwise)
    {
        if (this == SaleCustomerV1) onSaleCustomerV1();
        else otherwise(Value);
    }
}
