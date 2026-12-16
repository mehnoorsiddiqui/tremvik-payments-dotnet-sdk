namespace TremvikPaymentsApi.Requests.AugmentedProfile;

/// <summary>
/// The inputs of the GetAugmentationProfile operation.
/// </summary>
public sealed record GetAugmentationProfileRequest
{
    public required string Email { get; init; }
}
