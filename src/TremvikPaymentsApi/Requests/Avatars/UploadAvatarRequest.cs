using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Requests.Avatars;

/// <summary>
/// The inputs of the UploadAvatar operation.
/// </summary>
public sealed record UploadAvatarRequest
{
    /// <summary>
    /// The accountId to upload the avatar for. Only accountId values are accepted for writes.
    /// </summary>
    public required string UniqueId { get; init; }

    /// <summary>
    /// A JPEG, PNG, or WebP image file to upload as an avatar.
    /// </summary>
    public required BinaryContent File { get; init; }
}
