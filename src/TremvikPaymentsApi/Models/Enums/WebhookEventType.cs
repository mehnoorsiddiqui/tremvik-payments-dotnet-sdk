using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The type of event that occurred.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WebhookEventType>))]
public sealed class WebhookEventType : OpenStringEnum<WebhookEventType>
{
    private WebhookEventType(string value) : base(value)
    {
    }

    public static readonly WebhookEventType U002A = new("*");

    public static readonly WebhookEventType AccountCreated = new("account.created");

    public static readonly WebhookEventType AccountUpdated = new("account.updated");

    public static readonly WebhookEventType AccountDisconnected = new("account.disconnected");

    public static readonly WebhookEventType BalanceUpdated = new("balance.updated");

    public static readonly WebhookEventType BankAccountCreated = new("bankAccount.created");

    public static readonly WebhookEventType BankAccountUpdated = new("bankAccount.updated");

    public static readonly WebhookEventType BankAccountDeleted = new("bankAccount.deleted");

    public static readonly WebhookEventType CaptureUpdated = new("capture.updated");

    public static readonly WebhookEventType VoidCreated = new("void.created");

    public static readonly WebhookEventType VoidUpdated = new("void.updated");

    public static readonly WebhookEventType CardAutoUpdated = new("card.autoUpdated");

    public static readonly WebhookEventType FeatureRequested = new("feature.requested");

    public static readonly WebhookEventType FeatureUpdated = new("feature.updated");

    public static readonly WebhookEventType DisputeCreated = new("dispute.created");

    public static readonly WebhookEventType DisputeUpdated = new("dispute.updated");

    public static readonly WebhookEventType InvoiceCreated = new("invoice.created");

    public static readonly WebhookEventType InvoiceUpdated = new("invoice.updated");

    public static readonly WebhookEventType NetworkIdUpdated = new("networkId.updated");

    public static readonly WebhookEventType PaymentMethodEnabled = new("paymentMethod.enabled");

    public static readonly WebhookEventType PaymentMethodDisabled = new("paymentMethod.disabled");

    public static readonly WebhookEventType RefundCreated = new("refund.created");

    public static readonly WebhookEventType RefundUpdated = new("refund.updated");

    public static readonly WebhookEventType PrincipalCreated = new("principal.created");

    public static readonly WebhookEventType PrincipalUpdated = new("principal.updated");

    public static readonly WebhookEventType PrincipalDeleted = new("principal.deleted");

    public static readonly WebhookEventType RemitCreated = new("remit.created");

    public static readonly WebhookEventType RemitUpdated = new("remit.updated");

    public static readonly WebhookEventType ReaderAppCreated = new("readerApp.created");

    public static readonly WebhookEventType ReaderAppUpdated = new("readerApp.updated");

    public static readonly WebhookEventType TicketCreated = new("ticket.created");

    public static readonly WebhookEventType TicketUpdated = new("ticket.updated");

    public static readonly WebhookEventType TicketMessageAdded = new("ticket.messageAdded");

    public static readonly WebhookEventType PaymentCreated = new("payment.created");

    public static readonly WebhookEventType PaymentUpdated = new("payment.updated");

    public static readonly WebhookEventType PurseCreated = new("purse.created");

    public static readonly WebhookEventType PurseUpdated = new("purse.updated");

    public static readonly WebhookEventType PurseTransactionUpdated = new("purseTransaction.updated");

    public static readonly WebhookEventType BillingStatementCreated = new("billingStatement.created");

    public static readonly WebhookEventType AuthorizationExpiring = new("authorization.expiring");

    public static readonly WebhookEventType EventTest = new("event.test");

