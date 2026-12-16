using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.Onboarding;

/// <summary>
/// The inputs of the CreateOnboardingInvite operation.
/// </summary>
public sealed record CreateOnboardingInviteRequest
{
    public required OnboardingInviteRequest Body { get; init; }
}
