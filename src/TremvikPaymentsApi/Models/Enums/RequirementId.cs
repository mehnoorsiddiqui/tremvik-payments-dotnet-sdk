using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The unique ID of what the requirement is asking to be filled out.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RequirementId>))]
public sealed class RequirementId : OpenStringEnum<RequirementId>
{
    private RequirementId(string value) : base(value)
    {
    }

    public static readonly RequirementId AccountTermsAcceptance = new("account.terms-acceptance");

    public static readonly RequirementId IndividualMobile = new("individual.mobile");

    public static readonly RequirementId IndividualEmail = new("individual.email");

    public static readonly RequirementId IndividualEmailOrMobile = new("individual.email-or-mobile");

    public static readonly RequirementId IndividualFirstname = new("individual.firstname");

    public static readonly RequirementId IndividualLastname = new("individual.lastname");

    public static readonly RequirementId IndividualAddress = new("individual.address");

    public static readonly RequirementId IndividualSsnLast4 = new("individual.ssn-last4");

    public static readonly RequirementId IndividualSsn = new("individual.ssn");

    public static readonly RequirementId IndividualBirthdate = new("individual.birthdate");

    public static readonly RequirementId BusinessLegalname = new("business.legalname");

    public static readonly RequirementId BusinessDescriptionOrWebsite = new("business.description-or-website");

    public static readonly RequirementId BusinessEntityType = new("business.entity-type");

    public static readonly RequirementId BusinessBusinessType = new("business.business-type");

    public static readonly RequirementId BusinessDba = new("business.dba");

    public static readonly RequirementId BusinessEin = new("business.ein");

    public static readonly RequirementId BusinessAddress = new("business.address");

    public static readonly RequirementId BusinessPhone = new("business.phone");

    public static readonly RequirementId BusinessAdmins = new("business.admins");

    public static readonly RequirementId BusinessControllers = new("business.controllers");

    public static readonly RequirementId BusinessOwners = new("business.owners");

    public static readonly RequirementId BusinessClassification = new("business.classification");

    public static readonly RequirementId BusinessIndustryCodeMcc = new("business.industry-code-mcc");

    public static readonly RequirementId BusinessIndustry = new("business.industry");

    public static readonly RequirementId BusinessIndicateOwnersProvided = new("business.indicate-owners-provided");

    public static readonly RequirementId BusinessAverageTransactionSize = new("business.average-transaction-size");

    public static readonly RequirementId BusinessMaxTransactionSize = new("business.max-transaction-size");

    public static readonly RequirementId BusinessAverageMonthlyTransactionVolume = new(
        "business.average-monthly-transaction-volume");

    public static readonly RequirementId BusinessVolumeByCustomerType = new("business.volume-by-customer-type");

    public static readonly RequirementId BusinessCardVolumeDistribution = new("business.card-volume-distribution");

    public static readonly RequirementId BusinessFulfillment = new("business.fulfillment");

    public static readonly RequirementId BusinessDescription = new("business.description");

    public static readonly RequirementId BusinessVettingDocumentsTierOne = new("business.vetting-documents-tier-one");

    public static readonly RequirementId BankAccountsName = new("bank-accounts.name");

    public static readonly RequirementId BankAccountsRoutingNumber = new("bank-accounts.routing-number");

    public static readonly RequirementId BankAccountsAccountNumber = new("bank-accounts.account-number");

    public static readonly RequirementId DocumentBusinessVerification = new("document.business.verification");

    public static readonly RequirementId DocumentIndividualTin = new("document.individual.tin");

    public static readonly RequirementId DocumentIndividualVerification = new("document.individual.verification");

    public static readonly RequirementId DocumentPrincipalRepUuidTin = new("document.principal.{rep-uuid}.tin");

    public static readonly RequirementId DocumentPrincipalRepUuidVerification = new(
        "document.principal.{rep-uuid}.verification");

    public static readonly RequirementId PrincipalRepUuidMobile = new("principal.{rep-uuid}.mobile");

    public static readonly RequirementId PrincipalRepUuidEmail = new("principal.{rep-uuid}.email");

    public static readonly RequirementId PrincipalRepUuidEmailOrMobile = new("principal.{rep-uuid}.email-or-mobile");

    public static readonly RequirementId PrincipalRepUuidFirstname = new("principal.{rep-uuid}.firstname");

    public static readonly RequirementId PrincipalRepUuidLastname = new("principal.{rep-uuid}.lastname");

    public static readonly RequirementId PrincipalRepUuidAddress = new("principal.{rep-uuid}.address");

    public static readonly RequirementId PrincipalRepUuidSsnLast4 = new("principal.{rep-uuid}.ssn-last4");

    public static readonly RequirementId PrincipalRepUuidSsn = new("principal.{rep-uuid}.ssn");

    public static readonly RequirementId PrincipalRepUuidBirthdate = new("principal.{rep-uuid}.birthdate");

    public static readonly RequirementId PrincipalRepUuidJobTitle = new("principal.{rep-uuid}.job-title");

    public static readonly RequirementId PrincipalRepUuidIsController = new("principal.{rep-uuid}.is-controller");

    public static readonly RequirementId PrincipalRepUuidIsOwner = new("principal.{rep-uuid}.is-owner");

    public static readonly RequirementId PrincipalRepUuidOwnership = new("principal.{rep-uuid}.ownership");

    public static readonly RequirementId DocumentDocUuid = new("document.{doc-uuid}");

    public static readonly RequirementId VettingBusinessPresence = new("vetting.businessPresence");

    public static readonly RequirementId VettingGeographicReach = new("vetting.geographicReach");

    public static readonly RequirementId VettingVolumeShareByCustomerType = new("vetting.volumeShareByCustomerType");

    public static readonly RequirementId VettingPendingLitigation = new("vetting.pendingLitigation");

    public static readonly RequirementId VettingDocumentsProcessingStatementsPast3Months = new(
        "vetting.documents.processingStatementsPast3Months");

    public static readonly RequirementId VettingReceiveCardPaymentsCardAcceptanceMethods = new(
        "vetting.receive.cardPayments.cardAcceptanceMethods");

    public static readonly RequirementId VettingReceiveCardPaymentsCurrentlyAcceptsCards = new(
        "vetting.receive.cardPayments.currentlyAcceptsCards");

    public static readonly RequirementId VettingReceiveCardPaymentsEstimatedActivityAverageTransactionAmount = new(
        "vetting.receive.cardPayments.estimatedActivity.averageTransactionAmount");

    public static readonly RequirementId VettingReceiveCardPaymentsEstimatedActivityMaximumTransactionAmount = new(
        "vetting.receive.cardPayments.estimatedActivity.maximumTransactionAmount");

    public static readonly RequirementId VettingReceiveCardPaymentsEstimatedActivityMonthlyVolumeRange = new(
        "vetting.receive.cardPayments.estimatedActivity.monthlyVolumeRange");

    public static readonly RequirementId VettingReceiveCardPaymentsFulfillment = new(
        "vetting.receive.cardPayments.fulfillment");

    public static readonly RequirementId VettingReceiveCardPaymentsRefundPolicy = new(
        "vetting.receive.cardPayments.refundPolicy");

    public static readonly RequirementId VettingReceiveAchCardAcceptanceMethods = new(
        "vetting.receive.ach.cardAcceptanceMethods");

    public static readonly RequirementId VettingReceiveAchCurrentlyAcceptsCards = new(
        "vetting.receive.ach.currentlyAcceptsCards");

    public static readonly RequirementId VettingReceiveAchEstimatedActivityAverageTransactionAmount = new(
        "vetting.receive.ach.estimatedActivity.averageTransactionAmount");

    public static readonly RequirementId VettingReceiveAchEstimatedActivityMaximumTransactionAmount = new(
        "vetting.receive.ach.estimatedActivity.maximumTransactionAmount");

    public static readonly RequirementId VettingReceiveAchEstimatedActivityMonthlyVolumeRange = new(
        "vetting.receive.ach.estimatedActivity.monthlyVolumeRange");

