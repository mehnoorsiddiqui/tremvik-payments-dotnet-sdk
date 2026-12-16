namespace TremvikPaymentsApi.Requests.Avatars;

/// <summary>
/// The inputs of the DeleteAvatar operation.
/// </summary>
public sealed record DeleteAvatarRequest
{
    /// <summary>
    /// The accountId to delete the avatar for. Only accountId values are accepted for writes.
    /// </summary>
    public required string UniqueId { get; init; }
}
