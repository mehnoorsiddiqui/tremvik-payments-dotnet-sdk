using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.Images;

/// <summary>
/// The inputs of the UpdateImage operation.
/// </summary>
public sealed record UpdateImageRequest
{
    public required string ImageId { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// A PNG, JPEG, or WebP image file to upload.
    /// </summary>
    public required BinaryContent Image { get; init; }

    /// <summary>
    /// Optional, json-encoded metadata to associate with the uploaded image.
    /// </summary>
    public ImageMetadataRequest? Metadata { get; init; }
}
