using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.AnyOf;

/// <summary>
/// The data for the webhook event. The contents are based on the event type.
/// </summary>
[JsonConverter(typeof(WebhookDataConverter))]
public record WebhookData
{
    private readonly Optional<WebhookDataDisputeCreated> _webhookDataDisputeCreatedValue;

    private readonly Optional<WebhookDataDisputeUpdated> _webhookDataDisputeUpdatedValue;

    private readonly Optional<WebhookDataPaymentUpdated> _webhookDataPaymentUpdatedValue;

    private readonly Optional<WebhookDataBankAccountUpdated> _webhookDataBankAccountUpdatedValue;

    private readonly Optional<WebhookDataCaptureUpdated> _webhookDataCaptureUpdatedValue;

    private readonly Optional<WebhookDataRefundUpdated> _webhookDataRefundUpdatedValue;

    private readonly Optional<WebhookDataRemitUpdated> _webhookDataRemitUpdatedValue;

    private readonly Optional<WebhookDataPurseTransactionUpdated> _webhookDataPurseTransactionUpdatedValue;

    private readonly Optional<WebhookDataAuthorizationExpiring> _webhookDataAuthorizationExpiringValue;

    private readonly Optional<WebhookDataBankAccountCreated> _webhookDataBankAccountCreatedValue;

    private readonly Optional<WebhookDataBankAccountDeleted> _webhookDataBankAccountDeletedValue;

    private readonly Optional<WebhookDataVoidCreated> _webhookDataVoidCreatedValue;

    private readonly Optional<WebhookDataVoidUpdated> _webhookDataVoidUpdatedValue;

    private readonly Optional<WebhookDataCardAutoUpdated> _webhookDataCardAutoUpdatedValue;

    private readonly Optional<WebhookDataFeatureUpdated> _webhookDataFeatureUpdatedValue;

    private readonly Optional<WebhookDataInvoiceUpdated> _webhookDataInvoiceUpdatedValue;

    private readonly Optional<WebhookDataPaymentMethodEnabled> _webhookDataPaymentMethodEnabledValue;

    private readonly Optional<WebhookDataPaymentMethodDisabled> _webhookDataPaymentMethodDisabledValue;

    private readonly Optional<WebhookDataRefundCreated> _webhookDataRefundCreatedValue;

    private readonly Optional<WebhookDataRemitCreated> _webhookDataRemitCreatedValue;

    private readonly Optional<WebhookDataTicketUpdated> _webhookDataTicketUpdatedValue;

    private readonly Optional<WebhookDataPaymentCreated> _webhookDataPaymentCreatedValue;

    private readonly Optional<WebhookDataPurseUpdated> _webhookDataPurseUpdatedValue;

    private readonly Optional<WebhookDataBalanceUpdated> _webhookDataBalanceUpdatedValue;

    private readonly Optional<WebhookDataFeatureRequested> _webhookDataFeatureRequestedValue;

    private readonly Optional<WebhookDataInvoiceCreated> _webhookDataInvoiceCreatedValue;

    private readonly Optional<WebhookDataPrincipalCreated> _webhookDataPrincipalCreatedValue;

    private readonly Optional<WebhookDataPrincipalUpdated> _webhookDataPrincipalUpdatedValue;

    private readonly Optional<WebhookDataPrincipalDisabled> _webhookDataPrincipalDisabledValue;

    private readonly Optional<WebhookDataReaderAppCreated> _webhookDataReaderAppCreatedValue;

    private readonly Optional<WebhookDataReaderAppUpdated> _webhookDataReaderAppUpdatedValue;

    private readonly Optional<WebhookDataTicketCreated> _webhookDataTicketCreatedValue;

    private readonly Optional<WebhookDataTicketMessageAdded> _webhookDataTicketMessageAddedValue;

    private readonly Optional<WebhookDataPurseCreated> _webhookDataPurseCreatedValue;

    private readonly Optional<WebhookBillingStatementCreated> _webhookBillingStatementCreatedValue;

    private readonly Optional<WebhookDataAccountCreated> _webhookDataAccountCreatedValue;

    private readonly Optional<WebhookDataAccountUpdated> _webhookDataAccountUpdatedValue;

    private readonly Optional<WebhookDataAccountDisconnected> _webhookDataAccountDisconnectedValue;

    private readonly Optional<WebhookDataNetworkIdUpdated> _webhookDataNetworkIdUpdatedValue;

    private readonly Optional<WebhookDataEventTest> _webhookDataEventTestValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private WebhookData(Optional<WebhookDataDisputeCreated> webhookDataDisputeCreatedValue,
        Optional<WebhookDataDisputeUpdated> webhookDataDisputeUpdatedValue,
        Optional<WebhookDataPaymentUpdated> webhookDataPaymentUpdatedValue,
        Optional<WebhookDataBankAccountUpdated> webhookDataBankAccountUpdatedValue,
        Optional<WebhookDataCaptureUpdated> webhookDataCaptureUpdatedValue,
        Optional<WebhookDataRefundUpdated> webhookDataRefundUpdatedValue,
        Optional<WebhookDataRemitUpdated> webhookDataRemitUpdatedValue,
        Optional<WebhookDataPurseTransactionUpdated> webhookDataPurseTransactionUpdatedValue,
        Optional<WebhookDataAuthorizationExpiring> webhookDataAuthorizationExpiringValue,
        Optional<WebhookDataBankAccountCreated> webhookDataBankAccountCreatedValue,
        Optional<WebhookDataBankAccountDeleted> webhookDataBankAccountDeletedValue,
        Optional<WebhookDataVoidCreated> webhookDataVoidCreatedValue,
        Optional<WebhookDataVoidUpdated> webhookDataVoidUpdatedValue,
        Optional<WebhookDataCardAutoUpdated> webhookDataCardAutoUpdatedValue,
        Optional<WebhookDataFeatureUpdated> webhookDataFeatureUpdatedValue,
        Optional<WebhookDataInvoiceUpdated> webhookDataInvoiceUpdatedValue,
        Optional<WebhookDataPaymentMethodEnabled> webhookDataPaymentMethodEnabledValue,
        Optional<WebhookDataPaymentMethodDisabled> webhookDataPaymentMethodDisabledValue,
        Optional<WebhookDataRefundCreated> webhookDataRefundCreatedValue,
        Optional<WebhookDataRemitCreated> webhookDataRemitCreatedValue,
        Optional<WebhookDataTicketUpdated> webhookDataTicketUpdatedValue,
        Optional<WebhookDataPaymentCreated> webhookDataPaymentCreatedValue,
        Optional<WebhookDataPurseUpdated> webhookDataPurseUpdatedValue,
        Optional<WebhookDataBalanceUpdated> webhookDataBalanceUpdatedValue,
        Optional<WebhookDataFeatureRequested> webhookDataFeatureRequestedValue,
        Optional<WebhookDataInvoiceCreated> webhookDataInvoiceCreatedValue,
        Optional<WebhookDataPrincipalCreated> webhookDataPrincipalCreatedValue,
        Optional<WebhookDataPrincipalUpdated> webhookDataPrincipalUpdatedValue,
        Optional<WebhookDataPrincipalDisabled> webhookDataPrincipalDisabledValue,
        Optional<WebhookDataReaderAppCreated> webhookDataReaderAppCreatedValue,
        Optional<WebhookDataReaderAppUpdated> webhookDataReaderAppUpdatedValue,
        Optional<WebhookDataTicketCreated> webhookDataTicketCreatedValue,
        Optional<WebhookDataTicketMessageAdded> webhookDataTicketMessageAddedValue,
        Optional<WebhookDataPurseCreated> webhookDataPurseCreatedValue,
        Optional<WebhookBillingStatementCreated> webhookBillingStatementCreatedValue,
        Optional<WebhookDataAccountCreated> webhookDataAccountCreatedValue,
        Optional<WebhookDataAccountUpdated> webhookDataAccountUpdatedValue,
        Optional<WebhookDataAccountDisconnected> webhookDataAccountDisconnectedValue,
        Optional<WebhookDataNetworkIdUpdated> webhookDataNetworkIdUpdatedValue,
        Optional<WebhookDataEventTest> webhookDataEventTestValue,
        Optional<UnknownArm> unknownValue)
    {
        _webhookDataDisputeCreatedValue = webhookDataDisputeCreatedValue;
        _webhookDataDisputeUpdatedValue = webhookDataDisputeUpdatedValue;
        _webhookDataPaymentUpdatedValue = webhookDataPaymentUpdatedValue;
        _webhookDataBankAccountUpdatedValue = webhookDataBankAccountUpdatedValue;
        _webhookDataCaptureUpdatedValue = webhookDataCaptureUpdatedValue;
        _webhookDataRefundUpdatedValue = webhookDataRefundUpdatedValue;
        _webhookDataRemitUpdatedValue = webhookDataRemitUpdatedValue;
        _webhookDataPurseTransactionUpdatedValue = webhookDataPurseTransactionUpdatedValue;
        _webhookDataAuthorizationExpiringValue = webhookDataAuthorizationExpiringValue;
        _webhookDataBankAccountCreatedValue = webhookDataBankAccountCreatedValue;
        _webhookDataBankAccountDeletedValue = webhookDataBankAccountDeletedValue;
        _webhookDataVoidCreatedValue = webhookDataVoidCreatedValue;
        _webhookDataVoidUpdatedValue = webhookDataVoidUpdatedValue;
        _webhookDataCardAutoUpdatedValue = webhookDataCardAutoUpdatedValue;
        _webhookDataFeatureUpdatedValue = webhookDataFeatureUpdatedValue;
        _webhookDataInvoiceUpdatedValue = webhookDataInvoiceUpdatedValue;
        _webhookDataPaymentMethodEnabledValue = webhookDataPaymentMethodEnabledValue;
        _webhookDataPaymentMethodDisabledValue = webhookDataPaymentMethodDisabledValue;
        _webhookDataRefundCreatedValue = webhookDataRefundCreatedValue;
        _webhookDataRemitCreatedValue = webhookDataRemitCreatedValue;
        _webhookDataTicketUpdatedValue = webhookDataTicketUpdatedValue;
        _webhookDataPaymentCreatedValue = webhookDataPaymentCreatedValue;
        _webhookDataPurseUpdatedValue = webhookDataPurseUpdatedValue;
        _webhookDataBalanceUpdatedValue = webhookDataBalanceUpdatedValue;
        _webhookDataFeatureRequestedValue = webhookDataFeatureRequestedValue;
        _webhookDataInvoiceCreatedValue = webhookDataInvoiceCreatedValue;
        _webhookDataPrincipalCreatedValue = webhookDataPrincipalCreatedValue;
        _webhookDataPrincipalUpdatedValue = webhookDataPrincipalUpdatedValue;
        _webhookDataPrincipalDisabledValue = webhookDataPrincipalDisabledValue;
        _webhookDataReaderAppCreatedValue = webhookDataReaderAppCreatedValue;
        _webhookDataReaderAppUpdatedValue = webhookDataReaderAppUpdatedValue;
        _webhookDataTicketCreatedValue = webhookDataTicketCreatedValue;
        _webhookDataTicketMessageAddedValue = webhookDataTicketMessageAddedValue;
        _webhookDataPurseCreatedValue = webhookDataPurseCreatedValue;
        _webhookBillingStatementCreatedValue = webhookBillingStatementCreatedValue;
        _webhookDataAccountCreatedValue = webhookDataAccountCreatedValue;
        _webhookDataAccountUpdatedValue = webhookDataAccountUpdatedValue;
        _webhookDataAccountDisconnectedValue = webhookDataAccountDisconnectedValue;
        _webhookDataNetworkIdUpdatedValue = webhookDataNetworkIdUpdatedValue;
        _webhookDataEventTestValue = webhookDataEventTestValue;
        _unknownValue = unknownValue;
    }