    public TResult Match<TResult>(Func<TResult> onU002A,
        Func<TResult> onAccountCreated,
        Func<TResult> onAccountUpdated,
        Func<TResult> onAccountDisconnected,
        Func<TResult> onBalanceUpdated,
        Func<TResult> onBankAccountCreated,
        Func<TResult> onBankAccountUpdated,
        Func<TResult> onBankAccountDeleted,
        Func<TResult> onCaptureUpdated,
        Func<TResult> onVoidCreated,
        Func<TResult> onVoidUpdated,
        Func<TResult> onCardAutoUpdated,
        Func<TResult> onFeatureRequested,
        Func<TResult> onFeatureUpdated,
        Func<TResult> onDisputeCreated,
        Func<TResult> onDisputeUpdated,
        Func<TResult> onInvoiceCreated,
        Func<TResult> onInvoiceUpdated,
        Func<TResult> onNetworkIdUpdated,
        Func<TResult> onPaymentMethodEnabled,
        Func<TResult> onPaymentMethodDisabled,
        Func<TResult> onRefundCreated,
        Func<TResult> onRefundUpdated,
        Func<TResult> onPrincipalCreated,
        Func<TResult> onPrincipalUpdated,
        Func<TResult> onPrincipalDeleted,
        Func<TResult> onRemitCreated,
        Func<TResult> onRemitUpdated,
        Func<TResult> onReaderAppCreated,
        Func<TResult> onReaderAppUpdated,
        Func<TResult> onTicketCreated,
        Func<TResult> onTicketUpdated,
        Func<TResult> onTicketMessageAdded,
        Func<TResult> onPaymentCreated,
        Func<TResult> onPaymentUpdated,
        Func<TResult> onPurseCreated,
        Func<TResult> onPurseUpdated,
        Func<TResult> onPurseTransactionUpdated,
        Func<TResult> onBillingStatementCreated,
        Func<TResult> onAuthorizationExpiring,
        Func<TResult> onEventTest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == U002A => onU002A(),
            _ when this == AccountCreated => onAccountCreated(),
            _ when this == AccountUpdated => onAccountUpdated(),
            _ when this == AccountDisconnected => onAccountDisconnected(),
            _ when this == BalanceUpdated => onBalanceUpdated(),
            _ when this == BankAccountCreated => onBankAccountCreated(),
            _ when this == BankAccountUpdated => onBankAccountUpdated(),
            _ when this == BankAccountDeleted => onBankAccountDeleted(),
            _ when this == CaptureUpdated => onCaptureUpdated(),
            _ when this == VoidCreated => onVoidCreated(),
            _ when this == VoidUpdated => onVoidUpdated(),
            _ when this == CardAutoUpdated => onCardAutoUpdated(),
            _ when this == FeatureRequested => onFeatureRequested(),
            _ when this == FeatureUpdated => onFeatureUpdated(),
            _ when this == DisputeCreated => onDisputeCreated(),
            _ when this == DisputeUpdated => onDisputeUpdated(),
            _ when this == InvoiceCreated => onInvoiceCreated(),
            _ when this == InvoiceUpdated => onInvoiceUpdated(),
            _ when this == NetworkIdUpdated => onNetworkIdUpdated(),
            _ when this == PaymentMethodEnabled => onPaymentMethodEnabled(),
            _ when this == PaymentMethodDisabled => onPaymentMethodDisabled(),
            _ when this == RefundCreated => onRefundCreated(),
            _ when this == RefundUpdated => onRefundUpdated(),
            _ when this == PrincipalCreated => onPrincipalCreated(),
            _ when this == PrincipalUpdated => onPrincipalUpdated(),
            _ when this == PrincipalDeleted => onPrincipalDeleted(),
            _ when this == RemitCreated => onRemitCreated(),
            _ when this == RemitUpdated => onRemitUpdated(),
            _ when this == ReaderAppCreated => onReaderAppCreated(),
            _ when this == ReaderAppUpdated => onReaderAppUpdated(),
            _ when this == TicketCreated => onTicketCreated(),
            _ when this == TicketUpdated => onTicketUpdated(),
            _ when this == TicketMessageAdded => onTicketMessageAdded(),
            _ when this == PaymentCreated => onPaymentCreated(),
            _ when this == PaymentUpdated => onPaymentUpdated(),
            _ when this == PurseCreated => onPurseCreated(),
            _ when this == PurseUpdated => onPurseUpdated(),
            _ when this == PurseTransactionUpdated => onPurseTransactionUpdated(),
            _ when this == BillingStatementCreated => onBillingStatementCreated(),
            _ when this == AuthorizationExpiring => onAuthorizationExpiring(),
            _ when this == EventTest => onEventTest(),
            _ => otherwise(Value)
        };

