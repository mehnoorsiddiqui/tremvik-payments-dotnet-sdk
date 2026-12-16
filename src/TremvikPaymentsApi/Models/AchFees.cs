using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A detailed breakdown of ACH fees.
/// </summary>
public record AchFees
{
    /// <summary>
    /// Fees for standard credit payments.
    /// </summary>
    [JsonPropertyName("standardCredit")]
    public required BillingCountAndAmount StandardCredit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for same-day credit payments.
    /// </summary>
    [JsonPropertyName("sameDayCredit")]
    public required BillingCountAndAmount SameDayCredit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for debit payments.
    /// </summary>
    [JsonPropertyName("debits")]
    public required BillingCountAndAmount Debits
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for authorized returns.
    /// </summary>
    [JsonPropertyName("return")]
    public required BillingCountAndAmount Return
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for unauthorized returns.
    /// </summary>
    [JsonPropertyName("unauthorizedReturn")]
    public required BillingCountAndAmount UnauthorizedReturn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for notices of change.
    /// </summary>
    [JsonPropertyName("noticeOfChange")]
    public required BillingCountAndAmount NoticeOfChange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for successful bank account verifications via Aggregator or Datafeed.
    /// </summary>
    [JsonPropertyName("bankAccountVerification")]
    public required BillingCountAndAmount BankAccountVerification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for bank account risk verifications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bankAccountRiskVerification")]
    public BillingCountAndAmount? BankAccountRiskVerification { get; init; }

    /// <summary>
    /// Total ACH fees.
    /// </summary>
    [JsonPropertyName("total")]
    public required BillingCountAndAmount Total
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
