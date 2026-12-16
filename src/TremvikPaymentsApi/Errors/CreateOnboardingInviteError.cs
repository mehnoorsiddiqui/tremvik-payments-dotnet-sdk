using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateOnboardingInviteError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<OnboardingInviteError> _onboardingInviteErrorValue;

    private CreateOnboardingInviteError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<OnboardingInviteError> onboardingInviteErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _onboardingInviteErrorValue = onboardingInviteErrorValue;
    }

    private static CreateOnboardingInviteError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static CreateOnboardingInviteError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static CreateOnboardingInviteError AsOnboardingInviteError(OnboardingInviteError value) =>
        new(default, default, Optional<OnboardingInviteError>.Some(value), default);

    private static CreateOnboardingInviteError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetOnboardingInviteError([NotNullWhen(true)] out OnboardingInviteError? value) =>
        _onboardingInviteErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<OnboardingInviteError, TResult> onOnboardingInviteError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetOnboardingInviteError(out var onboardingInviteErrorValue) => onOnboardingInviteError(
                onboardingInviteErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateOnboardingInviteError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<OnboardingInviteError> onOnboardingInviteError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetOnboardingInviteError(out var onboardingInviteErrorValue)) onOnboardingInviteError(
            onboardingInviteErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateOnboardingInviteError)} holds no value.");
    }

    private static Task<CreateOnboardingInviteError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<OnboardingInviteError>().As(AsOnboardingInviteError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateOnboardingInviteError> Response { get; } = new(Create);
}