    public void Match(Action onU002A,
        Action onAccountCreated,
        Action onAccountUpdated,
        Action onAccountDisconnected,
        Action onBalanceUpdated,
        Action onBankAccountCreated,
        Action onBankAccountUpdated,
        Action onBankAccountDeleted,
        Action onCaptureUpdated,
        Action onVoidCreated,
        Action onVoidUpdated,
        Action onCardAutoUpdated,
        Action onFeatureRequested,
        Action onFeatureUpdated,
        Action onDisputeCreated,
        Action onDisputeUpdated,
        Action onInvoiceCreated,
        Action onInvoiceUpdated,
        Action onNetworkIdUpdated,
        Action onPaymentMethodEnabled,
        Action onPaymentMethodDisabled,
        Action onRefundCreated,
        Action onRefundUpdated,
        Action onPrincipalCreated,
        Action onPrincipalUpdated,
        Action onPrincipalDeleted,
        Action onRemitCreated,
        Action onRemitUpdated,
        Action onReaderAppCreated,
        Action onReaderAppUpdated,
        Action onTicketCreated,
        Action onTicketUpdated,
        Action onTicketMessageAdded,
        Action onPaymentCreated,
        Action onPaymentUpdated,
        Action onPurseCreated,
        Action onPurseUpdated,
        Action onPurseTransactionUpdated,
        Action onBillingStatementCreated,
        Action onAuthorizationExpiring,
        Action onEventTest,
        Action<string> otherwise)
    {
        if (this == U002A) onU002A();
        else if (this == AccountCreated) onAccountCreated();
        else if (this == AccountUpdated) onAccountUpdated();
        else if (this == AccountDisconnected) onAccountDisconnected();
        else if (this == BalanceUpdated) onBalanceUpdated();
        else if (this == BankAccountCreated) onBankAccountCreated();
        else if (this == BankAccountUpdated) onBankAccountUpdated();
        else if (this == BankAccountDeleted) onBankAccountDeleted();
        else if (this == CaptureUpdated) onCaptureUpdated();
        else if (this == VoidCreated) onVoidCreated();
        else if (this == VoidUpdated) onVoidUpdated();
        else if (this == CardAutoUpdated) onCardAutoUpdated();
        else if (this == FeatureRequested) onFeatureRequested();
        else if (this == FeatureUpdated) onFeatureUpdated();
        else if (this == DisputeCreated) onDisputeCreated();
        else if (this == DisputeUpdated) onDisputeUpdated();
        else if (this == InvoiceCreated) onInvoiceCreated();
        else if (this == InvoiceUpdated) onInvoiceUpdated();
        else if (this == NetworkIdUpdated) onNetworkIdUpdated();
        else if (this == PaymentMethodEnabled) onPaymentMethodEnabled();
        else if (this == PaymentMethodDisabled) onPaymentMethodDisabled();
        else if (this == RefundCreated) onRefundCreated();
        else if (this == RefundUpdated) onRefundUpdated();
        else if (this == PrincipalCreated) onPrincipalCreated();
        else if (this == PrincipalUpdated) onPrincipalUpdated();
        else if (this == PrincipalDeleted) onPrincipalDeleted();
        else if (this == RemitCreated) onRemitCreated();
        else if (this == RemitUpdated) onRemitUpdated();
        else if (this == ReaderAppCreated) onReaderAppCreated();
        else if (this == ReaderAppUpdated) onReaderAppUpdated();
        else if (this == TicketCreated) onTicketCreated();
        else if (this == TicketUpdated) onTicketUpdated();
        else if (this == TicketMessageAdded) onTicketMessageAdded();
        else if (this == PaymentCreated) onPaymentCreated();
        else if (this == PaymentUpdated) onPaymentUpdated();
        else if (this == PurseCreated) onPurseCreated();
        else if (this == PurseUpdated) onPurseUpdated();
        else if (this == PurseTransactionUpdated) onPurseTransactionUpdated();
        else if (this == BillingStatementCreated) onBillingStatementCreated();
        else if (this == AuthorizationExpiring) onAuthorizationExpiring();
        else if (this == EventTest) onEventTest();
        else otherwise(Value);
    }
}
