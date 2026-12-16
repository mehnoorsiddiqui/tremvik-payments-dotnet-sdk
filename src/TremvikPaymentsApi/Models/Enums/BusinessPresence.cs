using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BusinessPresence>))]
public sealed class BusinessPresence : OpenStringEnum<BusinessPresence>
{
    private BusinessPresence(string value) : base(value)
    {
    }

    public static readonly BusinessPresence CommercialOffice = new("commercial-office");

    public static readonly BusinessPresence HomeBased = new("home-based");

    public static readonly BusinessPresence MixedPresence = new("mixed-presence");

    public static readonly BusinessPresence MobileBusiness = new("mobile-business");

    public static readonly BusinessPresence OnlineOnly = new("online-only");

    public static readonly BusinessPresence RetailStorefront = new("retail-storefront");

    public TResult Match<TResult>(Func<TResult> onCommercialOffice,
        Func<TResult> onHomeBased,
        Func<TResult> onMixedPresence,
        Func<TResult> onMobileBusiness,
        Func<TResult> onOnlineOnly,
        Func<TResult> onRetailStorefront,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CommercialOffice => onCommercialOffice(),
            _ when this == HomeBased => onHomeBased(),
            _ when this == MixedPresence => onMixedPresence(),
            _ when this == MobileBusiness => onMobileBusiness(),
            _ when this == OnlineOnly => onOnlineOnly(),
            _ when this == RetailStorefront => onRetailStorefront(),
            _ => otherwise(Value)
        };

    public void Match(Action onCommercialOffice,
        Action onHomeBased,
        Action onMixedPresence,
        Action onMobileBusiness,
        Action onOnlineOnly,
        Action onRetailStorefront,
        Action<string> otherwise)
    {
        if (this == CommercialOffice) onCommercialOffice();
        else if (this == HomeBased) onHomeBased();
        else if (this == MixedPresence) onMixedPresence();
        else if (this == MobileBusiness) onMobileBusiness();
        else if (this == OnlineOnly) onOnlineOnly();
        else if (this == RetailStorefront) onRetailStorefront();
        else otherwise(Value);
    }
}
