using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Reason for, and details related to, an <c>errored</c> or <c>verificationFailed</c> bank account status.
/// </summary>
public record BankAccountException
{
    /// <summary>
    /// The return code of an ACH transaction that caused the bank account status to change.
    /// <list type="bullet">
    ///   <item><description>R02: Account Closed</description></item>
    ///   <item><description>R03: No Account/Unable to Locate Account</description></item>
    ///   <item><description>R04: Invalid Account Number</description></item>
    ///   <item><description>R05: Improper Debit to Consumer Account</description></item>
    ///   <item><description>R07: Authorization Revoked by Customer</description></item>
    ///   <item><description>R08: Payment Stopped</description></item>
    ///   <item><description>R10: Customer Advises Originator is Not Known or Authorized to Receiver</description></item>
    ///   <item><description>R11: Customer Advises Entry Not in Accordance with the Terms of the Authorization</description></item>
    ///   <item><description>R12: Branch Sold to Another DFI</description></item>
    ///   <item><description>R13: RDFI not qualified to participate</description></item>
    ///   <item><description>R14: Principal payee deceased or unable to continue in that capacity</description></item>
    ///   <item><description>R15: Beneficiary or bank account holder</description></item>
    ///   <item><description>R16: Bank account frozen</description></item>
    ///   <item><description>R17: Entry with Invalid Account Number Initiated Under Questionable Circumstances</description></item>
    ///   <item><description>R20: Non-payment bank account</description></item>
    ///   <item><description>R23: Credit entry refused by receiver</description></item>
    ///   <item><description>R29: Corporate customer advises not authorized</description></item>
    ///   <item><description>R34: Limited participation RDFI</description></item>
    ///   <item><description>R38: Stop Payment on Source Document (Adjustment Entry)</description></item>
    ///   <item><description>R39: Improper Source Document</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("achReturnCode")]
    public AchReturnCode? AchReturnCode { get; init; }

    /// <summary>
    /// The rejection code of an Realtime transaction that caused the bank account status to change.
    /// <list type="bullet">
    ///   <item><description>AC03: Account Invalid</description></item>
    ///   <item><description>AC04: Account Closed</description></item>
    ///   <item><description>AC06: Account Blocked</description></item>
    ///   <item><description>AC14: Creditor Account Type Invalid</description></item>
    ///   <item><description>AG01: Transactions Forbidden On Account</description></item>
    ///   <item><description>AG03: Transaction Type Not Supported</description></item>
    ///   <item><description>MD07: Customer Deceased</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("realtimeRejectionCode")]
    public RealtimeRejectionCode? RealtimeRejectionCode { get; init; }

    /// <summary>
    /// The rejection code of a FedNow transaction that caused the bank account status to change.
    /// <list type="bullet">
    ///   <item><description>AC02: Debtor account is invalid</description></item>
    ///   <item><description>AC03: Creditor account is invalid</description></item>
    ///   <item><description>AC04: Account closed</description></item>
    ///   <item><description>AC06: Account is blocked</description></item>
    ///   <item><description>AC07: Creditor account closed</description></item>
    ///   <item><description>AC10: Debtor account currency is invalid or missing</description></item>
    ///   <item><description>AC11: Creditor account currency is invalid or missing</description></item>
    ///   <item><description>AC13: Debtor account type missing or invalid</description></item>
    ///   <item><description>AC14: Creditor account type missing or invalid</description></item>
    ///   <item><description>AG01: Transaction is forbidden on this type of account</description></item>
    ///   <item><description>AG03: Transaction type is not supported/authorized on this account</description></item>
    ///   <item><description>BE06: End customer specified is not known at associated Sort/National Bank Code or no longer exists in the books</description></item>
    ///   <item><description>DUPL: Payment is a duplicate of another payment</description></item>
    ///   <item><description>MD07: End customer is deceased</description></item>
    ///   <item><description>NOAT: Receiving customer account does not support/accept this message type</description></item>
    ///   <item><description>RC02: Bank identifier is invalid or missing</description></item>
    ///   <item><description>RC03: Debtor FI identifier is invalid or missing</description></item>
    ///   <item><description>RC04: Creditor FI identifier is invalid or missing</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fednowRejectionCode")]
    public string? FednowRejectionCode { get; init; }

    /// <summary>
    /// Details related to an <c>errored</c> or <c>verificationFailed</c> bank account status.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
