using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Tremvik account features.
/// <para>
/// <b>Deprecated features</b>
/// </para>
/// <para>
/// The <c>disburse</c>, <c>receive</c>, and <c>purse</c> feature IDs are deprecated. Request granular features instead (for example, <c>disburse:ach</c>, <c>receive:card</c>, or <c>purse:balance</c>). Deprecated values will be removed in a future API version.
/// </para>
/// <para>
///
/// </para>
/// <para>
/// The <c>live-app</c>, <c>platform:live-app</c>, and / or <c>platform:purse-payments</c> features might appear in the list for your Partner account. These are read-only features that Tremvik requests. These features remain active with your account and require no additional action.
/// </para>
/// <para>
/// The <c>platform:stored-funds</c> feature might appear in the list for accounts enrolled in Stored funds. This is a read-only feature that Tremvik requests. It requires no additional action.
/// </para>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FeatureId>))]
public sealed class FeatureId : OpenStringEnum<FeatureId>
{
    private FeatureId(string value) : base(value)
    {
    }

    public static readonly FeatureId Payments = new("payments");

    public static readonly FeatureId Disburse = new("disburse");

    public static readonly FeatureId DisburseCardCredit = new("disburse:card-credit");

    public static readonly FeatureId DeliveryCardCredit = new("delivery:card-credit");

    public static readonly FeatureId DisburseAch = new("disburse:ach");

    public static readonly FeatureId DisburseRealtime = new("disburse:realtime");

    public static readonly FeatureId DisburseExpressBank = new("disburse:express-bank");

    public static readonly FeatureId DisburseWire = new("disburse:wire");

    public static readonly FeatureId Receive = new("receive");

    public static readonly FeatureId ReceiveCard = new("receive:card");

    public static readonly FeatureId DeliveryCardDebit = new("delivery:card-debit");

    public static readonly FeatureId ReceiveAch = new("receive:ach");

    public static readonly FeatureId Purse = new("purse");

    public static readonly FeatureId PurseBalance = new("purse:balance");

    public static readonly FeatureId CardProgram = new("card-program");

    public static readonly FeatureId CardProgramCardholder = new("card-program:cardholder");

    public static readonly FeatureId LiveApp = new("live-app");

    public static readonly FeatureId PlatformLiveApp = new("platform:live-app");

    public static readonly FeatureId PlatformPursePayments = new("platform:purse-payments");

    public static readonly FeatureId PlatformStoredFunds = new("platform:stored-funds");

    public TResult Match<TResult>(Func<TResult> onPayments,
        Func<TResult> onDisburse,
        Func<TResult> onDisburseCardCredit,
        Func<TResult> onDeliveryCardCredit,
        Func<TResult> onDisburseAch,
        Func<TResult> onDisburseRealtime,
        Func<TResult> onDisburseExpressBank,
        Func<TResult> onDisburseWire,
        Func<TResult> onReceive,
        Func<TResult> onReceiveCard,
        Func<TResult> onDeliveryCardDebit,
        Func<TResult> onReceiveAch,
        Func<TResult> onPurse,
        Func<TResult> onPurseBalance,
        Func<TResult> onCardProgram,
        Func<TResult> onCardProgramCardholder,
        Func<TResult> onLiveApp,
        Func<TResult> onPlatformLiveApp,
        Func<TResult> onPlatformPursePayments,
        Func<TResult> onPlatformStoredFunds,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Payments => onPayments(),
            _ when this == Disburse => onDisburse(),
            _ when this == DisburseCardCredit => onDisburseCardCredit(),
            _ when this == DeliveryCardCredit => onDeliveryCardCredit(),
            _ when this == DisburseAch => onDisburseAch(),
            _ when this == DisburseRealtime => onDisburseRealtime(),
            _ when this == DisburseExpressBank => onDisburseExpressBank(),
            _ when this == DisburseWire => onDisburseWire(),
            _ when this == Receive => onReceive(),
            _ when this == ReceiveCard => onReceiveCard(),
            _ when this == DeliveryCardDebit => onDeliveryCardDebit(),
            _ when this == ReceiveAch => onReceiveAch(),
            _ when this == Purse => onPurse(),
            _ when this == PurseBalance => onPurseBalance(),
            _ when this == CardProgram => onCardProgram(),
            _ when this == CardProgramCardholder => onCardProgramCardholder(),
            _ when this == LiveApp => onLiveApp(),
            _ when this == PlatformLiveApp => onPlatformLiveApp(),
            _ when this == PlatformPursePayments => onPlatformPursePayments(),
            _ when this == PlatformStoredFunds => onPlatformStoredFunds(),
            _ => otherwise(Value)
        };

    public void Match(Action onPayments,
        Action onDisburse,
        Action onDisburseCardCredit,
        Action onDeliveryCardCredit,
        Action onDisburseAch,
        Action onDisburseRealtime,
        Action onDisburseExpressBank,
        Action onDisburseWire,
        Action onReceive,
        Action onReceiveCard,
        Action onDeliveryCardDebit,
        Action onReceiveAch,
        Action onPurse,
        Action onPurseBalance,
        Action onCardProgram,
        Action onCardProgramCardholder,
        Action onLiveApp,
        Action onPlatformLiveApp,
        Action onPlatformPursePayments,
        Action onPlatformStoredFunds,
        Action<string> otherwise)
    {
        if (this == Payments) onPayments();
        else if (this == Disburse) onDisburse();
        else if (this == DisburseCardCredit) onDisburseCardCredit();
        else if (this == DeliveryCardCredit) onDeliveryCardCredit();
        else if (this == DisburseAch) onDisburseAch();
        else if (this == DisburseRealtime) onDisburseRealtime();
        else if (this == DisburseExpressBank) onDisburseExpressBank();
        else if (this == DisburseWire) onDisburseWire();
        else if (this == Receive) onReceive();
        else if (this == ReceiveCard) onReceiveCard();
        else if (this == DeliveryCardDebit) onDeliveryCardDebit();
        else if (this == ReceiveAch) onReceiveAch();
        else if (this == Purse) onPurse();
        else if (this == PurseBalance) onPurseBalance();
        else if (this == CardProgram) onCardProgram();
        else if (this == CardProgramCardholder) onCardProgramCardholder();
        else if (this == LiveApp) onLiveApp();
        else if (this == PlatformLiveApp) onPlatformLiveApp();
        else if (this == PlatformPursePayments) onPlatformPursePayments();
        else if (this == PlatformStoredFunds) onPlatformStoredFunds();
        else otherwise(Value);
    }
}