    public static readonly RequirementId VettingReceiveAchFulfillment = new("vetting.receive.ach.fulfillment");

    public static readonly RequirementId VettingReceiveAchRefundPolicy = new("vetting.receive.ach.refundPolicy");

    public static readonly RequirementId VettingDisburseAchCardAcceptanceMethods = new(
        "vetting.disburse.ach.cardAcceptanceMethods");

    public static readonly RequirementId VettingDisburseAchCurrentlyAcceptsCards = new(
        "vetting.disburse.ach.currentlyAcceptsCards");

    public static readonly RequirementId VettingDisburseAchEstimatedActivityAverageTransactionAmount = new(
        "vetting.disburse.ach.estimatedActivity.averageTransactionAmount");

    public static readonly RequirementId VettingDisburseAchEstimatedActivityMaximumTransactionAmount = new(
        "vetting.disburse.ach.estimatedActivity.maximumTransactionAmount");

    public static readonly RequirementId VettingDisburseAchEstimatedActivityMonthlyVolumeRange = new(
        "vetting.disburse.ach.estimatedActivity.monthlyVolumeRange");

    public static readonly RequirementId VettingDisburseAchFulfillment = new("vetting.disburse.ach.fulfillment");

    public static readonly RequirementId VettingDisburseAchRefundPolicy = new("vetting.disburse.ach.refundPolicy");

    public static readonly RequirementId VettingDisburseRealtimeCardAcceptanceMethods = new(
        "vetting.disburse.realtime.cardAcceptanceMethods");

    public static readonly RequirementId VettingDisburseRealtimeCurrentlyAcceptsCards = new(
        "vetting.disburse.realtime.currentlyAcceptsCards");

    public static readonly RequirementId VettingDisburseRealtimeEstimatedActivityAverageTransactionAmount = new(
        "vetting.disburse.realtime.estimatedActivity.averageTransactionAmount");

    public static readonly RequirementId VettingDisburseRealtimeEstimatedActivityMaximumTransactionAmount = new(
        "vetting.disburse.realtime.estimatedActivity.maximumTransactionAmount");

    public static readonly RequirementId VettingDisburseRealtimeEstimatedActivityMonthlyVolumeRange = new(
        "vetting.disburse.realtime.estimatedActivity.monthlyVolumeRange");

    public static readonly RequirementId VettingDisburseRealtimeFulfillment = new(
        "vetting.disburse.realtime.fulfillment");

    public static readonly RequirementId VettingDisburseRealtimeRefundPolicy = new(
        "vetting.disburse.realtime.refundPolicy");

    public static readonly RequirementId VettingDisburseCardCreditCardAcceptanceMethods = new(
        "vetting.disburse.cardCredit.cardAcceptanceMethods");

    public static readonly RequirementId VettingDisburseCardCreditCurrentlyAcceptsCards = new(
        "vetting.disburse.cardCredit.currentlyAcceptsCards");

    public static readonly RequirementId VettingDisburseCardCreditEstimatedActivityAverageTransactionAmount = new(
        "vetting.disburse.cardCredit.estimatedActivity.averageTransactionAmount");

    public static readonly RequirementId VettingDisburseCardCreditEstimatedActivityMaximumTransactionAmount = new(
        "vetting.disburse.cardCredit.estimatedActivity.maximumTransactionAmount");

    public static readonly RequirementId VettingDisburseCardCreditEstimatedActivityMonthlyVolumeRange = new(
        "vetting.disburse.cardCredit.estimatedActivity.monthlyVolumeRange");

    public static readonly RequirementId VettingDisburseCardCreditFulfillment = new(
        "vetting.disburse.cardCredit.fulfillment");

    public static readonly RequirementId VettingDisburseCardCreditRefundPolicy = new(
        "vetting.disburse.cardCredit.refundPolicy");

    public static readonly RequirementId VettingDisburseExpressBankCardAcceptanceMethods = new(
        "vetting.disburse.expressBank.cardAcceptanceMethods");

    public static readonly RequirementId VettingDisburseExpressBankCurrentlyAcceptsCards = new(
        "vetting.disburse.expressBank.currentlyAcceptsCards");

    public static readonly RequirementId VettingDisburseExpressBankEstimatedActivityAverageTransactionAmount = new(
        "vetting.disburse.expressBank.estimatedActivity.averageTransactionAmount");

    public static readonly RequirementId VettingDisburseExpressBankEstimatedActivityMaximumTransactionAmount = new(
        "vetting.disburse.expressBank.estimatedActivity.maximumTransactionAmount");

    public static readonly RequirementId VettingDisburseExpressBankEstimatedActivityMonthlyVolumeRange = new(
        "vetting.disburse.expressBank.estimatedActivity.monthlyVolumeRange");

    public static readonly RequirementId VettingDisburseExpressBankFulfillment = new(
        "vetting.disburse.expressBank.fulfillment");

    public static readonly RequirementId VettingDisburseExpressBankRefundPolicy = new(
        "vetting.disburse.expressBank.refundPolicy");

    public static readonly RequirementId VettingDisburseWireCardAcceptanceMethods = new(
        "vetting.disburse.wire.cardAcceptanceMethods");

    public static readonly RequirementId VettingDisburseWireCurrentlyAcceptsCards = new(
        "vetting.disburse.wire.currentlyAcceptsCards");

    public static readonly RequirementId VettingDisburseWireEstimatedActivityAverageTransactionAmount = new(
        "vetting.disburse.wire.estimatedActivity.averageTransactionAmount");

    public static readonly RequirementId VettingDisburseWireEstimatedActivityMaximumTransactionAmount = new(
        "vetting.disburse.wire.estimatedActivity.maximumTransactionAmount");

    public static readonly RequirementId VettingDisburseWireEstimatedActivityMonthlyVolumeRange = new(
        "vetting.disburse.wire.estimatedActivity.monthlyVolumeRange");

    public static readonly RequirementId VettingDisburseWireFulfillment = new("vetting.disburse.wire.fulfillment");

    public static readonly RequirementId VettingDisburseWireRefundPolicy = new("vetting.disburse.wire.refundPolicy");

    public static readonly RequirementId VettingFundsDeliveryCardDebitCardAcceptanceMethods = new(
        "vetting.fundsDelivery.cardDebit.cardAcceptanceMethods");

    public static readonly RequirementId VettingFundsDeliveryCardDebitCurrentlyAcceptsCards = new(
        "vetting.fundsDelivery.cardDebit.currentlyAcceptsCards");

    public static readonly RequirementId VettingFundsDeliveryCardDebitEstimatedActivityAverageTransactionAmount = new(
        "vetting.fundsDelivery.cardDebit.estimatedActivity.averageTransactionAmount");

    public static readonly RequirementId VettingFundsDeliveryCardDebitEstimatedActivityMaximumTransactionAmount = new(
        "vetting.fundsDelivery.cardDebit.estimatedActivity.maximumTransactionAmount");

    public static readonly RequirementId VettingFundsDeliveryCardDebitEstimatedActivityMonthlyVolumeRange = new(
        "vetting.fundsDelivery.cardDebit.estimatedActivity.monthlyVolumeRange");

    public static readonly RequirementId VettingFundsDeliveryCardDebitFulfillment = new(
        "vetting.fundsDelivery.cardDebit.fulfillment");

    public static readonly RequirementId VettingFundsDeliveryCardDebitRefundPolicy = new(
        "vetting.fundsDelivery.cardDebit.refundPolicy");

    public static readonly RequirementId VettingFundsDeliveryCardCreditCardAcceptanceMethods = new(
        "vetting.fundsDelivery.cardCredit.cardAcceptanceMethods");

    public static readonly RequirementId VettingFundsDeliveryCardCreditCurrentlyAcceptsCards = new(
        "vetting.fundsDelivery.cardCredit.currentlyAcceptsCards");

