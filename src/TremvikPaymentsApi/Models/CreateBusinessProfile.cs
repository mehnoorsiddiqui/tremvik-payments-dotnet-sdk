using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation;
using TremvikPaymentsApi.Core.Validation.Attributes;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record CreateBusinessProfile
{
    /// <summary>
    /// The legal name under which the entity is registered.
    /// </summary>
    [JsonPropertyName("legalBusinessName")]
    [MaxLength(64)]
    [RegularExpression("[À-ÖØ-öø-ÿ\"'(),.0-9A-Za-z~ &!+:/-]*")]
    public required string LegalBusinessName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A registered trade name under which the business operates, if different from its legal name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("doingBusinessAs")]
    [MaxLength(64)]
    [RegularExpression("[À-ÖØ-öø-ÿ\"'(),.0-9A-Za-z~ &!+:/-]*")]
    public string? DoingBusinessAs { get; init; }

    /// <summary>
    /// The type of entity represented by this business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessType")]
    public BusinessType? BusinessType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("address")]
    public Address? Address { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phone")]
    public PhoneNumber? Phone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    [MaxLength(255)]
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("website")]
    [MaxLength(100)]
    [Format(FormatKind.Uri)]
    public string? Website { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [StringLength(100, MinimumLength = 10)]
    [RegularExpression("[a-zA-Z0-9,.\\/?:'\"|~!@#$%^&*()+_= -]+")]
    public string? Description { get; init; }

    /// <summary>
    /// An EIN (employer identification number) for the business. For sole proprietors, an SSN can be used as the EIN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taxId")]
    public TaxId? TaxId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("industryCodes")]
    public IndustryCodes? IndustryCodes { get; init; }

    /// <summary>
    /// Classification identifier for the industry. Use the GET industries endpoint to retrieve an array of valid industry details for a merchant, inducing all industry field values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("industry")]
    public string? Industry { get; init; }

    /// <summary>
    /// If the business is a financial institution, this field describes its bank supervisor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bankSupervisor")]
    public BankSupervisor? BankSupervisor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
