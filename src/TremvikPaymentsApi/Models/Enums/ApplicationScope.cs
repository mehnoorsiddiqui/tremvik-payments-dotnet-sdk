using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// A permission that the application requests on another account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplicationScope>))]
public sealed class ApplicationScope : OpenStringEnum<ApplicationScope>
{
    private ApplicationScope(string value) : base(value)
    {
    }

    public static readonly ApplicationScope ReadAccounts = new("read:accounts");

    public static readonly ApplicationScope WriteAccounts = new("write:accounts");

    public static readonly ApplicationScope ReadAnalytics = new("read:analytics");

    public static readonly ApplicationScope ReadApplePayMerchant = new("read:apple-pay-merchant");

    public static readonly ApplicationScope WriteApplePayMerchant = new("write:apple-pay-merchant");

    public static readonly ApplicationScope ReadApplePay = new("read:apple-pay");

    public static readonly ApplicationScope WriteApplePay = new("write:apple-pay");

    public static readonly ApplicationScope ReadBankAccounts = new("read:bank-accounts");

    public static readonly ApplicationScope WriteBankAccounts = new("write:bank-accounts");

    public static readonly ApplicationScope ReadFeatures = new("read:features");

    public static readonly ApplicationScope WriteFeatures = new("write:features");

    public static readonly ApplicationScope ReadCards = new("read:cards");

    public static readonly ApplicationScope WriteCards = new("write:cards");

    public static readonly ApplicationScope ReadDocuments = new("read:documents");

    public static readonly ApplicationScope WriteDocuments = new("write:documents");

    public static readonly ApplicationScope ReadFed = new("read:fed");

    public static readonly ApplicationScope DownloadFiles = new("download:files");

    public static readonly ApplicationScope ReadFiles = new("read:files");

    public static readonly ApplicationScope WriteFiles = new("write:files");

    public static readonly ApplicationScope ReadSpendCards = new("read:spend-cards");

    public static readonly ApplicationScope WriteSpendCards = new("write:spend-cards");

    public static readonly ApplicationScope ReadPrivateSpendCards = new("read-private:spend-cards");

    public static readonly ApplicationScope ReadPaymentMethods = new("read:payment-methods");

    public static readonly ApplicationScope ReadPing = new("read:ping");

    public static readonly ApplicationScope ReadProfileAugmentation = new("read:profile-augmentation");

    public static readonly ApplicationScope ReadProfile = new("read:profile");

    public static readonly ApplicationScope WriteProfile = new("write:profile");

    public static readonly ApplicationScope DisconnectProfile = new("disconnect:profile");

    public static readonly ApplicationScope ReadPrincipals = new("read:principals");

    public static readonly ApplicationScope WritePrincipals = new("write:principals");

    public static readonly ApplicationScope ReadPayments = new("read:payments");

    public static readonly ApplicationScope WritePayments = new("write:payments");

    public static readonly ApplicationScope ReadPurses = new("read:purses");

    public TResult Match<TResult>(Func<TResult> onReadAccounts,
        Func<TResult> onWriteAccounts,
        Func<TResult> onReadAnalytics,
        Func<TResult> onReadApplePayMerchant,
        Func<TResult> onWriteApplePayMerchant,
        Func<TResult> onReadApplePay,
        Func<TResult> onWriteApplePay,
        Func<TResult> onReadBankAccounts,
        Func<TResult> onWriteBankAccounts,
        Func<TResult> onReadFeatures,
        Func<TResult> onWriteFeatures,
        Func<TResult> onReadCards,
        Func<TResult> onWriteCards,
        Func<TResult> onReadDocuments,
        Func<TResult> onWriteDocuments,
        Func<TResult> onReadFed,
        Func<TResult> onDownloadFiles,
        Func<TResult> onReadFiles,
        Func<TResult> onWriteFiles,
        Func<TResult> onReadSpendCards,
        Func<TResult> onWriteSpendCards,
        Func<TResult> onReadPrivateSpendCards,
        Func<TResult> onReadPaymentMethods,
        Func<TResult> onReadPing,
        Func<TResult> onReadProfileAugmentation,
        Func<TResult> onReadProfile,
        Func<TResult> onWriteProfile,
        Func<TResult> onDisconnectProfile,
        Func<TResult> onReadPrincipals,
        Func<TResult> onWritePrincipals,
        Func<TResult> onReadPayments,
        Func<TResult> onWritePayments,
        Func<TResult> onReadPurses,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReadAccounts => onReadAccounts(),
            _ when this == WriteAccounts => onWriteAccounts(),
            _ when this == ReadAnalytics => onReadAnalytics(),
            _ when this == ReadApplePayMerchant => onReadApplePayMerchant(),
            _ when this == WriteApplePayMerchant => onWriteApplePayMerchant(),
            _ when this == ReadApplePay => onReadApplePay(),
            _ when this == WriteApplePay => onWriteApplePay(),
            _ when this == ReadBankAccounts => onReadBankAccounts(),
            _ when this == WriteBankAccounts => onWriteBankAccounts(),
            _ when this == ReadFeatures => onReadFeatures(),
            _ when this == WriteFeatures => onWriteFeatures(),
            _ when this == ReadCards => onReadCards(),
            _ when this == WriteCards => onWriteCards(),
            _ when this == ReadDocuments => onReadDocuments(),
            _ when this == WriteDocuments => onWriteDocuments(),
            _ when this == ReadFed => onReadFed(),
            _ when this == DownloadFiles => onDownloadFiles(),
            _ when this == ReadFiles => onReadFiles(),
            _ when this == WriteFiles => onWriteFiles(),
            _ when this == ReadSpendCards => onReadSpendCards(),
            _ when this == WriteSpendCards => onWriteSpendCards(),
            _ when this == ReadPrivateSpendCards => onReadPrivateSpendCards(),
            _ when this == ReadPaymentMethods => onReadPaymentMethods(),
            _ when this == ReadPing => onReadPing(),
            _ when this == ReadProfileAugmentation => onReadProfileAugmentation(),
            _ when this == ReadProfile => onReadProfile(),
            _ when this == WriteProfile => onWriteProfile(),
            _ when this == DisconnectProfile => onDisconnectProfile(),
            _ when this == ReadPrincipals => onReadPrincipals(),
            _ when this == WritePrincipals => onWritePrincipals(),
            _ when this == ReadPayments => onReadPayments(),
            _ when this == WritePayments => onWritePayments(),
            _ when this == ReadPurses => onReadPurses(),
            _ => otherwise(Value)
        };

