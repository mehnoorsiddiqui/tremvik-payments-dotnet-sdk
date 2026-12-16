using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.Disputes;

/// <summary>
/// The inputs of the UploadDisputeEvidenceFile operation.
/// </summary>
public sealed record UploadDisputeEvidenceFileRequest
{
    public required string DisputeId { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The file to upload as evidence. Valid types are [jpeg, tiff, pdf] with a limit of 4MB per file.
    /// <para>
    ///     The <c>Content-Type</c> header for this form part must be one of the following:
    ///   - <c>image/jpeg</c>
    ///   - <c>image/tiff</c>
    ///   - <c>application/pdf</c>
    /// </para>
    /// </summary>
    public required BinaryContent File { get; init; }

    public required EvidenceType EvidenceType { get; init; }
}
