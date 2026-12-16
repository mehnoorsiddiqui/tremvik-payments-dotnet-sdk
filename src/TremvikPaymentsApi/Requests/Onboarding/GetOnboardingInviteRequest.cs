namespace TremvikPaymentsApi.Requests.Onboarding;

/// <summary>
/// The inputs of the GetOnboardingInvite operation.
/// </summary>
public sealed record GetOnboardingInviteRequest
{
    public required string Code { get; init; }
}