    public static WebhookData WebhookDataDisputeCreated(WebhookDataDisputeCreated value) =>
        new(
            Optional<WebhookDataDisputeCreated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataDisputeUpdated(WebhookDataDisputeUpdated value) =>
        new(
            default,
            Optional<WebhookDataDisputeUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataPaymentUpdated(WebhookDataPaymentUpdated value) =>
        new(
            default,
            default,
            Optional<WebhookDataPaymentUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataBankAccountUpdated(WebhookDataBankAccountUpdated value) =>
        new(
            default,
            default,
            default,
            Optional<WebhookDataBankAccountUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataCaptureUpdated(WebhookDataCaptureUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<WebhookDataCaptureUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataRefundUpdated(WebhookDataRefundUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataRefundUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataRemitUpdated(WebhookDataRemitUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataRemitUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataPurseTransactionUpdated(WebhookDataPurseTransactionUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataPurseTransactionUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataAuthorizationExpiring(WebhookDataAuthorizationExpiring value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataAuthorizationExpiring>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataBankAccountCreated(WebhookDataBankAccountCreated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataBankAccountCreated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataBankAccountDeleted(WebhookDataBankAccountDeleted value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataBankAccountDeleted>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataVoidCreated(WebhookDataVoidCreated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataVoidCreated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataVoidUpdated(WebhookDataVoidUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataVoidUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataCardAutoUpdated(WebhookDataCardAutoUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataCardAutoUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataFeatureUpdated(WebhookDataFeatureUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataFeatureUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataInvoiceUpdated(WebhookDataInvoiceUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataInvoiceUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataPaymentMethodEnabled(WebhookDataPaymentMethodEnabled value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataPaymentMethodEnabled>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataPaymentMethodDisabled(WebhookDataPaymentMethodDisabled value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataPaymentMethodDisabled>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataRefundCreated(WebhookDataRefundCreated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataRefundCreated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataRemitCreated(WebhookDataRemitCreated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataRemitCreated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataTicketUpdated(WebhookDataTicketUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataTicketUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataPaymentCreated(WebhookDataPaymentCreated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataPaymentCreated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataPurseUpdated(WebhookDataPurseUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataPurseUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataBalanceUpdated(WebhookDataBalanceUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataBalanceUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataFeatureRequested(WebhookDataFeatureRequested value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataFeatureRequested>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataInvoiceCreated(WebhookDataInvoiceCreated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataInvoiceCreated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataPrincipalCreated(WebhookDataPrincipalCreated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataPrincipalCreated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataPrincipalUpdated(WebhookDataPrincipalUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataPrincipalUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataPrincipalDisabled(WebhookDataPrincipalDisabled value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataPrincipalDisabled>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataReaderAppCreated(WebhookDataReaderAppCreated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataReaderAppCreated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataReaderAppUpdated(WebhookDataReaderAppUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataReaderAppUpdated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataTicketCreated(WebhookDataTicketCreated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataTicketCreated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataTicketMessageAdded(WebhookDataTicketMessageAdded value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataTicketMessageAdded>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataPurseCreated(WebhookDataPurseCreated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataPurseCreated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookBillingStatementCreated(WebhookBillingStatementCreated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookBillingStatementCreated>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataAccountCreated(WebhookDataAccountCreated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataAccountCreated>.Some(value),
            default,
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataAccountUpdated(WebhookDataAccountUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataAccountUpdated>.Some(value),
            default,
            default,
            default,
            default);

    public static WebhookData WebhookDataAccountDisconnected(WebhookDataAccountDisconnected value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataAccountDisconnected>.Some(value),
            default,
            default,
            default);

    public static WebhookData WebhookDataNetworkIdUpdated(WebhookDataNetworkIdUpdated value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataNetworkIdUpdated>.Some(value),
            default,
            default);

    public static WebhookData WebhookDataEventTest(WebhookDataEventTest value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<WebhookDataEventTest>.Some(value),
            default);

    internal static WebhookData Unknown(JsonElement value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetWebhookDataDisputeCreated([NotNullWhen(true)] out WebhookDataDisputeCreated? value) =>
        _webhookDataDisputeCreatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataDisputeUpdated([NotNullWhen(true)] out WebhookDataDisputeUpdated? value) =>
        _webhookDataDisputeUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataPaymentUpdated([NotNullWhen(true)] out WebhookDataPaymentUpdated? value) =>
        _webhookDataPaymentUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataBankAccountUpdated([NotNullWhen(true)] out WebhookDataBankAccountUpdated? value) =>
        _webhookDataBankAccountUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataCaptureUpdated([NotNullWhen(true)] out WebhookDataCaptureUpdated? value) =>
        _webhookDataCaptureUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataRefundUpdated([NotNullWhen(true)] out WebhookDataRefundUpdated? value) =>
        _webhookDataRefundUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataRemitUpdated([NotNullWhen(true)] out WebhookDataRemitUpdated? value) =>
        _webhookDataRemitUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataPurseTransactionUpdated([NotNullWhen(true)] out WebhookDataPurseTransactionUpdated? value) =>
        _webhookDataPurseTransactionUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataAuthorizationExpiring([NotNullWhen(true)] out WebhookDataAuthorizationExpiring? value) =>
        _webhookDataAuthorizationExpiringValue.TryGetValue(out value);

    public bool TryGetWebhookDataBankAccountCreated([NotNullWhen(true)] out WebhookDataBankAccountCreated? value) =>
        _webhookDataBankAccountCreatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataBankAccountDeleted([NotNullWhen(true)] out WebhookDataBankAccountDeleted? value) =>
        _webhookDataBankAccountDeletedValue.TryGetValue(out value);

    public bool TryGetWebhookDataVoidCreated([NotNullWhen(true)] out WebhookDataVoidCreated? value) =>
        _webhookDataVoidCreatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataVoidUpdated([NotNullWhen(true)] out WebhookDataVoidUpdated? value) =>
        _webhookDataVoidUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataCardAutoUpdated([NotNullWhen(true)] out WebhookDataCardAutoUpdated? value) =>
        _webhookDataCardAutoUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataFeatureUpdated([NotNullWhen(true)] out WebhookDataFeatureUpdated? value) =>
        _webhookDataFeatureUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataInvoiceUpdated([NotNullWhen(true)] out WebhookDataInvoiceUpdated? value) =>
        _webhookDataInvoiceUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataPaymentMethodEnabled([NotNullWhen(true)] out WebhookDataPaymentMethodEnabled? value) =>
        _webhookDataPaymentMethodEnabledValue.TryGetValue(out value);

    public bool TryGetWebhookDataPaymentMethodDisabled([NotNullWhen(true)] out WebhookDataPaymentMethodDisabled? value) =>
        _webhookDataPaymentMethodDisabledValue.TryGetValue(out value);

    public bool TryGetWebhookDataRefundCreated([NotNullWhen(true)] out WebhookDataRefundCreated? value) =>
        _webhookDataRefundCreatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataRemitCreated([NotNullWhen(true)] out WebhookDataRemitCreated? value) =>
        _webhookDataRemitCreatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataTicketUpdated([NotNullWhen(true)] out WebhookDataTicketUpdated? value) =>
        _webhookDataTicketUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataPaymentCreated([NotNullWhen(true)] out WebhookDataPaymentCreated? value) =>
        _webhookDataPaymentCreatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataPurseUpdated([NotNullWhen(true)] out WebhookDataPurseUpdated? value) =>
        _webhookDataPurseUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataBalanceUpdated([NotNullWhen(true)] out WebhookDataBalanceUpdated? value) =>
        _webhookDataBalanceUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataFeatureRequested([NotNullWhen(true)] out WebhookDataFeatureRequested? value) =>
        _webhookDataFeatureRequestedValue.TryGetValue(out value);

    public bool TryGetWebhookDataInvoiceCreated([NotNullWhen(true)] out WebhookDataInvoiceCreated? value) =>
        _webhookDataInvoiceCreatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataPrincipalCreated([NotNullWhen(true)] out WebhookDataPrincipalCreated? value) =>
        _webhookDataPrincipalCreatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataPrincipalUpdated([NotNullWhen(true)] out WebhookDataPrincipalUpdated? value) =>
        _webhookDataPrincipalUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataPrincipalDisabled([NotNullWhen(true)] out WebhookDataPrincipalDisabled? value) =>
        _webhookDataPrincipalDisabledValue.TryGetValue(out value);

    public bool TryGetWebhookDataReaderAppCreated([NotNullWhen(true)] out WebhookDataReaderAppCreated? value) =>
        _webhookDataReaderAppCreatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataReaderAppUpdated([NotNullWhen(true)] out WebhookDataReaderAppUpdated? value) =>
        _webhookDataReaderAppUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataTicketCreated([NotNullWhen(true)] out WebhookDataTicketCreated? value) =>
        _webhookDataTicketCreatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataTicketMessageAdded([NotNullWhen(true)] out WebhookDataTicketMessageAdded? value) =>
        _webhookDataTicketMessageAddedValue.TryGetValue(out value);

    public bool TryGetWebhookDataPurseCreated([NotNullWhen(true)] out WebhookDataPurseCreated? value) =>
        _webhookDataPurseCreatedValue.TryGetValue(out value);

    public bool TryGetWebhookBillingStatementCreated([NotNullWhen(true)] out WebhookBillingStatementCreated? value) =>
        _webhookBillingStatementCreatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataAccountCreated([NotNullWhen(true)] out WebhookDataAccountCreated? value) =>
        _webhookDataAccountCreatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataAccountUpdated([NotNullWhen(true)] out WebhookDataAccountUpdated? value) =>
        _webhookDataAccountUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataAccountDisconnected([NotNullWhen(true)] out WebhookDataAccountDisconnected? value) =>
        _webhookDataAccountDisconnectedValue.TryGetValue(out value);

    public bool TryGetWebhookDataNetworkIdUpdated([NotNullWhen(true)] out WebhookDataNetworkIdUpdated? value) =>
        _webhookDataNetworkIdUpdatedValue.TryGetValue(out value);

    public bool TryGetWebhookDataEventTest([NotNullWhen(true)] out WebhookDataEventTest? value) =>
        _webhookDataEventTestValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator WebhookData(WebhookDataDisputeCreated value) => WebhookDataDisputeCreated(value);

    public static implicit operator WebhookData(WebhookDataDisputeUpdated value) => WebhookDataDisputeUpdated(value);

    public static implicit operator WebhookData(WebhookDataPaymentUpdated value) => WebhookDataPaymentUpdated(value);

    public static implicit operator WebhookData(WebhookDataBankAccountUpdated value) =>
        WebhookDataBankAccountUpdated(value);

    public static implicit operator WebhookData(WebhookDataCaptureUpdated value) => WebhookDataCaptureUpdated(value);

    public static implicit operator WebhookData(WebhookDataRefundUpdated value) => WebhookDataRefundUpdated(value);

    public static implicit operator WebhookData(WebhookDataRemitUpdated value) => WebhookDataRemitUpdated(value);

    public static implicit operator WebhookData(WebhookDataPurseTransactionUpdated value) =>
        WebhookDataPurseTransactionUpdated(value);

    public static implicit operator WebhookData(WebhookDataAuthorizationExpiring value) =>
        WebhookDataAuthorizationExpiring(value);

    public static implicit operator WebhookData(WebhookDataBankAccountCreated value) =>
        WebhookDataBankAccountCreated(value);

    public static implicit operator WebhookData(WebhookDataBankAccountDeleted value) =>
        WebhookDataBankAccountDeleted(value);

    public static implicit operator WebhookData(WebhookDataVoidCreated value) => WebhookDataVoidCreated(value);

    public static implicit operator WebhookData(WebhookDataVoidUpdated value) => WebhookDataVoidUpdated(value);

    public static implicit operator WebhookData(WebhookDataCardAutoUpdated value) => WebhookDataCardAutoUpdated(value);

    public static implicit operator WebhookData(WebhookDataFeatureUpdated value) => WebhookDataFeatureUpdated(value);

    public static implicit operator WebhookData(WebhookDataInvoiceUpdated value) => WebhookDataInvoiceUpdated(value);

    public static implicit operator WebhookData(WebhookDataPaymentMethodEnabled value) =>
        WebhookDataPaymentMethodEnabled(value);

    public static implicit operator WebhookData(WebhookDataPaymentMethodDisabled value) =>
        WebhookDataPaymentMethodDisabled(value);

    public static implicit operator WebhookData(WebhookDataRefundCreated value) => WebhookDataRefundCreated(value);

    public static implicit operator WebhookData(WebhookDataRemitCreated value) => WebhookDataRemitCreated(value);

    public static implicit operator WebhookData(WebhookDataTicketUpdated value) => WebhookDataTicketUpdated(value);

    public static implicit operator WebhookData(WebhookDataPaymentCreated value) => WebhookDataPaymentCreated(value);

    public static implicit operator WebhookData(WebhookDataPurseUpdated value) => WebhookDataPurseUpdated(value);

    public static implicit operator WebhookData(WebhookDataBalanceUpdated value) => WebhookDataBalanceUpdated(value);

    public static implicit operator WebhookData(WebhookDataFeatureRequested value) =>
        WebhookDataFeatureRequested(value);

    public static implicit operator WebhookData(WebhookDataInvoiceCreated value) => WebhookDataInvoiceCreated(value);

    public static implicit operator WebhookData(WebhookDataPrincipalCreated value) =>
        WebhookDataPrincipalCreated(value);

    public static implicit operator WebhookData(WebhookDataPrincipalUpdated value) =>
        WebhookDataPrincipalUpdated(value);

    public static implicit operator WebhookData(WebhookDataPrincipalDisabled value) =>
        WebhookDataPrincipalDisabled(value);

    public static implicit operator WebhookData(WebhookDataReaderAppCreated value) =>
        WebhookDataReaderAppCreated(value);

    public static implicit operator WebhookData(WebhookDataReaderAppUpdated value) =>
        WebhookDataReaderAppUpdated(value);

    public static implicit operator WebhookData(WebhookDataTicketCreated value) => WebhookDataTicketCreated(value);

    public static implicit operator WebhookData(WebhookDataTicketMessageAdded value) =>
        WebhookDataTicketMessageAdded(value);

    public static implicit operator WebhookData(WebhookDataPurseCreated value) => WebhookDataPurseCreated(value);

    public static implicit operator WebhookData(WebhookBillingStatementCreated value) =>
        WebhookBillingStatementCreated(value);

    public static implicit operator WebhookData(WebhookDataAccountCreated value) => WebhookDataAccountCreated(value);

    public static implicit operator WebhookData(WebhookDataAccountUpdated value) => WebhookDataAccountUpdated(value);

    public static implicit operator WebhookData(WebhookDataAccountDisconnected value) =>
        WebhookDataAccountDisconnected(value);

    public static implicit operator WebhookData(WebhookDataNetworkIdUpdated value) =>
        WebhookDataNetworkIdUpdated(value);

    public static implicit operator WebhookData(WebhookDataEventTest value) => WebhookDataEventTest(value);

    public TResult Match<TResult>(Func<WebhookDataDisputeCreated, TResult> onWebhookDataDisputeCreated,
        Func<WebhookDataDisputeUpdated, TResult> onWebhookDataDisputeUpdated,
        Func<WebhookDataPaymentUpdated, TResult> onWebhookDataPaymentUpdated,
        Func<WebhookDataBankAccountUpdated, TResult> onWebhookDataBankAccountUpdated,
        Func<WebhookDataCaptureUpdated, TResult> onWebhookDataCaptureUpdated,
        Func<WebhookDataRefundUpdated, TResult> onWebhookDataRefundUpdated,
        Func<WebhookDataRemitUpdated, TResult> onWebhookDataRemitUpdated,
        Func<WebhookDataPurseTransactionUpdated, TResult> onWebhookDataPurseTransactionUpdated,
        Func<WebhookDataAuthorizationExpiring, TResult> onWebhookDataAuthorizationExpiring,
        Func<WebhookDataBankAccountCreated, TResult> onWebhookDataBankAccountCreated,
        Func<WebhookDataBankAccountDeleted, TResult> onWebhookDataBankAccountDeleted,
        Func<WebhookDataVoidCreated, TResult> onWebhookDataVoidCreated,
        Func<WebhookDataVoidUpdated, TResult> onWebhookDataVoidUpdated,
        Func<WebhookDataCardAutoUpdated, TResult> onWebhookDataCardAutoUpdated,
        Func<WebhookDataFeatureUpdated, TResult> onWebhookDataFeatureUpdated,
        Func<WebhookDataInvoiceUpdated, TResult> onWebhookDataInvoiceUpdated,
        Func<WebhookDataPaymentMethodEnabled, TResult> onWebhookDataPaymentMethodEnabled,
        Func<WebhookDataPaymentMethodDisabled, TResult> onWebhookDataPaymentMethodDisabled,
        Func<WebhookDataRefundCreated, TResult> onWebhookDataRefundCreated,
        Func<WebhookDataRemitCreated, TResult> onWebhookDataRemitCreated,
        Func<WebhookDataTicketUpdated, TResult> onWebhookDataTicketUpdated,
        Func<WebhookDataPaymentCreated, TResult> onWebhookDataPaymentCreated,
        Func<WebhookDataPurseUpdated, TResult> onWebhookDataPurseUpdated,
        Func<WebhookDataBalanceUpdated, TResult> onWebhookDataBalanceUpdated,
        Func<WebhookDataFeatureRequested, TResult> onWebhookDataFeatureRequested,
        Func<WebhookDataInvoiceCreated, TResult> onWebhookDataInvoiceCreated,
        Func<WebhookDataPrincipalCreated, TResult> onWebhookDataPrincipalCreated,
        Func<WebhookDataPrincipalUpdated, TResult> onWebhookDataPrincipalUpdated,
        Func<WebhookDataPrincipalDisabled, TResult> onWebhookDataPrincipalDisabled,
        Func<WebhookDataReaderAppCreated, TResult> onWebhookDataReaderAppCreated,
        Func<WebhookDataReaderAppUpdated, TResult> onWebhookDataReaderAppUpdated,
        Func<WebhookDataTicketCreated, TResult> onWebhookDataTicketCreated,
        Func<WebhookDataTicketMessageAdded, TResult> onWebhookDataTicketMessageAdded,
        Func<WebhookDataPurseCreated, TResult> onWebhookDataPurseCreated,
        Func<WebhookBillingStatementCreated, TResult> onWebhookBillingStatementCreated,
        Func<WebhookDataAccountCreated, TResult> onWebhookDataAccountCreated,
        Func<WebhookDataAccountUpdated, TResult> onWebhookDataAccountUpdated,
        Func<WebhookDataAccountDisconnected, TResult> onWebhookDataAccountDisconnected,
        Func<WebhookDataNetworkIdUpdated, TResult> onWebhookDataNetworkIdUpdated,
        Func<WebhookDataEventTest, TResult> onWebhookDataEventTest,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetWebhookDataDisputeCreated(
                out var webhookDataDisputeCreatedValue) => onWebhookDataDisputeCreated(webhookDataDisputeCreatedValue),
            _ when TryGetWebhookDataDisputeUpdated(
                out var webhookDataDisputeUpdatedValue) => onWebhookDataDisputeUpdated(webhookDataDisputeUpdatedValue),
            _ when TryGetWebhookDataPaymentUpdated(
                out var webhookDataPaymentUpdatedValue) => onWebhookDataPaymentUpdated(webhookDataPaymentUpdatedValue),
            _ when TryGetWebhookDataBankAccountUpdated(
                out var webhookDataBankAccountUpdatedValue) => onWebhookDataBankAccountUpdated(
                webhookDataBankAccountUpdatedValue),
            _ when TryGetWebhookDataCaptureUpdated(
                out var webhookDataCaptureUpdatedValue) => onWebhookDataCaptureUpdated(webhookDataCaptureUpdatedValue),
            _ when TryGetWebhookDataRefundUpdated(out var webhookDataRefundUpdatedValue) => onWebhookDataRefundUpdated(
                webhookDataRefundUpdatedValue),
            _ when TryGetWebhookDataRemitUpdated(out var webhookDataRemitUpdatedValue) => onWebhookDataRemitUpdated(
                webhookDataRemitUpdatedValue),
            _ when TryGetWebhookDataPurseTransactionUpdated(
                out var webhookDataPurseTransactionUpdatedValue) => onWebhookDataPurseTransactionUpdated(
                webhookDataPurseTransactionUpdatedValue),
            _ when TryGetWebhookDataAuthorizationExpiring(
                out var webhookDataAuthorizationExpiringValue) => onWebhookDataAuthorizationExpiring(
                webhookDataAuthorizationExpiringValue),
            _ when TryGetWebhookDataBankAccountCreated(
                out var webhookDataBankAccountCreatedValue) => onWebhookDataBankAccountCreated(
                webhookDataBankAccountCreatedValue),
            _ when TryGetWebhookDataBankAccountDeleted(
                out var webhookDataBankAccountDeletedValue) => onWebhookDataBankAccountDeleted(
                webhookDataBankAccountDeletedValue),
            _ when TryGetWebhookDataVoidCreated(out var webhookDataVoidCreatedValue) => onWebhookDataVoidCreated(
                webhookDataVoidCreatedValue),
            _ when TryGetWebhookDataVoidUpdated(out var webhookDataVoidUpdatedValue) => onWebhookDataVoidUpdated(
                webhookDataVoidUpdatedValue),
            _ when TryGetWebhookDataCardAutoUpdated(
                out var webhookDataCardAutoUpdatedValue) => onWebhookDataCardAutoUpdated(
                webhookDataCardAutoUpdatedValue),
            _ when TryGetWebhookDataFeatureUpdated(
                out var webhookDataFeatureUpdatedValue) => onWebhookDataFeatureUpdated(webhookDataFeatureUpdatedValue),
            _ when TryGetWebhookDataInvoiceUpdated(
                out var webhookDataInvoiceUpdatedValue) => onWebhookDataInvoiceUpdated(webhookDataInvoiceUpdatedValue),
            _ when TryGetWebhookDataPaymentMethodEnabled(
                out var webhookDataPaymentMethodEnabledValue) => onWebhookDataPaymentMethodEnabled(
                webhookDataPaymentMethodEnabledValue),
            _ when TryGetWebhookDataPaymentMethodDisabled(
                out var webhookDataPaymentMethodDisabledValue) => onWebhookDataPaymentMethodDisabled(
                webhookDataPaymentMethodDisabledValue),
            _ when TryGetWebhookDataRefundCreated(out var webhookDataRefundCreatedValue) => onWebhookDataRefundCreated(
                webhookDataRefundCreatedValue),
            _ when TryGetWebhookDataRemitCreated(out var webhookDataRemitCreatedValue) => onWebhookDataRemitCreated(
                webhookDataRemitCreatedValue),
            _ when TryGetWebhookDataTicketUpdated(out var webhookDataTicketUpdatedValue) => onWebhookDataTicketUpdated(
                webhookDataTicketUpdatedValue),
            _ when TryGetWebhookDataPaymentCreated(
                out var webhookDataPaymentCreatedValue) => onWebhookDataPaymentCreated(webhookDataPaymentCreatedValue),
            _ when TryGetWebhookDataPurseUpdated(out var webhookDataPurseUpdatedValue) => onWebhookDataPurseUpdated(
                webhookDataPurseUpdatedValue),
            _ when TryGetWebhookDataBalanceUpdated(
                out var webhookDataBalanceUpdatedValue) => onWebhookDataBalanceUpdated(webhookDataBalanceUpdatedValue),
            _ when TryGetWebhookDataFeatureRequested(
                out var webhookDataFeatureRequestedValue) => onWebhookDataFeatureRequested(
                webhookDataFeatureRequestedValue),
            _ when TryGetWebhookDataInvoiceCreated(
                out var webhookDataInvoiceCreatedValue) => onWebhookDataInvoiceCreated(webhookDataInvoiceCreatedValue),
            _ when TryGetWebhookDataPrincipalCreated(
                out var webhookDataPrincipalCreatedValue) => onWebhookDataPrincipalCreated(
                webhookDataPrincipalCreatedValue),
            _ when TryGetWebhookDataPrincipalUpdated(
                out var webhookDataPrincipalUpdatedValue) => onWebhookDataPrincipalUpdated(
                webhookDataPrincipalUpdatedValue),
            _ when TryGetWebhookDataPrincipalDisabled(
                out var webhookDataPrincipalDisabledValue) => onWebhookDataPrincipalDisabled(
                webhookDataPrincipalDisabledValue),
            _ when TryGetWebhookDataReaderAppCreated(
                out var webhookDataReaderAppCreatedValue) => onWebhookDataReaderAppCreated(
                webhookDataReaderAppCreatedValue),
            _ when TryGetWebhookDataReaderAppUpdated(
                out var webhookDataReaderAppUpdatedValue) => onWebhookDataReaderAppUpdated(
                webhookDataReaderAppUpdatedValue),
            _ when TryGetWebhookDataTicketCreated(out var webhookDataTicketCreatedValue) => onWebhookDataTicketCreated(
                webhookDataTicketCreatedValue),
            _ when TryGetWebhookDataTicketMessageAdded(
                out var webhookDataTicketMessageAddedValue) => onWebhookDataTicketMessageAdded(
                webhookDataTicketMessageAddedValue),
            _ when TryGetWebhookDataPurseCreated(out var webhookDataPurseCreatedValue) => onWebhookDataPurseCreated(
                webhookDataPurseCreatedValue),
            _ when TryGetWebhookBillingStatementCreated(
                out var webhookBillingStatementCreatedValue) => onWebhookBillingStatementCreated(
                webhookBillingStatementCreatedValue),
            _ when TryGetWebhookDataAccountCreated(
                out var webhookDataAccountCreatedValue) => onWebhookDataAccountCreated(webhookDataAccountCreatedValue),
            _ when TryGetWebhookDataAccountUpdated(
                out var webhookDataAccountUpdatedValue) => onWebhookDataAccountUpdated(webhookDataAccountUpdatedValue),
            _ when TryGetWebhookDataAccountDisconnected(
                out var webhookDataAccountDisconnectedValue) => onWebhookDataAccountDisconnected(
                webhookDataAccountDisconnectedValue),
            _ when TryGetWebhookDataNetworkIdUpdated(
                out var webhookDataNetworkIdUpdatedValue) => onWebhookDataNetworkIdUpdated(
                webhookDataNetworkIdUpdatedValue),
            _ when TryGetWebhookDataEventTest(out var webhookDataEventTestValue) => onWebhookDataEventTest(
                webhookDataEventTestValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(WebhookData)} holds no value.")
        };

    public void Match(Action<WebhookDataDisputeCreated> onWebhookDataDisputeCreated,
        Action<WebhookDataDisputeUpdated> onWebhookDataDisputeUpdated,
        Action<WebhookDataPaymentUpdated> onWebhookDataPaymentUpdated,
        Action<WebhookDataBankAccountUpdated> onWebhookDataBankAccountUpdated,
        Action<WebhookDataCaptureUpdated> onWebhookDataCaptureUpdated,
        Action<WebhookDataRefundUpdated> onWebhookDataRefundUpdated,
        Action<WebhookDataRemitUpdated> onWebhookDataRemitUpdated,
        Action<WebhookDataPurseTransactionUpdated> onWebhookDataPurseTransactionUpdated,
        Action<WebhookDataAuthorizationExpiring> onWebhookDataAuthorizationExpiring,
        Action<WebhookDataBankAccountCreated> onWebhookDataBankAccountCreated,
        Action<WebhookDataBankAccountDeleted> onWebhookDataBankAccountDeleted,
        Action<WebhookDataVoidCreated> onWebhookDataVoidCreated,
        Action<WebhookDataVoidUpdated> onWebhookDataVoidUpdated,
        Action<WebhookDataCardAutoUpdated> onWebhookDataCardAutoUpdated,
        Action<WebhookDataFeatureUpdated> onWebhookDataFeatureUpdated,
        Action<WebhookDataInvoiceUpdated> onWebhookDataInvoiceUpdated,
        Action<WebhookDataPaymentMethodEnabled> onWebhookDataPaymentMethodEnabled,
        Action<WebhookDataPaymentMethodDisabled> onWebhookDataPaymentMethodDisabled,
        Action<WebhookDataRefundCreated> onWebhookDataRefundCreated,
        Action<WebhookDataRemitCreated> onWebhookDataRemitCreated,
        Action<WebhookDataTicketUpdated> onWebhookDataTicketUpdated,
        Action<WebhookDataPaymentCreated> onWebhookDataPaymentCreated,
        Action<WebhookDataPurseUpdated> onWebhookDataPurseUpdated,
        Action<WebhookDataBalanceUpdated> onWebhookDataBalanceUpdated,
        Action<WebhookDataFeatureRequested> onWebhookDataFeatureRequested,
        Action<WebhookDataInvoiceCreated> onWebhookDataInvoiceCreated,
        Action<WebhookDataPrincipalCreated> onWebhookDataPrincipalCreated,
        Action<WebhookDataPrincipalUpdated> onWebhookDataPrincipalUpdated,
        Action<WebhookDataPrincipalDisabled> onWebhookDataPrincipalDisabled,
        Action<WebhookDataReaderAppCreated> onWebhookDataReaderAppCreated,
        Action<WebhookDataReaderAppUpdated> onWebhookDataReaderAppUpdated,
        Action<WebhookDataTicketCreated> onWebhookDataTicketCreated,
        Action<WebhookDataTicketMessageAdded> onWebhookDataTicketMessageAdded,
        Action<WebhookDataPurseCreated> onWebhookDataPurseCreated,
        Action<WebhookBillingStatementCreated> onWebhookBillingStatementCreated,
        Action<WebhookDataAccountCreated> onWebhookDataAccountCreated,
        Action<WebhookDataAccountUpdated> onWebhookDataAccountUpdated,
        Action<WebhookDataAccountDisconnected> onWebhookDataAccountDisconnected,
        Action<WebhookDataNetworkIdUpdated> onWebhookDataNetworkIdUpdated,
        Action<WebhookDataEventTest> onWebhookDataEventTest,
        Action<JsonElement> otherwise)
    {
        if (TryGetWebhookDataDisputeCreated(out var webhookDataDisputeCreatedValue)) onWebhookDataDisputeCreated(
            webhookDataDisputeCreatedValue);
        else if (TryGetWebhookDataDisputeUpdated(out var webhookDataDisputeUpdatedValue)) onWebhookDataDisputeUpdated(
            webhookDataDisputeUpdatedValue);
        else if (TryGetWebhookDataPaymentUpdated(out var webhookDataPaymentUpdatedValue)) onWebhookDataPaymentUpdated(
            webhookDataPaymentUpdatedValue);
        else if (TryGetWebhookDataBankAccountUpdated(
            out var webhookDataBankAccountUpdatedValue)) onWebhookDataBankAccountUpdated(
            webhookDataBankAccountUpdatedValue);
        else if (TryGetWebhookDataCaptureUpdated(out var webhookDataCaptureUpdatedValue)) onWebhookDataCaptureUpdated(
            webhookDataCaptureUpdatedValue);
        else if (TryGetWebhookDataRefundUpdated(out var webhookDataRefundUpdatedValue)) onWebhookDataRefundUpdated(
            webhookDataRefundUpdatedValue);
        else if (TryGetWebhookDataRemitUpdated(out var webhookDataRemitUpdatedValue)) onWebhookDataRemitUpdated(
            webhookDataRemitUpdatedValue);
        else if (TryGetWebhookDataPurseTransactionUpdated(
            out var webhookDataPurseTransactionUpdatedValue)) onWebhookDataPurseTransactionUpdated(
            webhookDataPurseTransactionUpdatedValue);
        else if (TryGetWebhookDataAuthorizationExpiring(
            out var webhookDataAuthorizationExpiringValue)) onWebhookDataAuthorizationExpiring(
            webhookDataAuthorizationExpiringValue);
        else if (TryGetWebhookDataBankAccountCreated(
            out var webhookDataBankAccountCreatedValue)) onWebhookDataBankAccountCreated(
            webhookDataBankAccountCreatedValue);
        else if (TryGetWebhookDataBankAccountDeleted(
            out var webhookDataBankAccountDeletedValue)) onWebhookDataBankAccountDeleted(
            webhookDataBankAccountDeletedValue);
        else if (TryGetWebhookDataVoidCreated(out var webhookDataVoidCreatedValue)) onWebhookDataVoidCreated(
            webhookDataVoidCreatedValue);
        else if (TryGetWebhookDataVoidUpdated(out var webhookDataVoidUpdatedValue)) onWebhookDataVoidUpdated(
            webhookDataVoidUpdatedValue);
        else if (TryGetWebhookDataCardAutoUpdated(
            out var webhookDataCardAutoUpdatedValue)) onWebhookDataCardAutoUpdated(webhookDataCardAutoUpdatedValue);
        else if (TryGetWebhookDataFeatureUpdated(out var webhookDataFeatureUpdatedValue)) onWebhookDataFeatureUpdated(
            webhookDataFeatureUpdatedValue);
        else if (TryGetWebhookDataInvoiceUpdated(out var webhookDataInvoiceUpdatedValue)) onWebhookDataInvoiceUpdated(
            webhookDataInvoiceUpdatedValue);
        else if (TryGetWebhookDataPaymentMethodEnabled(
            out var webhookDataPaymentMethodEnabledValue)) onWebhookDataPaymentMethodEnabled(
            webhookDataPaymentMethodEnabledValue);
        else if (TryGetWebhookDataPaymentMethodDisabled(
            out var webhookDataPaymentMethodDisabledValue)) onWebhookDataPaymentMethodDisabled(
            webhookDataPaymentMethodDisabledValue);
        else if (TryGetWebhookDataRefundCreated(out var webhookDataRefundCreatedValue)) onWebhookDataRefundCreated(
            webhookDataRefundCreatedValue);
        else if (TryGetWebhookDataRemitCreated(out var webhookDataRemitCreatedValue)) onWebhookDataRemitCreated(
            webhookDataRemitCreatedValue);
        else if (TryGetWebhookDataTicketUpdated(out var webhookDataTicketUpdatedValue)) onWebhookDataTicketUpdated(
            webhookDataTicketUpdatedValue);
        else if (TryGetWebhookDataPaymentCreated(out var webhookDataPaymentCreatedValue)) onWebhookDataPaymentCreated(
            webhookDataPaymentCreatedValue);
        else if (TryGetWebhookDataPurseUpdated(out var webhookDataPurseUpdatedValue)) onWebhookDataPurseUpdated(
            webhookDataPurseUpdatedValue);
        else if (TryGetWebhookDataBalanceUpdated(out var webhookDataBalanceUpdatedValue)) onWebhookDataBalanceUpdated(
            webhookDataBalanceUpdatedValue);
        else if (TryGetWebhookDataFeatureRequested(
            out var webhookDataFeatureRequestedValue)) onWebhookDataFeatureRequested(webhookDataFeatureRequestedValue);
        else if (TryGetWebhookDataInvoiceCreated(out var webhookDataInvoiceCreatedValue)) onWebhookDataInvoiceCreated(
            webhookDataInvoiceCreatedValue);
        else if (TryGetWebhookDataPrincipalCreated(
            out var webhookDataPrincipalCreatedValue)) onWebhookDataPrincipalCreated(webhookDataPrincipalCreatedValue);
        else if (TryGetWebhookDataPrincipalUpdated(
            out var webhookDataPrincipalUpdatedValue)) onWebhookDataPrincipalUpdated(webhookDataPrincipalUpdatedValue);
        else if (TryGetWebhookDataPrincipalDisabled(
            out var webhookDataPrincipalDisabledValue)) onWebhookDataPrincipalDisabled(
            webhookDataPrincipalDisabledValue);
        else if (TryGetWebhookDataReaderAppCreated(
            out var webhookDataReaderAppCreatedValue)) onWebhookDataReaderAppCreated(webhookDataReaderAppCreatedValue);
        else if (TryGetWebhookDataReaderAppUpdated(
            out var webhookDataReaderAppUpdatedValue)) onWebhookDataReaderAppUpdated(webhookDataReaderAppUpdatedValue);
        else if (TryGetWebhookDataTicketCreated(out var webhookDataTicketCreatedValue)) onWebhookDataTicketCreated(
            webhookDataTicketCreatedValue);
        else if (TryGetWebhookDataTicketMessageAdded(
            out var webhookDataTicketMessageAddedValue)) onWebhookDataTicketMessageAdded(
            webhookDataTicketMessageAddedValue);
        else if (TryGetWebhookDataPurseCreated(out var webhookDataPurseCreatedValue)) onWebhookDataPurseCreated(
            webhookDataPurseCreatedValue);
        else if (TryGetWebhookBillingStatementCreated(
            out var webhookBillingStatementCreatedValue)) onWebhookBillingStatementCreated(
            webhookBillingStatementCreatedValue);
        else if (TryGetWebhookDataAccountCreated(out var webhookDataAccountCreatedValue)) onWebhookDataAccountCreated(
            webhookDataAccountCreatedValue);
        else if (TryGetWebhookDataAccountUpdated(out var webhookDataAccountUpdatedValue)) onWebhookDataAccountUpdated(
            webhookDataAccountUpdatedValue);
        else if (TryGetWebhookDataAccountDisconnected(
            out var webhookDataAccountDisconnectedValue)) onWebhookDataAccountDisconnected(
            webhookDataAccountDisconnectedValue);
        else if (TryGetWebhookDataNetworkIdUpdated(
            out var webhookDataNetworkIdUpdatedValue)) onWebhookDataNetworkIdUpdated(webhookDataNetworkIdUpdatedValue);
        else if (TryGetWebhookDataEventTest(out var webhookDataEventTestValue)) onWebhookDataEventTest(
            webhookDataEventTestValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(WebhookData)} holds no value.");
    }

    public virtual bool Equals(WebhookData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetWebhookDataDisputeCreated(out var value) => other.TryGetWebhookDataDisputeCreated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataDisputeUpdated(out var value) => other.TryGetWebhookDataDisputeUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataPaymentUpdated(out var value) => other.TryGetWebhookDataPaymentUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataBankAccountUpdated(out var value) => other.TryGetWebhookDataBankAccountUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataCaptureUpdated(out var value) => other.TryGetWebhookDataCaptureUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataRefundUpdated(out var value) => other.TryGetWebhookDataRefundUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataRemitUpdated(out var value) => other.TryGetWebhookDataRemitUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataPurseTransactionUpdated(
                out var value) => other.TryGetWebhookDataPurseTransactionUpdated(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataAuthorizationExpiring(
                out var value) => other.TryGetWebhookDataAuthorizationExpiring(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataBankAccountCreated(out var value) => other.TryGetWebhookDataBankAccountCreated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataBankAccountDeleted(out var value) => other.TryGetWebhookDataBankAccountDeleted(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataVoidCreated(out var value) => other.TryGetWebhookDataVoidCreated(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataVoidUpdated(out var value) => other.TryGetWebhookDataVoidUpdated(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataCardAutoUpdated(out var value) => other.TryGetWebhookDataCardAutoUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataFeatureUpdated(out var value) => other.TryGetWebhookDataFeatureUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataInvoiceUpdated(out var value) => other.TryGetWebhookDataInvoiceUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataPaymentMethodEnabled(out var value) => other.TryGetWebhookDataPaymentMethodEnabled(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataPaymentMethodDisabled(
                out var value) => other.TryGetWebhookDataPaymentMethodDisabled(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataRefundCreated(out var value) => other.TryGetWebhookDataRefundCreated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataRemitCreated(out var value) => other.TryGetWebhookDataRemitCreated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataTicketUpdated(out var value) => other.TryGetWebhookDataTicketUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataPaymentCreated(out var value) => other.TryGetWebhookDataPaymentCreated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataPurseUpdated(out var value) => other.TryGetWebhookDataPurseUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataBalanceUpdated(out var value) => other.TryGetWebhookDataBalanceUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataFeatureRequested(out var value) => other.TryGetWebhookDataFeatureRequested(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataInvoiceCreated(out var value) => other.TryGetWebhookDataInvoiceCreated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataPrincipalCreated(out var value) => other.TryGetWebhookDataPrincipalCreated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataPrincipalUpdated(out var value) => other.TryGetWebhookDataPrincipalUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataPrincipalDisabled(out var value) => other.TryGetWebhookDataPrincipalDisabled(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataReaderAppCreated(out var value) => other.TryGetWebhookDataReaderAppCreated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataReaderAppUpdated(out var value) => other.TryGetWebhookDataReaderAppUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataTicketCreated(out var value) => other.TryGetWebhookDataTicketCreated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataTicketMessageAdded(out var value) => other.TryGetWebhookDataTicketMessageAdded(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataPurseCreated(out var value) => other.TryGetWebhookDataPurseCreated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookBillingStatementCreated(out var value) => other.TryGetWebhookBillingStatementCreated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataAccountCreated(out var value) => other.TryGetWebhookDataAccountCreated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataAccountUpdated(out var value) => other.TryGetWebhookDataAccountUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataAccountDisconnected(out var value) => other.TryGetWebhookDataAccountDisconnected(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataNetworkIdUpdated(out var value) => other.TryGetWebhookDataNetworkIdUpdated(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWebhookDataEventTest(out var value) => other.TryGetWebhookDataEventTest(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetWebhookDataDisputeCreated(out var webhookDataDisputeCreatedValue))
        {
            hash.Add(0);
            hash.AddValue(webhookDataDisputeCreatedValue);
        }
        else if (TryGetWebhookDataDisputeUpdated(out var webhookDataDisputeUpdatedValue))
        {
            hash.Add(1);
            hash.AddValue(webhookDataDisputeUpdatedValue);
        }
        else if (TryGetWebhookDataPaymentUpdated(out var webhookDataPaymentUpdatedValue))
        {
            hash.Add(2);
            hash.AddValue(webhookDataPaymentUpdatedValue);
        }
        else if (TryGetWebhookDataBankAccountUpdated(out var webhookDataBankAccountUpdatedValue))
        {
            hash.Add(3);
            hash.AddValue(webhookDataBankAccountUpdatedValue);
        }
        else if (TryGetWebhookDataCaptureUpdated(out var webhookDataCaptureUpdatedValue))
        {
            hash.Add(4);
            hash.AddValue(webhookDataCaptureUpdatedValue);
        }
        else if (TryGetWebhookDataRefundUpdated(out var webhookDataRefundUpdatedValue))
        {
            hash.Add(5);
            hash.AddValue(webhookDataRefundUpdatedValue);
        }
        else if (TryGetWebhookDataRemitUpdated(out var webhookDataRemitUpdatedValue))
        {
            hash.Add(6);
            hash.AddValue(webhookDataRemitUpdatedValue);
        }
        else if (TryGetWebhookDataPurseTransactionUpdated(out var webhookDataPurseTransactionUpdatedValue))
        {
            hash.Add(7);
            hash.AddValue(webhookDataPurseTransactionUpdatedValue);
        }
        else if (TryGetWebhookDataAuthorizationExpiring(out var webhookDataAuthorizationExpiringValue))
        {
            hash.Add(8);
            hash.AddValue(webhookDataAuthorizationExpiringValue);
        }
        else if (TryGetWebhookDataBankAccountCreated(out var webhookDataBankAccountCreatedValue))
        {
            hash.Add(9);
            hash.AddValue(webhookDataBankAccountCreatedValue);
        }
        else if (TryGetWebhookDataBankAccountDeleted(out var webhookDataBankAccountDeletedValue))
        {
            hash.Add(10);
            hash.AddValue(webhookDataBankAccountDeletedValue);
        }
        else if (TryGetWebhookDataVoidCreated(out var webhookDataVoidCreatedValue))
        {
            hash.Add(11);
            hash.AddValue(webhookDataVoidCreatedValue);
        }
        else if (TryGetWebhookDataVoidUpdated(out var webhookDataVoidUpdatedValue))
        {
            hash.Add(12);
            hash.AddValue(webhookDataVoidUpdatedValue);
        }
        else if (TryGetWebhookDataCardAutoUpdated(out var webhookDataCardAutoUpdatedValue))
        {
            hash.Add(13);
            hash.AddValue(webhookDataCardAutoUpdatedValue);
        }
        else if (TryGetWebhookDataFeatureUpdated(out var webhookDataFeatureUpdatedValue))
        {
            hash.Add(14);
            hash.AddValue(webhookDataFeatureUpdatedValue);
        }
        else if (TryGetWebhookDataInvoiceUpdated(out var webhookDataInvoiceUpdatedValue))
        {
            hash.Add(15);
            hash.AddValue(webhookDataInvoiceUpdatedValue);
        }
        else if (TryGetWebhookDataPaymentMethodEnabled(out var webhookDataPaymentMethodEnabledValue))
        {
            hash.Add(16);
            hash.AddValue(webhookDataPaymentMethodEnabledValue);
        }
        else if (TryGetWebhookDataPaymentMethodDisabled(out var webhookDataPaymentMethodDisabledValue))
        {
            hash.Add(17);
            hash.AddValue(webhookDataPaymentMethodDisabledValue);
        }
        else if (TryGetWebhookDataRefundCreated(out var webhookDataRefundCreatedValue))
        {
            hash.Add(18);
            hash.AddValue(webhookDataRefundCreatedValue);
        }
        else if (TryGetWebhookDataRemitCreated(out var webhookDataRemitCreatedValue))
        {
            hash.Add(19);
            hash.AddValue(webhookDataRemitCreatedValue);
        }
        else if (TryGetWebhookDataTicketUpdated(out var webhookDataTicketUpdatedValue))
        {
            hash.Add(20);
            hash.AddValue(webhookDataTicketUpdatedValue);
        }
        else if (TryGetWebhookDataPaymentCreated(out var webhookDataPaymentCreatedValue))
        {
            hash.Add(21);
            hash.AddValue(webhookDataPaymentCreatedValue);
        }
        else if (TryGetWebhookDataPurseUpdated(out var webhookDataPurseUpdatedValue))
        {
            hash.Add(22);
            hash.AddValue(webhookDataPurseUpdatedValue);
        }
        else if (TryGetWebhookDataBalanceUpdated(out var webhookDataBalanceUpdatedValue))
        {
            hash.Add(23);
            hash.AddValue(webhookDataBalanceUpdatedValue);
        }
        else if (TryGetWebhookDataFeatureRequested(out var webhookDataFeatureRequestedValue))
        {
            hash.Add(24);
            hash.AddValue(webhookDataFeatureRequestedValue);
        }
        else if (TryGetWebhookDataInvoiceCreated(out var webhookDataInvoiceCreatedValue))
        {
            hash.Add(25);
            hash.AddValue(webhookDataInvoiceCreatedValue);
        }
        else if (TryGetWebhookDataPrincipalCreated(out var webhookDataPrincipalCreatedValue))
        {
            hash.Add(26);
            hash.AddValue(webhookDataPrincipalCreatedValue);
        }
        else if (TryGetWebhookDataPrincipalUpdated(out var webhookDataPrincipalUpdatedValue))
        {
            hash.Add(27);
            hash.AddValue(webhookDataPrincipalUpdatedValue);
        }
        else if (TryGetWebhookDataPrincipalDisabled(out var webhookDataPrincipalDisabledValue))
        {
            hash.Add(28);
            hash.AddValue(webhookDataPrincipalDisabledValue);
        }
        else if (TryGetWebhookDataReaderAppCreated(out var webhookDataReaderAppCreatedValue))
        {
            hash.Add(29);
            hash.AddValue(webhookDataReaderAppCreatedValue);
        }
        else if (TryGetWebhookDataReaderAppUpdated(out var webhookDataReaderAppUpdatedValue))
        {
            hash.Add(30);
            hash.AddValue(webhookDataReaderAppUpdatedValue);
        }
        else if (TryGetWebhookDataTicketCreated(out var webhookDataTicketCreatedValue))
        {
            hash.Add(31);
            hash.AddValue(webhookDataTicketCreatedValue);
        }
        else if (TryGetWebhookDataTicketMessageAdded(out var webhookDataTicketMessageAddedValue))
        {
            hash.Add(32);
            hash.AddValue(webhookDataTicketMessageAddedValue);
        }
        else if (TryGetWebhookDataPurseCreated(out var webhookDataPurseCreatedValue))
        {
            hash.Add(33);
            hash.AddValue(webhookDataPurseCreatedValue);
        }
        else if (TryGetWebhookBillingStatementCreated(out var webhookBillingStatementCreatedValue))
        {
            hash.Add(34);
            hash.AddValue(webhookBillingStatementCreatedValue);
        }
        else if (TryGetWebhookDataAccountCreated(out var webhookDataAccountCreatedValue))
        {
            hash.Add(35);
            hash.AddValue(webhookDataAccountCreatedValue);
        }
        else if (TryGetWebhookDataAccountUpdated(out var webhookDataAccountUpdatedValue))
        {
            hash.Add(36);
            hash.AddValue(webhookDataAccountUpdatedValue);
        }
        else if (TryGetWebhookDataAccountDisconnected(out var webhookDataAccountDisconnectedValue))
        {
            hash.Add(37);
            hash.AddValue(webhookDataAccountDisconnectedValue);
        }
        else if (TryGetWebhookDataNetworkIdUpdated(out var webhookDataNetworkIdUpdatedValue))
        {
            hash.Add(38);
            hash.AddValue(webhookDataNetworkIdUpdatedValue);
        }
        else if (TryGetWebhookDataEventTest(out var webhookDataEventTestValue))
        {
            hash.Add(39);
            hash.AddValue(webhookDataEventTestValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(40);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class WebhookDataConverter : JsonConverter<WebhookData>
{
    public override WebhookData Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<WebhookDataDisputeCreated>(
            root,
            options,
            out var webhookDataDisputeCreatedValue))
        {
            return WebhookData.WebhookDataDisputeCreated(webhookDataDisputeCreatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataDisputeUpdated>(
            root,
            options,
            out var webhookDataDisputeUpdatedValue))
        {
            return WebhookData.WebhookDataDisputeUpdated(webhookDataDisputeUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataPaymentUpdated>(
            root,
            options,
            out var webhookDataPaymentUpdatedValue))
        {
            return WebhookData.WebhookDataPaymentUpdated(webhookDataPaymentUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataBankAccountUpdated>(
            root,
            options,
            out var webhookDataBankAccountUpdatedValue))
        {
            return WebhookData.WebhookDataBankAccountUpdated(webhookDataBankAccountUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataCaptureUpdated>(
            root,
            options,
            out var webhookDataCaptureUpdatedValue))
        {
            return WebhookData.WebhookDataCaptureUpdated(webhookDataCaptureUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataRefundUpdated>(
            root,
            options,
            out var webhookDataRefundUpdatedValue))
        {
            return WebhookData.WebhookDataRefundUpdated(webhookDataRefundUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataRemitUpdated>(root, options, out var webhookDataRemitUpdatedValue))
        {
            return WebhookData.WebhookDataRemitUpdated(webhookDataRemitUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataPurseTransactionUpdated>(
            root,
            options,
            out var webhookDataPurseTransactionUpdatedValue))
        {
            return WebhookData.WebhookDataPurseTransactionUpdated(webhookDataPurseTransactionUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataAuthorizationExpiring>(
            root,
            options,
            out var webhookDataAuthorizationExpiringValue))
        {
            return WebhookData.WebhookDataAuthorizationExpiring(webhookDataAuthorizationExpiringValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataBankAccountCreated>(
            root,
            options,
            out var webhookDataBankAccountCreatedValue))
        {
            return WebhookData.WebhookDataBankAccountCreated(webhookDataBankAccountCreatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataBankAccountDeleted>(
            root,
            options,
            out var webhookDataBankAccountDeletedValue))
        {
            return WebhookData.WebhookDataBankAccountDeleted(webhookDataBankAccountDeletedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataVoidCreated>(root, options, out var webhookDataVoidCreatedValue))
        {
            return WebhookData.WebhookDataVoidCreated(webhookDataVoidCreatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataVoidUpdated>(root, options, out var webhookDataVoidUpdatedValue))
        {
            return WebhookData.WebhookDataVoidUpdated(webhookDataVoidUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataCardAutoUpdated>(
            root,
            options,
            out var webhookDataCardAutoUpdatedValue))
        {
            return WebhookData.WebhookDataCardAutoUpdated(webhookDataCardAutoUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataFeatureUpdated>(
            root,
            options,
            out var webhookDataFeatureUpdatedValue))
        {
            return WebhookData.WebhookDataFeatureUpdated(webhookDataFeatureUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataInvoiceUpdated>(
            root,
            options,
            out var webhookDataInvoiceUpdatedValue))
        {
            return WebhookData.WebhookDataInvoiceUpdated(webhookDataInvoiceUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataPaymentMethodEnabled>(
            root,
            options,
            out var webhookDataPaymentMethodEnabledValue))
        {
            return WebhookData.WebhookDataPaymentMethodEnabled(webhookDataPaymentMethodEnabledValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataPaymentMethodDisabled>(
            root,
            options,
            out var webhookDataPaymentMethodDisabledValue))
        {
            return WebhookData.WebhookDataPaymentMethodDisabled(webhookDataPaymentMethodDisabledValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataRefundCreated>(
            root,
            options,
            out var webhookDataRefundCreatedValue))
        {
            return WebhookData.WebhookDataRefundCreated(webhookDataRefundCreatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataRemitCreated>(root, options, out var webhookDataRemitCreatedValue))
        {
            return WebhookData.WebhookDataRemitCreated(webhookDataRemitCreatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataTicketUpdated>(
            root,
            options,
            out var webhookDataTicketUpdatedValue))
        {
            return WebhookData.WebhookDataTicketUpdated(webhookDataTicketUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataPaymentCreated>(
            root,
            options,
            out var webhookDataPaymentCreatedValue))
        {
            return WebhookData.WebhookDataPaymentCreated(webhookDataPaymentCreatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataPurseUpdated>(root, options, out var webhookDataPurseUpdatedValue))
        {
            return WebhookData.WebhookDataPurseUpdated(webhookDataPurseUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataBalanceUpdated>(
            root,
            options,
            out var webhookDataBalanceUpdatedValue))
        {
            return WebhookData.WebhookDataBalanceUpdated(webhookDataBalanceUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataFeatureRequested>(
            root,
            options,
            out var webhookDataFeatureRequestedValue))
        {
            return WebhookData.WebhookDataFeatureRequested(webhookDataFeatureRequestedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataInvoiceCreated>(
            root,
            options,
            out var webhookDataInvoiceCreatedValue))
        {
            return WebhookData.WebhookDataInvoiceCreated(webhookDataInvoiceCreatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataPrincipalCreated>(
            root,
            options,
            out var webhookDataPrincipalCreatedValue))
        {
            return WebhookData.WebhookDataPrincipalCreated(webhookDataPrincipalCreatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataPrincipalUpdated>(
            root,
            options,
            out var webhookDataPrincipalUpdatedValue))
        {
            return WebhookData.WebhookDataPrincipalUpdated(webhookDataPrincipalUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataPrincipalDisabled>(
            root,
            options,
            out var webhookDataPrincipalDisabledValue))
        {
            return WebhookData.WebhookDataPrincipalDisabled(webhookDataPrincipalDisabledValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataReaderAppCreated>(
            root,
            options,
            out var webhookDataReaderAppCreatedValue))
        {
            return WebhookData.WebhookDataReaderAppCreated(webhookDataReaderAppCreatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataReaderAppUpdated>(
            root,
            options,
            out var webhookDataReaderAppUpdatedValue))
        {
            return WebhookData.WebhookDataReaderAppUpdated(webhookDataReaderAppUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataTicketCreated>(
            root,
            options,
            out var webhookDataTicketCreatedValue))
        {
            return WebhookData.WebhookDataTicketCreated(webhookDataTicketCreatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataTicketMessageAdded>(
            root,
            options,
            out var webhookDataTicketMessageAddedValue))
        {
            return WebhookData.WebhookDataTicketMessageAdded(webhookDataTicketMessageAddedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataPurseCreated>(root, options, out var webhookDataPurseCreatedValue))
        {
            return WebhookData.WebhookDataPurseCreated(webhookDataPurseCreatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookBillingStatementCreated>(
            root,
            options,
            out var webhookBillingStatementCreatedValue))
        {
            return WebhookData.WebhookBillingStatementCreated(webhookBillingStatementCreatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataAccountCreated>(
            root,
            options,
            out var webhookDataAccountCreatedValue))
        {
            return WebhookData.WebhookDataAccountCreated(webhookDataAccountCreatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataAccountUpdated>(
            root,
            options,
            out var webhookDataAccountUpdatedValue))
        {
            return WebhookData.WebhookDataAccountUpdated(webhookDataAccountUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataAccountDisconnected>(
            root,
            options,
            out var webhookDataAccountDisconnectedValue))
        {
            return WebhookData.WebhookDataAccountDisconnected(webhookDataAccountDisconnectedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataNetworkIdUpdated>(
            root,
            options,
            out var webhookDataNetworkIdUpdatedValue))
        {
            return WebhookData.WebhookDataNetworkIdUpdated(webhookDataNetworkIdUpdatedValue);
        }
        if (JsonSerializer.TryDeserialize<WebhookDataEventTest>(root, options, out var webhookDataEventTestValue))
        {
            return WebhookData.WebhookDataEventTest(webhookDataEventTestValue);
        }
        return WebhookData.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, WebhookData value, JsonSerializerOptions options)
    {
        if (value.TryGetWebhookDataDisputeCreated(out var webhookDataDisputeCreatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataDisputeCreatedValue, options);
        }
        else if (value.TryGetWebhookDataDisputeUpdated(out var webhookDataDisputeUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataDisputeUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataPaymentUpdated(out var webhookDataPaymentUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataPaymentUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataBankAccountUpdated(out var webhookDataBankAccountUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataBankAccountUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataCaptureUpdated(out var webhookDataCaptureUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataCaptureUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataRefundUpdated(out var webhookDataRefundUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataRefundUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataRemitUpdated(out var webhookDataRemitUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataRemitUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataPurseTransactionUpdated(out var webhookDataPurseTransactionUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataPurseTransactionUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataAuthorizationExpiring(out var webhookDataAuthorizationExpiringValue))
        {
            JsonSerializer.Serialize(writer, webhookDataAuthorizationExpiringValue, options);
        }
        else if (value.TryGetWebhookDataBankAccountCreated(out var webhookDataBankAccountCreatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataBankAccountCreatedValue, options);
        }
        else if (value.TryGetWebhookDataBankAccountDeleted(out var webhookDataBankAccountDeletedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataBankAccountDeletedValue, options);
        }
        else if (value.TryGetWebhookDataVoidCreated(out var webhookDataVoidCreatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataVoidCreatedValue, options);
        }
        else if (value.TryGetWebhookDataVoidUpdated(out var webhookDataVoidUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataVoidUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataCardAutoUpdated(out var webhookDataCardAutoUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataCardAutoUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataFeatureUpdated(out var webhookDataFeatureUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataFeatureUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataInvoiceUpdated(out var webhookDataInvoiceUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataInvoiceUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataPaymentMethodEnabled(out var webhookDataPaymentMethodEnabledValue))
        {
            JsonSerializer.Serialize(writer, webhookDataPaymentMethodEnabledValue, options);
        }
        else if (value.TryGetWebhookDataPaymentMethodDisabled(out var webhookDataPaymentMethodDisabledValue))
        {
            JsonSerializer.Serialize(writer, webhookDataPaymentMethodDisabledValue, options);
        }
        else if (value.TryGetWebhookDataRefundCreated(out var webhookDataRefundCreatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataRefundCreatedValue, options);
        }
        else if (value.TryGetWebhookDataRemitCreated(out var webhookDataRemitCreatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataRemitCreatedValue, options);
        }
        else if (value.TryGetWebhookDataTicketUpdated(out var webhookDataTicketUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataTicketUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataPaymentCreated(out var webhookDataPaymentCreatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataPaymentCreatedValue, options);
        }
        else if (value.TryGetWebhookDataPurseUpdated(out var webhookDataPurseUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataPurseUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataBalanceUpdated(out var webhookDataBalanceUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataBalanceUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataFeatureRequested(out var webhookDataFeatureRequestedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataFeatureRequestedValue, options);
        }
        else if (value.TryGetWebhookDataInvoiceCreated(out var webhookDataInvoiceCreatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataInvoiceCreatedValue, options);
        }
        else if (value.TryGetWebhookDataPrincipalCreated(out var webhookDataPrincipalCreatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataPrincipalCreatedValue, options);
        }
        else if (value.TryGetWebhookDataPrincipalUpdated(out var webhookDataPrincipalUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataPrincipalUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataPrincipalDisabled(out var webhookDataPrincipalDisabledValue))
        {
            JsonSerializer.Serialize(writer, webhookDataPrincipalDisabledValue, options);
        }
        else if (value.TryGetWebhookDataReaderAppCreated(out var webhookDataReaderAppCreatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataReaderAppCreatedValue, options);
        }
        else if (value.TryGetWebhookDataReaderAppUpdated(out var webhookDataReaderAppUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataReaderAppUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataTicketCreated(out var webhookDataTicketCreatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataTicketCreatedValue, options);
        }
        else if (value.TryGetWebhookDataTicketMessageAdded(out var webhookDataTicketMessageAddedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataTicketMessageAddedValue, options);
        }
        else if (value.TryGetWebhookDataPurseCreated(out var webhookDataPurseCreatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataPurseCreatedValue, options);
        }
        else if (value.TryGetWebhookBillingStatementCreated(out var webhookBillingStatementCreatedValue))
        {
            JsonSerializer.Serialize(writer, webhookBillingStatementCreatedValue, options);
        }
        else if (value.TryGetWebhookDataAccountCreated(out var webhookDataAccountCreatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataAccountCreatedValue, options);
        }
        else if (value.TryGetWebhookDataAccountUpdated(out var webhookDataAccountUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataAccountUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataAccountDisconnected(out var webhookDataAccountDisconnectedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataAccountDisconnectedValue, options);
        }
        else if (value.TryGetWebhookDataNetworkIdUpdated(out var webhookDataNetworkIdUpdatedValue))
        {
            JsonSerializer.Serialize(writer, webhookDataNetworkIdUpdatedValue, options);
        }
        else if (value.TryGetWebhookDataEventTest(out var webhookDataEventTestValue))
        {
            JsonSerializer.Serialize(writer, webhookDataEventTestValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(WebhookData)} contains no valid value to serialize.");
        }
    }
}
