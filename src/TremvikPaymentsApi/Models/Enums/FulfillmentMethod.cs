using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FulfillmentMethod>))]
public sealed class FulfillmentMethod : OpenStringEnum<FulfillmentMethod>
{
    private FulfillmentMethod(string value) : base(value)
    {
    }

    public static readonly FulfillmentMethod BillOrDebtPayment = new("bill-or-debt-payment");

    public static readonly FulfillmentMethod DigitalContent = new("digital-content");

    public static readonly FulfillmentMethod Donation = new("donation");

    public static readonly FulfillmentMethod InPersonService = new("in-person-service");

    public static readonly FulfillmentMethod LocalPickupOrDelivery = new("local-pickup-or-delivery");

    public static readonly FulfillmentMethod Other = new("other");

    public static readonly FulfillmentMethod RemoteService = new("remote-service");

    public static readonly FulfillmentMethod ShippedPhysicalGoods = new("shipped-physical-goods");

    public static readonly FulfillmentMethod SubscriptionOrMembership = new("subscription-or-membership");

    public TResult Match<TResult>(Func<TResult> onBillOrDebtPayment,
        Func<TResult> onDigitalContent,
        Func<TResult> onDonation,
        Func<TResult> onInPersonService,
        Func<TResult> onLocalPickupOrDelivery,
        Func<TResult> onOther,
        Func<TResult> onRemoteService,
        Func<TResult> onShippedPhysicalGoods,
        Func<TResult> onSubscriptionOrMembership,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BillOrDebtPayment => onBillOrDebtPayment(),
            _ when this == DigitalContent => onDigitalContent(),
            _ when this == Donation => onDonation(),
            _ when this == InPersonService => onInPersonService(),
            _ when this == LocalPickupOrDelivery => onLocalPickupOrDelivery(),
            _ when this == Other => onOther(),
            _ when this == RemoteService => onRemoteService(),
            _ when this == ShippedPhysicalGoods => onShippedPhysicalGoods(),
            _ when this == SubscriptionOrMembership => onSubscriptionOrMembership(),
            _ => otherwise(Value)
        };

    public void Match(Action onBillOrDebtPayment,
        Action onDigitalContent,
        Action onDonation,
        Action onInPersonService,
        Action onLocalPickupOrDelivery,
        Action onOther,
        Action onRemoteService,
        Action onShippedPhysicalGoods,
        Action onSubscriptionOrMembership,
        Action<string> otherwise)
    {
        if (this == BillOrDebtPayment) onBillOrDebtPayment();
        else if (this == DigitalContent) onDigitalContent();
        else if (this == Donation) onDonation();
        else if (this == InPersonService) onInPersonService();
        else if (this == LocalPickupOrDelivery) onLocalPickupOrDelivery();
        else if (this == Other) onOther();
        else if (this == RemoteService) onRemoteService();
        else if (this == ShippedPhysicalGoods) onShippedPhysicalGoods();
        else if (this == SubscriptionOrMembership) onSubscriptionOrMembership();
        else otherwise(Value);
    }
}
