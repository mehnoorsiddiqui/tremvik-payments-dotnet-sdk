using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.Files;

/// <summary>
/// The inputs of the UploadFile operation.
/// </summary>
public sealed record UploadFileRequest
{
    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The file to upload. Valid types are <c>csv</c>, <c>png</c>, <c>jpeg</c>, <c>pdf</c>.
    /// </summary>
    public required BinaryContent File { get; init; }

    /// <summary>
    /// The purpose of the file being uploaded.
    /// </summary>
    public required FilePurpose FilePurpose { get; init; }

    /// <summary>
    /// Additional metadata to be stored with the file.
    /// </summary>
    public FileUploadMetadata? Metadata { get; init; }
}
