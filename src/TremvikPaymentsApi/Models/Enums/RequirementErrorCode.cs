using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RequirementErrorCode>))]
public sealed class RequirementErrorCode : OpenStringEnum<RequirementErrorCode>
{
    private RequirementErrorCode(string value) : base(value)
    {
    }

    public static readonly RequirementErrorCode InvalidValue = new("invalid-value");

    public static readonly RequirementErrorCode FailedAutomaticVerification = new("failed-automatic-verification");

    public static readonly RequirementErrorCode FailedOther = new("failed-other");

    public static readonly RequirementErrorCode InvalidAddress = new("invalid-address");

    public static readonly RequirementErrorCode AddressRestricted = new("address-restricted");

    public static readonly RequirementErrorCode TaxIdMismatch = new("tax-id-mismatch");

    public static readonly RequirementErrorCode DocumentIdMismatch = new("document-id-mismatch");

    public static readonly RequirementErrorCode DocumentDateOfBirthMismatch = new("document-date-of-birth-mismatch");

    public static readonly RequirementErrorCode DocumentNameMismatch = new("document-name-mismatch");

    public static readonly RequirementErrorCode DocumentAddressMismatch = new("document-address.mismatch");

    public static readonly RequirementErrorCode DocumentNumberMismatch = new("document-number-mismatch");

    public static readonly RequirementErrorCode DocumentIncomplete = new("document-incomplete");

    public static readonly RequirementErrorCode DocumentFailedRisk = new("document-failed-risk");

    public static readonly RequirementErrorCode DocumentIllegible = new("document-illegible");

    public static readonly RequirementErrorCode DocumentUnsupported = new("document-unsupported");

    public static readonly RequirementErrorCode DocumentNotUploaded = new("document-not-uploaded");

    public static readonly RequirementErrorCode DocumentCorrupt = new("document-corrupt");

    public static readonly RequirementErrorCode DocumentExpired = new("document-expired");

    public TResult Match<TResult>(Func<TResult> onInvalidValue,
        Func<TResult> onFailedAutomaticVerification,
        Func<TResult> onFailedOther,
        Func<TResult> onInvalidAddress,
        Func<TResult> onAddressRestricted,
        Func<TResult> onTaxIdMismatch,
        Func<TResult> onDocumentIdMismatch,
        Func<TResult> onDocumentDateOfBirthMismatch,
        Func<TResult> onDocumentNameMismatch,
        Func<TResult> onDocumentAddressMismatch,
        Func<TResult> onDocumentNumberMismatch,
        Func<TResult> onDocumentIncomplete,
        Func<TResult> onDocumentFailedRisk,
        Func<TResult> onDocumentIllegible,
        Func<TResult> onDocumentUnsupported,
        Func<TResult> onDocumentNotUploaded,
        Func<TResult> onDocumentCorrupt,
        Func<TResult> onDocumentExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidValue => onInvalidValue(),
            _ when this == FailedAutomaticVerification => onFailedAutomaticVerification(),
            _ when this == FailedOther => onFailedOther(),
            _ when this == InvalidAddress => onInvalidAddress(),
            _ when this == AddressRestricted => onAddressRestricted(),
            _ when this == TaxIdMismatch => onTaxIdMismatch(),
            _ when this == DocumentIdMismatch => onDocumentIdMismatch(),
            _ when this == DocumentDateOfBirthMismatch => onDocumentDateOfBirthMismatch(),
            _ when this == DocumentNameMismatch => onDocumentNameMismatch(),
            _ when this == DocumentAddressMismatch => onDocumentAddressMismatch(),
            _ when this == DocumentNumberMismatch => onDocumentNumberMismatch(),
            _ when this == DocumentIncomplete => onDocumentIncomplete(),
            _ when this == DocumentFailedRisk => onDocumentFailedRisk(),
            _ when this == DocumentIllegible => onDocumentIllegible(),
            _ when this == DocumentUnsupported => onDocumentUnsupported(),
            _ when this == DocumentNotUploaded => onDocumentNotUploaded(),
            _ when this == DocumentCorrupt => onDocumentCorrupt(),
            _ when this == DocumentExpired => onDocumentExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidValue,
        Action onFailedAutomaticVerification,
        Action onFailedOther,
        Action onInvalidAddress,
        Action onAddressRestricted,
        Action onTaxIdMismatch,
        Action onDocumentIdMismatch,
        Action onDocumentDateOfBirthMismatch,
        Action onDocumentNameMismatch,
        Action onDocumentAddressMismatch,
        Action onDocumentNumberMismatch,
        Action onDocumentIncomplete,
        Action onDocumentFailedRisk,
        Action onDocumentIllegible,
        Action onDocumentUnsupported,
        Action onDocumentNotUploaded,
        Action onDocumentCorrupt,
        Action onDocumentExpired,
        Action<string> otherwise)
    {
        if (this == InvalidValue) onInvalidValue();
        else if (this == FailedAutomaticVerification) onFailedAutomaticVerification();
        else if (this == FailedOther) onFailedOther();
        else if (this == InvalidAddress) onInvalidAddress();
        else if (this == AddressRestricted) onAddressRestricted();
        else if (this == TaxIdMismatch) onTaxIdMismatch();
        else if (this == DocumentIdMismatch) onDocumentIdMismatch();
        else if (this == DocumentDateOfBirthMismatch) onDocumentDateOfBirthMismatch();
        else if (this == DocumentNameMismatch) onDocumentNameMismatch();
        else if (this == DocumentAddressMismatch) onDocumentAddressMismatch();
        else if (this == DocumentNumberMismatch) onDocumentNumberMismatch();
        else if (this == DocumentIncomplete) onDocumentIncomplete();
        else if (this == DocumentFailedRisk) onDocumentFailedRisk();
        else if (this == DocumentIllegible) onDocumentIllegible();
        else if (this == DocumentUnsupported) onDocumentUnsupported();
        else if (this == DocumentNotUploaded) onDocumentNotUploaded();
        else if (this == DocumentCorrupt) onDocumentCorrupt();
        else if (this == DocumentExpired) onDocumentExpired();
        else otherwise(Value);
    }
}
