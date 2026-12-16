using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation;
using TremvikPaymentsApi.Core.Validation.Attributes;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes a card on a Tremvik account.
/// </summary>
public record Card
{
    /// <summary>
    /// ID of the card.
    /// </summary>
    [JsonPropertyName("cardId")]
    public required string CardId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Uniquely identifies a linked payment card or token.
    /// For Apple Pay, the fingerprint is based on the tokenized card number and may vary based on the user's device.
    /// This field can be used to identify specific payment methods across multiple accounts on your platform.
    /// </summary>
    [JsonPropertyName("fingerprint")]
    [MaxLength(100)]
    public required string Fingerprint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Card brand, for example <c>Visa</c> or <c>Mastercard</c>.
    /// </summary>
    [JsonPropertyName("brand")]
    public required CardBrand Brand
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether the card is a <c>debit</c>, <c>credit</c> or <c>prepaid</c> card.
    /// </summary>
    [JsonPropertyName("cardType")]
    public required CardType CardType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The category or level of the card defined by the issuer.
    /// Examples include, but not limited to, "REWARDS", "TRADITIONAL REWARDS", "CLASSIC", and "CORPORATE PURCHASING".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardCategory")]
    public string? CardCategory { get; init; }

    /// <summary>
    /// Last four digits of the card number
    /// </summary>
    [JsonPropertyName("lastFourCardNumber")]
    [StringLength(4, MinimumLength = 4)]
    public required string LastFourCardNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The first six to eight digits of the card number, which identifies the financial institution that issued the card.
    /// </summary>
    [JsonPropertyName("bin")]
    [StringLength(8, MinimumLength = 6)]
    public required string Bin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the card expires, as a two-digit month and year.
    /// </summary>
    [JsonPropertyName("expiration")]
    public required CardExpiration Expiration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the cardholder as it appears on the card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("holderName")]
    public string? HolderName { get; init; }

    /// <summary>
    /// The billing address associated with the card.
    /// </summary>
    [JsonPropertyName("billingAddress")]
    public required CardAddress BillingAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The results of submitting cardholder data to a card network for verification.
    /// </summary>
    [JsonPropertyName("cardVerification")]
    public required CardVerification CardVerification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Financial institution that issued the card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuer")]
    public string? Issuer { get; init; }

    /// <summary>
    /// Country where the card was issued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerCountry")]
    public string? IssuerCountry { get; init; }

    /// <summary>
    /// URL of the issuer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerURL")]
    [Format(FormatKind.Uri)]
    public string? IssuerUrl { get; init; }

    /// <summary>
    /// Phone number of the issuer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerPhone")]
    public string? IssuerPhone { get; init; }

    /// <summary>
    /// If true, the card is for commercial use, or associated with a business.
    /// If false, the card is associated with a general consumer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commercial")]
    public bool? Commercial { get; init; }

    /// <summary>
    /// If true, the card program bank is regulated, and the scheme fees for debit transactions will be limited based on the Durbin Amendment.
    /// If false, the card program bank is not regulated, and the scheme fees will not be limited.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regulated")]
    public bool? Regulated { get; init; }

    /// <summary>
    /// Indicates cardholder has authorized card to be stored for future payments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardOnFile")]
    public bool? CardOnFile { get; init; }

    /// <summary>
    /// Merchant account whose details (statement descriptor, address, etc.) are used for the card verification authorization.
    /// If omitted, the partner account's details are used instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchantAccountId")]
    public string? MerchantAccountId { get; init; }

    /// <summary>
    /// The results of the most recent card update request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardRefresh")]
    public CardRefresh? CardRefresh { get; init; }

    /// <summary>
    /// Indicates which level of domestic card-credit payment is supported by the card, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domesticCardCredit")]
    public DomesticCardCredit? DomesticCardCredit { get; init; }

    /// <summary>
    /// Indicates if the card supports domestic card-debit payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domesticCardDebit")]
    public DomesticCardDebit? DomesticCardDebit { get; init; }

    /// <summary>
    /// Includes any payment methods created as a result of linking a card with the <c>x-response-mode</c> header set to <c>payment-method</c>.
    /// <para>
    ///   Only returned by the link card endpoint; not included when getting or listing cards.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentMethods")]
    public IReadOnlyList<BasicPaymentMethod>? PaymentMethods { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Card? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CardId.ValueEquals(other.CardId)
            && Fingerprint.ValueEquals(other.Fingerprint)
            && Brand.ValueEquals(other.Brand)
            && CardType.ValueEquals(other.CardType)
            && CardCategory.ValueEquals(other.CardCategory)
            && LastFourCardNumber.ValueEquals(other.LastFourCardNumber)
            && Bin.ValueEquals(other.Bin)
            && Expiration.ValueEquals(other.Expiration)
            && HolderName.ValueEquals(other.HolderName)
            && BillingAddress.ValueEquals(other.BillingAddress)
            && CardVerification.ValueEquals(other.CardVerification)
            && Issuer.ValueEquals(other.Issuer)
            && IssuerCountry.ValueEquals(other.IssuerCountry)
            && IssuerUrl.ValueEquals(other.IssuerUrl)
            && IssuerPhone.ValueEquals(other.IssuerPhone)
            && Commercial.ValueEquals(other.Commercial)
            && Regulated.ValueEquals(other.Regulated)
            && CardOnFile.ValueEquals(other.CardOnFile)
            && MerchantAccountId.ValueEquals(other.MerchantAccountId)
            && CardRefresh.ValueEquals(other.CardRefresh)
            && DomesticCardCredit.ValueEquals(other.DomesticCardCredit)
            && DomesticCardDebit.ValueEquals(other.DomesticCardDebit)
            && PaymentMethods.ValueEquals(other.PaymentMethods)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CardId);
        hash.AddValue(Fingerprint);
        hash.AddValue(Brand);
        hash.AddValue(CardType);
        hash.AddValue(CardCategory);
        hash.AddValue(LastFourCardNumber);
        hash.AddValue(Bin);
        hash.AddValue(Expiration);
        hash.AddValue(HolderName);
        hash.AddValue(BillingAddress);
        hash.AddValue(CardVerification);
        hash.AddValue(Issuer);
        hash.AddValue(IssuerCountry);
        hash.AddValue(IssuerUrl);
        hash.AddValue(IssuerPhone);
        hash.AddValue(Commercial);
        hash.AddValue(Regulated);
        hash.AddValue(CardOnFile);
        hash.AddValue(MerchantAccountId);
        hash.AddValue(CardRefresh);
        hash.AddValue(DomesticCardCredit);
        hash.AddValue(DomesticCardDebit);
        hash.AddValue(PaymentMethods);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