    public static readonly RequirementId VettingFundsDeliveryCardCreditEstimatedActivityAverageTransactionAmount = new(
        "vetting.fundsDelivery.cardCredit.estimatedActivity.averageTransactionAmount");

    public static readonly RequirementId VettingFundsDeliveryCardCreditEstimatedActivityMaximumTransactionAmount = new(
        "vetting.fundsDelivery.cardCredit.estimatedActivity.maximumTransactionAmount");

    public static readonly RequirementId VettingFundsDeliveryCardCreditEstimatedActivityMonthlyVolumeRange = new(
        "vetting.fundsDelivery.cardCredit.estimatedActivity.monthlyVolumeRange");

    public static readonly RequirementId VettingFundsDeliveryCardCreditFulfillment = new(
        "vetting.fundsDelivery.cardCredit.fulfillment");

    public static readonly RequirementId VettingFundsDeliveryCardCreditRefundPolicy = new(
        "vetting.fundsDelivery.cardCredit.refundPolicy");

    public static readonly RequirementId VettingCardProgramEstimatedActivityMonthlyVolumeRange = new(
        "vetting.cardProgram.estimatedActivity.monthlyVolumeRange");

    public TResult Match<TResult>(Func<TResult> onAccountTermsAcceptance,
        Func<TResult> onIndividualMobile,
        Func<TResult> onIndividualEmail,
        Func<TResult> onIndividualEmailOrMobile,
        Func<TResult> onIndividualFirstname,
        Func<TResult> onIndividualLastname,
        Func<TResult> onIndividualAddress,
        Func<TResult> onIndividualSsnLast4,
        Func<TResult> onIndividualSsn,
        Func<TResult> onIndividualBirthdate,
        Func<TResult> onBusinessLegalname,
        Func<TResult> onBusinessDescriptionOrWebsite,
        Func<TResult> onBusinessEntityType,
        Func<TResult> onBusinessBusinessType,
        Func<TResult> onBusinessDba,
        Func<TResult> onBusinessEin,
        Func<TResult> onBusinessAddress,
        Func<TResult> onBusinessPhone,
        Func<TResult> onBusinessAdmins,
        Func<TResult> onBusinessControllers,
        Func<TResult> onBusinessOwners,
        Func<TResult> onBusinessClassification,
        Func<TResult> onBusinessIndustryCodeMcc,
        Func<TResult> onBusinessIndustry,
        Func<TResult> onBusinessIndicateOwnersProvided,
        Func<TResult> onBusinessAverageTransactionSize,
        Func<TResult> onBusinessMaxTransactionSize,
        Func<TResult> onBusinessAverageMonthlyTransactionVolume,
        Func<TResult> onBusinessVolumeByCustomerType,
        Func<TResult> onBusinessCardVolumeDistribution,
        Func<TResult> onBusinessFulfillment,
        Func<TResult> onBusinessDescription,
        Func<TResult> onBusinessVettingDocumentsTierOne,
        Func<TResult> onBankAccountsName,
        Func<TResult> onBankAccountsRoutingNumber,
        Func<TResult> onBankAccountsAccountNumber,
        Func<TResult> onDocumentBusinessVerification,
        Func<TResult> onDocumentIndividualTin,
        Func<TResult> onDocumentIndividualVerification,
        Func<TResult> onDocumentPrincipalRepUuidTin,
        Func<TResult> onDocumentPrincipalRepUuidVerification,
        Func<TResult> onPrincipalRepUuidMobile,
        Func<TResult> onPrincipalRepUuidEmail,
        Func<TResult> onPrincipalRepUuidEmailOrMobile,
        Func<TResult> onPrincipalRepUuidFirstname,
        Func<TResult> onPrincipalRepUuidLastname,
        Func<TResult> onPrincipalRepUuidAddress,
        Func<TResult> onPrincipalRepUuidSsnLast4,
        Func<TResult> onPrincipalRepUuidSsn,
        Func<TResult> onPrincipalRepUuidBirthdate,
        Func<TResult> onPrincipalRepUuidJobTitle,
        Func<TResult> onPrincipalRepUuidIsController,
        Func<TResult> onPrincipalRepUuidIsOwner,
        Func<TResult> onPrincipalRepUuidOwnership,
        Func<TResult> onDocumentDocUuid,
        Func<TResult> onVettingBusinessPresence,
        Func<TResult> onVettingGeographicReach,
        Func<TResult> onVettingVolumeShareByCustomerType,
        Func<TResult> onVettingPendingLitigation,
        Func<TResult> onVettingDocumentsProcessingStatementsPast3Months,
        Func<TResult> onVettingReceiveCardPaymentsCardAcceptanceMethods,
        Func<TResult> onVettingReceiveCardPaymentsCurrentlyAcceptsCards,
        Func<TResult> onVettingReceiveCardPaymentsEstimatedActivityAverageTransactionAmount,
        Func<TResult> onVettingReceiveCardPaymentsEstimatedActivityMaximumTransactionAmount,
        Func<TResult> onVettingReceiveCardPaymentsEstimatedActivityMonthlyVolumeRange,
        Func<TResult> onVettingReceiveCardPaymentsFulfillment,
        Func<TResult> onVettingReceiveCardPaymentsRefundPolicy,
        Func<TResult> onVettingReceiveAchCardAcceptanceMethods,
        Func<TResult> onVettingReceiveAchCurrentlyAcceptsCards,
        Func<TResult> onVettingReceiveAchEstimatedActivityAverageTransactionAmount,
        Func<TResult> onVettingReceiveAchEstimatedActivityMaximumTransactionAmount,
        Func<TResult> onVettingReceiveAchEstimatedActivityMonthlyVolumeRange,
        Func<TResult> onVettingReceiveAchFulfillment,
        Func<TResult> onVettingReceiveAchRefundPolicy,
        Func<TResult> onVettingDisburseAchCardAcceptanceMethods,
        Func<TResult> onVettingDisburseAchCurrentlyAcceptsCards,
        Func<TResult> onVettingDisburseAchEstimatedActivityAverageTransactionAmount,
        Func<TResult> onVettingDisburseAchEstimatedActivityMaximumTransactionAmount,
        Func<TResult> onVettingDisburseAchEstimatedActivityMonthlyVolumeRange,
        Func<TResult> onVettingDisburseAchFulfillment,
        Func<TResult> onVettingDisburseAchRefundPolicy,
        Func<TResult> onVettingDisburseRealtimeCardAcceptanceMethods,
        Func<TResult> onVettingDisburseRealtimeCurrentlyAcceptsCards,
        Func<TResult> onVettingDisburseRealtimeEstimatedActivityAverageTransactionAmount,
        Func<TResult> onVettingDisburseRealtimeEstimatedActivityMaximumTransactionAmount,
        Func<TResult> onVettingDisburseRealtimeEstimatedActivityMonthlyVolumeRange,
        Func<TResult> onVettingDisburseRealtimeFulfillment,
        Func<TResult> onVettingDisburseRealtimeRefundPolicy,
        Func<TResult> onVettingDisburseCardCreditCardAcceptanceMethods,
        Func<TResult> onVettingDisburseCardCreditCurrentlyAcceptsCards,
        Func<TResult> onVettingDisburseCardCreditEstimatedActivityAverageTransactionAmount,
        Func<TResult> onVettingDisburseCardCreditEstimatedActivityMaximumTransactionAmount,
        Func<TResult> onVettingDisburseCardCreditEstimatedActivityMonthlyVolumeRange,
        Func<TResult> onVettingDisburseCardCreditFulfillment,
        Func<TResult> onVettingDisburseCardCreditRefundPolicy,
        Func<TResult> onVettingDisburseExpressBankCardAcceptanceMethods,
        Func<TResult> onVettingDisburseExpressBankCurrentlyAcceptsCards,
        Func<TResult> onVettingDisburseExpressBankEstimatedActivityAverageTransactionAmount,
        Func<TResult> onVettingDisburseExpressBankEstimatedActivityMaximumTransactionAmount,
        Func<TResult> onVettingDisburseExpressBankEstimatedActivityMonthlyVolumeRange,
        Func<TResult> onVettingDisburseExpressBankFulfillment,
        Func<TResult> onVettingDisburseExpressBankRefundPolicy,
        Func<TResult> onVettingDisburseWireCardAcceptanceMethods,
        Func<TResult> onVettingDisburseWireCurrentlyAcceptsCards,
        Func<TResult> onVettingDisburseWireEstimatedActivityAverageTransactionAmount,
        Func<TResult> onVettingDisburseWireEstimatedActivityMaximumTransactionAmount,
        Func<TResult> onVettingDisburseWireEstimatedActivityMonthlyVolumeRange,
        Func<TResult> onVettingDisburseWireFulfillment,
        Func<TResult> onVettingDisburseWireRefundPolicy,
        Func<TResult> onVettingFundsDeliveryCardDebitCardAcceptanceMethods,
        Func<TResult> onVettingFundsDeliveryCardDebitCurrentlyAcceptsCards,
        Func<TResult> onVettingFundsDeliveryCardDebitEstimatedActivityAverageTransactionAmount,
        Func<TResult> onVettingFundsDeliveryCardDebitEstimatedActivityMaximumTransactionAmount,
        Func<TResult> onVettingFundsDeliveryCardDebitEstimatedActivityMonthlyVolumeRange,
        Func<TResult> onVettingFundsDeliveryCardDebitFulfillment,
        Func<TResult> onVettingFundsDeliveryCardDebitRefundPolicy,
        Func<TResult> onVettingFundsDeliveryCardCreditCardAcceptanceMethods,
        Func<TResult> onVettingFundsDeliveryCardCreditCurrentlyAcceptsCards,
        Func<TResult> onVettingFundsDeliveryCardCreditEstimatedActivityAverageTransactionAmount,
        Func<TResult> onVettingFundsDeliveryCardCreditEstimatedActivityMaximumTransactionAmount,
        Func<TResult> onVettingFundsDeliveryCardCreditEstimatedActivityMonthlyVolumeRange,
        Func<TResult> onVettingFundsDeliveryCardCreditFulfillment,
        Func<TResult> onVettingFundsDeliveryCardCreditRefundPolicy,
        Func<TResult> onVettingCardProgramEstimatedActivityMonthlyVolumeRange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountTermsAcceptance => onAccountTermsAcceptance(),
            _ when this == IndividualMobile => onIndividualMobile(),
            _ when this == IndividualEmail => onIndividualEmail(),
            _ when this == IndividualEmailOrMobile => onIndividualEmailOrMobile(),
            _ when this == IndividualFirstname => onIndividualFirstname(),
            _ when this == IndividualLastname => onIndividualLastname(),
            _ when this == IndividualAddress => onIndividualAddress(),
            _ when this == IndividualSsnLast4 => onIndividualSsnLast4(),
            _ when this == IndividualSsn => onIndividualSsn(),
            _ when this == IndividualBirthdate => onIndividualBirthdate(),
            _ when this == BusinessLegalname => onBusinessLegalname(),
            _ when this == BusinessDescriptionOrWebsite => onBusinessDescriptionOrWebsite(),
            _ when this == BusinessEntityType => onBusinessEntityType(),
            _ when this == BusinessBusinessType => onBusinessBusinessType(),
            _ when this == BusinessDba => onBusinessDba(),
            _ when this == BusinessEin => onBusinessEin(),
            _ when this == BusinessAddress => onBusinessAddress(),
            _ when this == BusinessPhone => onBusinessPhone(),
            _ when this == BusinessAdmins => onBusinessAdmins(),
            _ when this == BusinessControllers => onBusinessControllers(),
            _ when this == BusinessOwners => onBusinessOwners(),
            _ when this == BusinessClassification => onBusinessClassification(),
            _ when this == BusinessIndustryCodeMcc => onBusinessIndustryCodeMcc(),
            _ when this == BusinessIndustry => onBusinessIndustry(),
            _ when this == BusinessIndicateOwnersProvided => onBusinessIndicateOwnersProvided(),
            _ when this == BusinessAverageTransactionSize => onBusinessAverageTransactionSize(),
            _ when this == BusinessMaxTransactionSize => onBusinessMaxTransactionSize(),
            _ when this == BusinessAverageMonthlyTransactionVolume => onBusinessAverageMonthlyTransactionVolume(),
            _ when this == BusinessVolumeByCustomerType => onBusinessVolumeByCustomerType(),
            _ when this == BusinessCardVolumeDistribution => onBusinessCardVolumeDistribution(),
            _ when this == BusinessFulfillment => onBusinessFulfillment(),
            _ when this == BusinessDescription => onBusinessDescription(),
            _ when this == BusinessVettingDocumentsTierOne => onBusinessVettingDocumentsTierOne(),
            _ when this == BankAccountsName => onBankAccountsName(),
            _ when this == BankAccountsRoutingNumber => onBankAccountsRoutingNumber(),
            _ when this == BankAccountsAccountNumber => onBankAccountsAccountNumber(),
            _ when this == DocumentBusinessVerification => onDocumentBusinessVerification(),
            _ when this == DocumentIndividualTin => onDocumentIndividualTin(),
            _ when this == DocumentIndividualVerification => onDocumentIndividualVerification(),
            _ when this == DocumentPrincipalRepUuidTin => onDocumentPrincipalRepUuidTin(),
            _ when this == DocumentPrincipalRepUuidVerification => onDocumentPrincipalRepUuidVerification(),
            _ when this == PrincipalRepUuidMobile => onPrincipalRepUuidMobile(),
            _ when this == PrincipalRepUuidEmail => onPrincipalRepUuidEmail(),
            _ when this == PrincipalRepUuidEmailOrMobile => onPrincipalRepUuidEmailOrMobile(),
            _ when this == PrincipalRepUuidFirstname => onPrincipalRepUuidFirstname(),
            _ when this == PrincipalRepUuidLastname => onPrincipalRepUuidLastname(),
            _ when this == PrincipalRepUuidAddress => onPrincipalRepUuidAddress(),
            _ when this == PrincipalRepUuidSsnLast4 => onPrincipalRepUuidSsnLast4(),
            _ when this == PrincipalRepUuidSsn => onPrincipalRepUuidSsn(),
            _ when this == PrincipalRepUuidBirthdate => onPrincipalRepUuidBirthdate(),
            _ when this == PrincipalRepUuidJobTitle => onPrincipalRepUuidJobTitle(),
            _ when this == PrincipalRepUuidIsController => onPrincipalRepUuidIsController(),
            _ when this == PrincipalRepUuidIsOwner => onPrincipalRepUuidIsOwner(),
            _ when this == PrincipalRepUuidOwnership => onPrincipalRepUuidOwnership(),
            _ when this == DocumentDocUuid => onDocumentDocUuid(),
            _ when this == VettingBusinessPresence => onVettingBusinessPresence(),
            _ when this == VettingGeographicReach => onVettingGeographicReach(),
            _ when this == VettingVolumeShareByCustomerType => onVettingVolumeShareByCustomerType(),
            _ when this == VettingPendingLitigation => onVettingPendingLitigation(),
            _ when this ==
                VettingDocumentsProcessingStatementsPast3Months => onVettingDocumentsProcessingStatementsPast3Months(),
            _ when this ==
                VettingReceiveCardPaymentsCardAcceptanceMethods => onVettingReceiveCardPaymentsCardAcceptanceMethods(),
            _ when this ==
                VettingReceiveCardPaymentsCurrentlyAcceptsCards => onVettingReceiveCardPaymentsCurrentlyAcceptsCards(),
            _ when this ==
                VettingReceiveCardPaymentsEstimatedActivityAverageTransactionAmount => onVettingReceiveCardPaymentsEstimatedActivityAverageTransactionAmount(),
            _ when this ==
                VettingReceiveCardPaymentsEstimatedActivityMaximumTransactionAmount => onVettingReceiveCardPaymentsEstimatedActivityMaximumTransactionAmount(),
            _ when this ==
                VettingReceiveCardPaymentsEstimatedActivityMonthlyVolumeRange => onVettingReceiveCardPaymentsEstimatedActivityMonthlyVolumeRange(),
            _ when this == VettingReceiveCardPaymentsFulfillment => onVettingReceiveCardPaymentsFulfillment(),
            _ when this == VettingReceiveCardPaymentsRefundPolicy => onVettingReceiveCardPaymentsRefundPolicy(),
            _ when this == VettingReceiveAchCardAcceptanceMethods => onVettingReceiveAchCardAcceptanceMethods(),
            _ when this == VettingReceiveAchCurrentlyAcceptsCards => onVettingReceiveAchCurrentlyAcceptsCards(),
            _ when this ==
                VettingReceiveAchEstimatedActivityAverageTransactionAmount => onVettingReceiveAchEstimatedActivityAverageTransactionAmount(),
            _ when this ==
                VettingReceiveAchEstimatedActivityMaximumTransactionAmount => onVettingReceiveAchEstimatedActivityMaximumTransactionAmount(),
            _ when this ==
                VettingReceiveAchEstimatedActivityMonthlyVolumeRange => onVettingReceiveAchEstimatedActivityMonthlyVolumeRange(),
            _ when this == VettingReceiveAchFulfillment => onVettingReceiveAchFulfillment(),
            _ when this == VettingReceiveAchRefundPolicy => onVettingReceiveAchRefundPolicy(),
            _ when this == VettingDisburseAchCardAcceptanceMethods => onVettingDisburseAchCardAcceptanceMethods(),
            _ when this == VettingDisburseAchCurrentlyAcceptsCards => onVettingDisburseAchCurrentlyAcceptsCards(),
            _ when this ==
                VettingDisburseAchEstimatedActivityAverageTransactionAmount => onVettingDisburseAchEstimatedActivityAverageTransactionAmount(),
            _ when this ==
                VettingDisburseAchEstimatedActivityMaximumTransactionAmount => onVettingDisburseAchEstimatedActivityMaximumTransactionAmount(),
            _ when this ==
                VettingDisburseAchEstimatedActivityMonthlyVolumeRange => onVettingDisburseAchEstimatedActivityMonthlyVolumeRange(),
            _ when this == VettingDisburseAchFulfillment => onVettingDisburseAchFulfillment(),
            _ when this == VettingDisburseAchRefundPolicy => onVettingDisburseAchRefundPolicy(),
            _ when this ==
                VettingDisburseRealtimeCardAcceptanceMethods => onVettingDisburseRealtimeCardAcceptanceMethods(),
            _ when this ==
                VettingDisburseRealtimeCurrentlyAcceptsCards => onVettingDisburseRealtimeCurrentlyAcceptsCards(),
            _ when this ==
                VettingDisburseRealtimeEstimatedActivityAverageTransactionAmount => onVettingDisburseRealtimeEstimatedActivityAverageTransactionAmount(),
            _ when this ==
                VettingDisburseRealtimeEstimatedActivityMaximumTransactionAmount => onVettingDisburseRealtimeEstimatedActivityMaximumTransactionAmount(),
            _ when this ==
                VettingDisburseRealtimeEstimatedActivityMonthlyVolumeRange => onVettingDisburseRealtimeEstimatedActivityMonthlyVolumeRange(),
            _ when this == VettingDisburseRealtimeFulfillment => onVettingDisburseRealtimeFulfillment(),
            _ when this == VettingDisburseRealtimeRefundPolicy => onVettingDisburseRealtimeRefundPolicy(),
            _ when this ==
                VettingDisburseCardCreditCardAcceptanceMethods => onVettingDisburseCardCreditCardAcceptanceMethods(),
            _ when this ==
                VettingDisburseCardCreditCurrentlyAcceptsCards => onVettingDisburseCardCreditCurrentlyAcceptsCards(),
            _ when this ==
                VettingDisburseCardCreditEstimatedActivityAverageTransactionAmount => onVettingDisburseCardCreditEstimatedActivityAverageTransactionAmount(),
            _ when this ==
                VettingDisburseCardCreditEstimatedActivityMaximumTransactionAmount => onVettingDisburseCardCreditEstimatedActivityMaximumTransactionAmount(),
            _ when this ==
                VettingDisburseCardCreditEstimatedActivityMonthlyVolumeRange => onVettingDisburseCardCreditEstimatedActivityMonthlyVolumeRange(),
            _ when this == VettingDisburseCardCreditFulfillment => onVettingDisburseCardCreditFulfillment(),
            _ when this == VettingDisburseCardCreditRefundPolicy => onVettingDisburseCardCreditRefundPolicy(),
            _ when this ==
                VettingDisburseExpressBankCardAcceptanceMethods => onVettingDisburseExpressBankCardAcceptanceMethods(),
            _ when this ==
                VettingDisburseExpressBankCurrentlyAcceptsCards => onVettingDisburseExpressBankCurrentlyAcceptsCards(),
            _ when this ==
                VettingDisburseExpressBankEstimatedActivityAverageTransactionAmount => onVettingDisburseExpressBankEstimatedActivityAverageTransactionAmount(),
            _ when this ==
                VettingDisburseExpressBankEstimatedActivityMaximumTransactionAmount => onVettingDisburseExpressBankEstimatedActivityMaximumTransactionAmount(),
            _ when this ==
                VettingDisburseExpressBankEstimatedActivityMonthlyVolumeRange => onVettingDisburseExpressBankEstimatedActivityMonthlyVolumeRange(),
            _ when this == VettingDisburseExpressBankFulfillment => onVettingDisburseExpressBankFulfillment(),
            _ when this == VettingDisburseExpressBankRefundPolicy => onVettingDisburseExpressBankRefundPolicy(),
            _ when this == VettingDisburseWireCardAcceptanceMethods => onVettingDisburseWireCardAcceptanceMethods(),
            _ when this == VettingDisburseWireCurrentlyAcceptsCards => onVettingDisburseWireCurrentlyAcceptsCards(),
            _ when this ==
                VettingDisburseWireEstimatedActivityAverageTransactionAmount => onVettingDisburseWireEstimatedActivityAverageTransactionAmount(),
            _ when this ==
                VettingDisburseWireEstimatedActivityMaximumTransactionAmount => onVettingDisburseWireEstimatedActivityMaximumTransactionAmount(),
            _ when this ==
                VettingDisburseWireEstimatedActivityMonthlyVolumeRange => onVettingDisburseWireEstimatedActivityMonthlyVolumeRange(),
            _ when this == VettingDisburseWireFulfillment => onVettingDisburseWireFulfillment(),
            _ when this == VettingDisburseWireRefundPolicy => onVettingDisburseWireRefundPolicy(),
            _ when this ==
                VettingFundsDeliveryCardDebitCardAcceptanceMethods => onVettingFundsDeliveryCardDebitCardAcceptanceMethods(),
            _ when this ==
                VettingFundsDeliveryCardDebitCurrentlyAcceptsCards => onVettingFundsDeliveryCardDebitCurrentlyAcceptsCards(),
            _ when this ==
                VettingFundsDeliveryCardDebitEstimatedActivityAverageTransactionAmount => onVettingFundsDeliveryCardDebitEstimatedActivityAverageTransactionAmount(),
            _ when this ==
                VettingFundsDeliveryCardDebitEstimatedActivityMaximumTransactionAmount => onVettingFundsDeliveryCardDebitEstimatedActivityMaximumTransactionAmount(),
            _ when this ==
                VettingFundsDeliveryCardDebitEstimatedActivityMonthlyVolumeRange => onVettingFundsDeliveryCardDebitEstimatedActivityMonthlyVolumeRange(),
            _ when this == VettingFundsDeliveryCardDebitFulfillment => onVettingFundsDeliveryCardDebitFulfillment(),
            _ when this == VettingFundsDeliveryCardDebitRefundPolicy => onVettingFundsDeliveryCardDebitRefundPolicy(),
            _ when this ==
                VettingFundsDeliveryCardCreditCardAcceptanceMethods => onVettingFundsDeliveryCardCreditCardAcceptanceMethods(),
            _ when this ==
                VettingFundsDeliveryCardCreditCurrentlyAcceptsCards => onVettingFundsDeliveryCardCreditCurrentlyAcceptsCards(),
            _ when this ==
                VettingFundsDeliveryCardCreditEstimatedActivityAverageTransactionAmount => onVettingFundsDeliveryCardCreditEstimatedActivityAverageTransactionAmount(),
            _ when this ==
                VettingFundsDeliveryCardCreditEstimatedActivityMaximumTransactionAmount => onVettingFundsDeliveryCardCreditEstimatedActivityMaximumTransactionAmount(),
            _ when this ==
                VettingFundsDeliveryCardCreditEstimatedActivityMonthlyVolumeRange => onVettingFundsDeliveryCardCreditEstimatedActivityMonthlyVolumeRange(),
            _ when this == VettingFundsDeliveryCardCreditFulfillment => onVettingFundsDeliveryCardCreditFulfillment(),
            _ when this == VettingFundsDeliveryCardCreditRefundPolicy => onVettingFundsDeliveryCardCreditRefundPolicy(),
            _ when this ==
                VettingCardProgramEstimatedActivityMonthlyVolumeRange => onVettingCardProgramEstimatedActivityMonthlyVolumeRange(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountTermsAcceptance,
        Action onIndividualMobile,
        Action onIndividualEmail,
        Action onIndividualEmailOrMobile,
        Action onIndividualFirstname,
        Action onIndividualLastname,
        Action onIndividualAddress,
        Action onIndividualSsnLast4,
        Action onIndividualSsn,
        Action onIndividualBirthdate,
        Action onBusinessLegalname,
        Action onBusinessDescriptionOrWebsite,
        Action onBusinessEntityType,
        Action onBusinessBusinessType,
        Action onBusinessDba,
        Action onBusinessEin,
        Action onBusinessAddress,
        Action onBusinessPhone,
        Action onBusinessAdmins,
        Action onBusinessControllers,
        Action onBusinessOwners,
        Action onBusinessClassification,
        Action onBusinessIndustryCodeMcc,
        Action onBusinessIndustry,
        Action onBusinessIndicateOwnersProvided,
        Action onBusinessAverageTransactionSize,
        Action onBusinessMaxTransactionSize,
        Action onBusinessAverageMonthlyTransactionVolume,
        Action onBusinessVolumeByCustomerType,
        Action onBusinessCardVolumeDistribution,
        Action onBusinessFulfillment,
        Action onBusinessDescription,
        Action onBusinessVettingDocumentsTierOne,
        Action onBankAccountsName,
        Action onBankAccountsRoutingNumber,
        Action onBankAccountsAccountNumber,
        Action onDocumentBusinessVerification,
        Action onDocumentIndividualTin,
        Action onDocumentIndividualVerification,
        Action onDocumentPrincipalRepUuidTin,
        Action onDocumentPrincipalRepUuidVerification,
        Action onPrincipalRepUuidMobile,
        Action onPrincipalRepUuidEmail,
        Action onPrincipalRepUuidEmailOrMobile,
        Action onPrincipalRepUuidFirstname,
        Action onPrincipalRepUuidLastname,
        Action onPrincipalRepUuidAddress,
        Action onPrincipalRepUuidSsnLast4,
        Action onPrincipalRepUuidSsn,
        Action onPrincipalRepUuidBirthdate,
        Action onPrincipalRepUuidJobTitle,
        Action onPrincipalRepUuidIsController,
        Action onPrincipalRepUuidIsOwner,
        Action onPrincipalRepUuidOwnership,
        Action onDocumentDocUuid,
        Action onVettingBusinessPresence,
        Action onVettingGeographicReach,
        Action onVettingVolumeShareByCustomerType,
        Action onVettingPendingLitigation,
        Action onVettingDocumentsProcessingStatementsPast3Months,
        Action onVettingReceiveCardPaymentsCardAcceptanceMethods,
        Action onVettingReceiveCardPaymentsCurrentlyAcceptsCards,
        Action onVettingReceiveCardPaymentsEstimatedActivityAverageTransactionAmount,
        Action onVettingReceiveCardPaymentsEstimatedActivityMaximumTransactionAmount,
        Action onVettingReceiveCardPaymentsEstimatedActivityMonthlyVolumeRange,
        Action onVettingReceiveCardPaymentsFulfillment,
        Action onVettingReceiveCardPaymentsRefundPolicy,
        Action onVettingReceiveAchCardAcceptanceMethods,
        Action onVettingReceiveAchCurrentlyAcceptsCards,
        Action onVettingReceiveAchEstimatedActivityAverageTransactionAmount,
        Action onVettingReceiveAchEstimatedActivityMaximumTransactionAmount,
        Action onVettingReceiveAchEstimatedActivityMonthlyVolumeRange,
        Action onVettingReceiveAchFulfillment,
        Action onVettingReceiveAchRefundPolicy,
        Action onVettingDisburseAchCardAcceptanceMethods,
        Action onVettingDisburseAchCurrentlyAcceptsCards,
        Action onVettingDisburseAchEstimatedActivityAverageTransactionAmount,
        Action onVettingDisburseAchEstimatedActivityMaximumTransactionAmount,
        Action onVettingDisburseAchEstimatedActivityMonthlyVolumeRange,
        Action onVettingDisburseAchFulfillment,
        Action onVettingDisburseAchRefundPolicy,
        Action onVettingDisburseRealtimeCardAcceptanceMethods,
        Action onVettingDisburseRealtimeCurrentlyAcceptsCards,
        Action onVettingDisburseRealtimeEstimatedActivityAverageTransactionAmount,
        Action onVettingDisburseRealtimeEstimatedActivityMaximumTransactionAmount,
        Action onVettingDisburseRealtimeEstimatedActivityMonthlyVolumeRange,
        Action onVettingDisburseRealtimeFulfillment,
        Action onVettingDisburseRealtimeRefundPolicy,
        Action onVettingDisburseCardCreditCardAcceptanceMethods,
        Action onVettingDisburseCardCreditCurrentlyAcceptsCards,
        Action onVettingDisburseCardCreditEstimatedActivityAverageTransactionAmount,
        Action onVettingDisburseCardCreditEstimatedActivityMaximumTransactionAmount,
        Action onVettingDisburseCardCreditEstimatedActivityMonthlyVolumeRange,
        Action onVettingDisburseCardCreditFulfillment,
        Action onVettingDisburseCardCreditRefundPolicy,
        Action onVettingDisburseExpressBankCardAcceptanceMethods,
        Action onVettingDisburseExpressBankCurrentlyAcceptsCards,
        Action onVettingDisburseExpressBankEstimatedActivityAverageTransactionAmount,
        Action onVettingDisburseExpressBankEstimatedActivityMaximumTransactionAmount,
        Action onVettingDisburseExpressBankEstimatedActivityMonthlyVolumeRange,
        Action onVettingDisburseExpressBankFulfillment,
        Action onVettingDisburseExpressBankRefundPolicy,
        Action onVettingDisburseWireCardAcceptanceMethods,
        Action onVettingDisburseWireCurrentlyAcceptsCards,
        Action onVettingDisburseWireEstimatedActivityAverageTransactionAmount,
        Action onVettingDisburseWireEstimatedActivityMaximumTransactionAmount,
        Action onVettingDisburseWireEstimatedActivityMonthlyVolumeRange,
        Action onVettingDisburseWireFulfillment,
        Action onVettingDisburseWireRefundPolicy,
        Action onVettingFundsDeliveryCardDebitCardAcceptanceMethods,
        Action onVettingFundsDeliveryCardDebitCurrentlyAcceptsCards,
        Action onVettingFundsDeliveryCardDebitEstimatedActivityAverageTransactionAmount,
        Action onVettingFundsDeliveryCardDebitEstimatedActivityMaximumTransactionAmount,
        Action onVettingFundsDeliveryCardDebitEstimatedActivityMonthlyVolumeRange,
        Action onVettingFundsDeliveryCardDebitFulfillment,
        Action onVettingFundsDeliveryCardDebitRefundPolicy,
        Action onVettingFundsDeliveryCardCreditCardAcceptanceMethods,
        Action onVettingFundsDeliveryCardCreditCurrentlyAcceptsCards,
        Action onVettingFundsDeliveryCardCreditEstimatedActivityAverageTransactionAmount,
        Action onVettingFundsDeliveryCardCreditEstimatedActivityMaximumTransactionAmount,
        Action onVettingFundsDeliveryCardCreditEstimatedActivityMonthlyVolumeRange,
        Action onVettingFundsDeliveryCardCreditFulfillment,
        Action onVettingFundsDeliveryCardCreditRefundPolicy,
        Action onVettingCardProgramEstimatedActivityMonthlyVolumeRange,
        Action<string> otherwise)
    {
        if (this == AccountTermsAcceptance) onAccountTermsAcceptance();
        else if (this == IndividualMobile) onIndividualMobile();
        else if (this == IndividualEmail) onIndividualEmail();
        else if (this == IndividualEmailOrMobile) onIndividualEmailOrMobile();
        else if (this == IndividualFirstname) onIndividualFirstname();
        else if (this == IndividualLastname) onIndividualLastname();
        else if (this == IndividualAddress) onIndividualAddress();
        else if (this == IndividualSsnLast4) onIndividualSsnLast4();
        else if (this == IndividualSsn) onIndividualSsn();
        else if (this == IndividualBirthdate) onIndividualBirthdate();
        else if (this == BusinessLegalname) onBusinessLegalname();
        else if (this == BusinessDescriptionOrWebsite) onBusinessDescriptionOrWebsite();
        else if (this == BusinessEntityType) onBusinessEntityType();
        else if (this == BusinessBusinessType) onBusinessBusinessType();
        else if (this == BusinessDba) onBusinessDba();
        else if (this == BusinessEin) onBusinessEin();
        else if (this == BusinessAddress) onBusinessAddress();
        else if (this == BusinessPhone) onBusinessPhone();
        else if (this == BusinessAdmins) onBusinessAdmins();
        else if (this == BusinessControllers) onBusinessControllers();
        else if (this == BusinessOwners) onBusinessOwners();
        else if (this == BusinessClassification) onBusinessClassification();
        else if (this == BusinessIndustryCodeMcc) onBusinessIndustryCodeMcc();
        else if (this == BusinessIndustry) onBusinessIndustry();
        else if (this == BusinessIndicateOwnersProvided) onBusinessIndicateOwnersProvided();
        else if (this == BusinessAverageTransactionSize) onBusinessAverageTransactionSize();
        else if (this == BusinessMaxTransactionSize) onBusinessMaxTransactionSize();
        else if (this == BusinessAverageMonthlyTransactionVolume) onBusinessAverageMonthlyTransactionVolume();
        else if (this == BusinessVolumeByCustomerType) onBusinessVolumeByCustomerType();
        else if (this == BusinessCardVolumeDistribution) onBusinessCardVolumeDistribution();
        else if (this == BusinessFulfillment) onBusinessFulfillment();
        else if (this == BusinessDescription) onBusinessDescription();
        else if (this == BusinessVettingDocumentsTierOne) onBusinessVettingDocumentsTierOne();
        else if (this == BankAccountsName) onBankAccountsName();
        else if (this == BankAccountsRoutingNumber) onBankAccountsRoutingNumber();
        else if (this == BankAccountsAccountNumber) onBankAccountsAccountNumber();
        else if (this == DocumentBusinessVerification) onDocumentBusinessVerification();
        else if (this == DocumentIndividualTin) onDocumentIndividualTin();
        else if (this == DocumentIndividualVerification) onDocumentIndividualVerification();
        else if (this == DocumentPrincipalRepUuidTin) onDocumentPrincipalRepUuidTin();
        else if (this == DocumentPrincipalRepUuidVerification) onDocumentPrincipalRepUuidVerification();
        else if (this == PrincipalRepUuidMobile) onPrincipalRepUuidMobile();
        else if (this == PrincipalRepUuidEmail) onPrincipalRepUuidEmail();
        else if (this == PrincipalRepUuidEmailOrMobile) onPrincipalRepUuidEmailOrMobile();
        else if (this == PrincipalRepUuidFirstname) onPrincipalRepUuidFirstname();
        else if (this == PrincipalRepUuidLastname) onPrincipalRepUuidLastname();
        else if (this == PrincipalRepUuidAddress) onPrincipalRepUuidAddress();
        else if (this == PrincipalRepUuidSsnLast4) onPrincipalRepUuidSsnLast4();
        else if (this == PrincipalRepUuidSsn) onPrincipalRepUuidSsn();
        else if (this == PrincipalRepUuidBirthdate) onPrincipalRepUuidBirthdate();
        else if (this == PrincipalRepUuidJobTitle) onPrincipalRepUuidJobTitle();
        else if (this == PrincipalRepUuidIsController) onPrincipalRepUuidIsController();
        else if (this == PrincipalRepUuidIsOwner) onPrincipalRepUuidIsOwner();
        else if (this == PrincipalRepUuidOwnership) onPrincipalRepUuidOwnership();
        else if (this == DocumentDocUuid) onDocumentDocUuid();
        else if (this == VettingBusinessPresence) onVettingBusinessPresence();
        else if (this == VettingGeographicReach) onVettingGeographicReach();
        else if (this == VettingVolumeShareByCustomerType) onVettingVolumeShareByCustomerType();
        else if (this == VettingPendingLitigation) onVettingPendingLitigation();
        else if (this ==
            VettingDocumentsProcessingStatementsPast3Months) onVettingDocumentsProcessingStatementsPast3Months();
        else if (this ==
            VettingReceiveCardPaymentsCardAcceptanceMethods) onVettingReceiveCardPaymentsCardAcceptanceMethods();
        else if (this ==
            VettingReceiveCardPaymentsCurrentlyAcceptsCards) onVettingReceiveCardPaymentsCurrentlyAcceptsCards();
        else if (this ==
            VettingReceiveCardPaymentsEstimatedActivityAverageTransactionAmount) onVettingReceiveCardPaymentsEstimatedActivityAverageTransactionAmount();
        else if (this ==
            VettingReceiveCardPaymentsEstimatedActivityMaximumTransactionAmount) onVettingReceiveCardPaymentsEstimatedActivityMaximumTransactionAmount();
        else if (this ==
            VettingReceiveCardPaymentsEstimatedActivityMonthlyVolumeRange) onVettingReceiveCardPaymentsEstimatedActivityMonthlyVolumeRange();
        else if (this == VettingReceiveCardPaymentsFulfillment) onVettingReceiveCardPaymentsFulfillment();
        else if (this == VettingReceiveCardPaymentsRefundPolicy) onVettingReceiveCardPaymentsRefundPolicy();
        else if (this == VettingReceiveAchCardAcceptanceMethods) onVettingReceiveAchCardAcceptanceMethods();
        else if (this == VettingReceiveAchCurrentlyAcceptsCards) onVettingReceiveAchCurrentlyAcceptsCards();
        else if (this ==
            VettingReceiveAchEstimatedActivityAverageTransactionAmount) onVettingReceiveAchEstimatedActivityAverageTransactionAmount();
        else if (this ==
            VettingReceiveAchEstimatedActivityMaximumTransactionAmount) onVettingReceiveAchEstimatedActivityMaximumTransactionAmount();
        else if (this ==
            VettingReceiveAchEstimatedActivityMonthlyVolumeRange) onVettingReceiveAchEstimatedActivityMonthlyVolumeRange();
        else if (this == VettingReceiveAchFulfillment) onVettingReceiveAchFulfillment();
        else if (this == VettingReceiveAchRefundPolicy) onVettingReceiveAchRefundPolicy();
        else if (this == VettingDisburseAchCardAcceptanceMethods) onVettingDisburseAchCardAcceptanceMethods();
        else if (this == VettingDisburseAchCurrentlyAcceptsCards) onVettingDisburseAchCurrentlyAcceptsCards();
        else if (this ==
            VettingDisburseAchEstimatedActivityAverageTransactionAmount) onVettingDisburseAchEstimatedActivityAverageTransactionAmount();
        else if (this ==
            VettingDisburseAchEstimatedActivityMaximumTransactionAmount) onVettingDisburseAchEstimatedActivityMaximumTransactionAmount();
        else if (this ==
            VettingDisburseAchEstimatedActivityMonthlyVolumeRange) onVettingDisburseAchEstimatedActivityMonthlyVolumeRange();
        else if (this == VettingDisburseAchFulfillment) onVettingDisburseAchFulfillment();
        else if (this == VettingDisburseAchRefundPolicy) onVettingDisburseAchRefundPolicy();
        else if (this == VettingDisburseRealtimeCardAcceptanceMethods) onVettingDisburseRealtimeCardAcceptanceMethods();
        else if (this == VettingDisburseRealtimeCurrentlyAcceptsCards) onVettingDisburseRealtimeCurrentlyAcceptsCards();
        else if (this ==
            VettingDisburseRealtimeEstimatedActivityAverageTransactionAmount) onVettingDisburseRealtimeEstimatedActivityAverageTransactionAmount();
        else if (this ==
            VettingDisburseRealtimeEstimatedActivityMaximumTransactionAmount) onVettingDisburseRealtimeEstimatedActivityMaximumTransactionAmount();
        else if (this ==
            VettingDisburseRealtimeEstimatedActivityMonthlyVolumeRange) onVettingDisburseRealtimeEstimatedActivityMonthlyVolumeRange();
        else if (this == VettingDisburseRealtimeFulfillment) onVettingDisburseRealtimeFulfillment();
        else if (this == VettingDisburseRealtimeRefundPolicy) onVettingDisburseRealtimeRefundPolicy();
        else if (this ==
            VettingDisburseCardCreditCardAcceptanceMethods) onVettingDisburseCardCreditCardAcceptanceMethods();
        else if (this ==
            VettingDisburseCardCreditCurrentlyAcceptsCards) onVettingDisburseCardCreditCurrentlyAcceptsCards();
        else if (this ==
            VettingDisburseCardCreditEstimatedActivityAverageTransactionAmount) onVettingDisburseCardCreditEstimatedActivityAverageTransactionAmount();
        else if (this ==
            VettingDisburseCardCreditEstimatedActivityMaximumTransactionAmount) onVettingDisburseCardCreditEstimatedActivityMaximumTransactionAmount();
        else if (this ==
            VettingDisburseCardCreditEstimatedActivityMonthlyVolumeRange) onVettingDisburseCardCreditEstimatedActivityMonthlyVolumeRange();
        else if (this == VettingDisburseCardCreditFulfillment) onVettingDisburseCardCreditFulfillment();
        else if (this == VettingDisburseCardCreditRefundPolicy) onVettingDisburseCardCreditRefundPolicy();
        else if (this ==
            VettingDisburseExpressBankCardAcceptanceMethods) onVettingDisburseExpressBankCardAcceptanceMethods();
        else if (this ==
            VettingDisburseExpressBankCurrentlyAcceptsCards) onVettingDisburseExpressBankCurrentlyAcceptsCards();
        else if (this ==
            VettingDisburseExpressBankEstimatedActivityAverageTransactionAmount) onVettingDisburseExpressBankEstimatedActivityAverageTransactionAmount();
        else if (this ==
            VettingDisburseExpressBankEstimatedActivityMaximumTransactionAmount) onVettingDisburseExpressBankEstimatedActivityMaximumTransactionAmount();
        else if (this ==
            VettingDisburseExpressBankEstimatedActivityMonthlyVolumeRange) onVettingDisburseExpressBankEstimatedActivityMonthlyVolumeRange();
        else if (this == VettingDisburseExpressBankFulfillment) onVettingDisburseExpressBankFulfillment();
        else if (this == VettingDisburseExpressBankRefundPolicy) onVettingDisburseExpressBankRefundPolicy();
        else if (this == VettingDisburseWireCardAcceptanceMethods) onVettingDisburseWireCardAcceptanceMethods();
        else if (this == VettingDisburseWireCurrentlyAcceptsCards) onVettingDisburseWireCurrentlyAcceptsCards();
        else if (this ==
            VettingDisburseWireEstimatedActivityAverageTransactionAmount) onVettingDisburseWireEstimatedActivityAverageTransactionAmount();
        else if (this ==
            VettingDisburseWireEstimatedActivityMaximumTransactionAmount) onVettingDisburseWireEstimatedActivityMaximumTransactionAmount();
        else if (this ==
            VettingDisburseWireEstimatedActivityMonthlyVolumeRange) onVettingDisburseWireEstimatedActivityMonthlyVolumeRange();
        else if (this == VettingDisburseWireFulfillment) onVettingDisburseWireFulfillment();
        else if (this == VettingDisburseWireRefundPolicy) onVettingDisburseWireRefundPolicy();
        else if (this ==
            VettingFundsDeliveryCardDebitCardAcceptanceMethods) onVettingFundsDeliveryCardDebitCardAcceptanceMethods();
        else if (this ==
            VettingFundsDeliveryCardDebitCurrentlyAcceptsCards) onVettingFundsDeliveryCardDebitCurrentlyAcceptsCards();
        else if (this ==
            VettingFundsDeliveryCardDebitEstimatedActivityAverageTransactionAmount) onVettingFundsDeliveryCardDebitEstimatedActivityAverageTransactionAmount();
        else if (this ==
            VettingFundsDeliveryCardDebitEstimatedActivityMaximumTransactionAmount) onVettingFundsDeliveryCardDebitEstimatedActivityMaximumTransactionAmount();
        else if (this ==
            VettingFundsDeliveryCardDebitEstimatedActivityMonthlyVolumeRange) onVettingFundsDeliveryCardDebitEstimatedActivityMonthlyVolumeRange();
        else if (this == VettingFundsDeliveryCardDebitFulfillment) onVettingFundsDeliveryCardDebitFulfillment();
        else if (this == VettingFundsDeliveryCardDebitRefundPolicy) onVettingFundsDeliveryCardDebitRefundPolicy();
        else if (this ==
            VettingFundsDeliveryCardCreditCardAcceptanceMethods) onVettingFundsDeliveryCardCreditCardAcceptanceMethods();
        else if (this ==
            VettingFundsDeliveryCardCreditCurrentlyAcceptsCards) onVettingFundsDeliveryCardCreditCurrentlyAcceptsCards();
        else if (this ==
            VettingFundsDeliveryCardCreditEstimatedActivityAverageTransactionAmount) onVettingFundsDeliveryCardCreditEstimatedActivityAverageTransactionAmount();
        else if (this ==
            VettingFundsDeliveryCardCreditEstimatedActivityMaximumTransactionAmount) onVettingFundsDeliveryCardCreditEstimatedActivityMaximumTransactionAmount();
        else if (this ==
            VettingFundsDeliveryCardCreditEstimatedActivityMonthlyVolumeRange) onVettingFundsDeliveryCardCreditEstimatedActivityMonthlyVolumeRange();
        else if (this == VettingFundsDeliveryCardCreditFulfillment) onVettingFundsDeliveryCardCreditFulfillment();
        else if (this == VettingFundsDeliveryCardCreditRefundPolicy) onVettingFundsDeliveryCardCreditRefundPolicy();
        else if (this ==
            VettingCardProgramEstimatedActivityMonthlyVolumeRange) onVettingCardProgramEstimatedActivityMonthlyVolumeRange();
        else otherwise(Value);
    }
}
