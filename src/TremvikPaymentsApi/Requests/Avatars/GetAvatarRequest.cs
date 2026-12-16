namespace TremvikPaymentsApi.Requests.Avatars;

/// <summary>
/// The inputs of the GetAvatar operation.
/// </summary>
public sealed record GetAvatarRequest
{
    /// <summary>
    /// Any unique ID associated with an account such as accountId, principalId, routing number, or userId.
    /// </summary>
    public required string UniqueId { get; init; }
}
