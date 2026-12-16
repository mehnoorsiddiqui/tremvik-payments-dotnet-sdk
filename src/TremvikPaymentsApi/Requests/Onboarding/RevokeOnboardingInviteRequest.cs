namespace TremvikPaymentsApi.Requests.Onboarding;

/// <summary>
/// The inputs of the RevokeOnboardingInvite operation.
/// </summary>
public sealed record RevokeOnboardingInviteRequest
{
    public required string Code { get; init; }
}