    public void Match(Action onReadAccounts,
        Action onWriteAccounts,
        Action onReadAnalytics,
        Action onReadApplePayMerchant,
        Action onWriteApplePayMerchant,
        Action onReadApplePay,
        Action onWriteApplePay,
        Action onReadBankAccounts,
        Action onWriteBankAccounts,
        Action onReadFeatures,
        Action onWriteFeatures,
        Action onReadCards,
        Action onWriteCards,
        Action onReadDocuments,
        Action onWriteDocuments,
        Action onReadFed,
        Action onDownloadFiles,
        Action onReadFiles,
        Action onWriteFiles,
        Action onReadSpendCards,
        Action onWriteSpendCards,
        Action onReadPrivateSpendCards,
        Action onReadPaymentMethods,
        Action onReadPing,
        Action onReadProfileAugmentation,
        Action onReadProfile,
        Action onWriteProfile,
        Action onDisconnectProfile,
        Action onReadPrincipals,
        Action onWritePrincipals,
        Action onReadPayments,
        Action onWritePayments,
        Action onReadPurses,
        Action<string> otherwise)
    {
        if (this == ReadAccounts) onReadAccounts();
        else if (this == WriteAccounts) onWriteAccounts();
        else if (this == ReadAnalytics) onReadAnalytics();
        else if (this == ReadApplePayMerchant) onReadApplePayMerchant();
        else if (this == WriteApplePayMerchant) onWriteApplePayMerchant();
        else if (this == ReadApplePay) onReadApplePay();
        else if (this == WriteApplePay) onWriteApplePay();
        else if (this == ReadBankAccounts) onReadBankAccounts();
        else if (this == WriteBankAccounts) onWriteBankAccounts();
        else if (this == ReadFeatures) onReadFeatures();
        else if (this == WriteFeatures) onWriteFeatures();
        else if (this == ReadCards) onReadCards();
        else if (this == WriteCards) onWriteCards();
        else if (this == ReadDocuments) onReadDocuments();
        else if (this == WriteDocuments) onWriteDocuments();
        else if (this == ReadFed) onReadFed();
        else if (this == DownloadFiles) onDownloadFiles();
        else if (this == ReadFiles) onReadFiles();
        else if (this == WriteFiles) onWriteFiles();
        else if (this == ReadSpendCards) onReadSpendCards();
        else if (this == WriteSpendCards) onWriteSpendCards();
        else if (this == ReadPrivateSpendCards) onReadPrivateSpendCards();
        else if (this == ReadPaymentMethods) onReadPaymentMethods();
        else if (this == ReadPing) onReadPing();
        else if (this == ReadProfileAugmentation) onReadProfileAugmentation();
        else if (this == ReadProfile) onReadProfile();
        else if (this == WriteProfile) onWriteProfile();
        else if (this == DisconnectProfile) onDisconnectProfile();
        else if (this == ReadPrincipals) onReadPrincipals();
        else if (this == WritePrincipals) onWritePrincipals();
        else if (this == ReadPayments) onReadPayments();
        else if (this == WritePayments) onWritePayments();
        else if (this == ReadPurses) onReadPurses();
        else otherwise(Value);
    }
}
