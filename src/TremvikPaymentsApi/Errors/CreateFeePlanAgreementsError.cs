using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateFeePlanAgreementsError : ApiError
{
    private readonly Optional<FeePlanAgreementError> _feePlanAgreementErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateFeePlanAgreementsError(Optional<FeePlanAgreementError> feePlanAgreementErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _feePlanAgreementErrorValue = feePlanAgreementErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreateFeePlanAgreementsError AsFeePlanAgreementError(FeePlanAgreementError value) =>
        new(Optional<FeePlanAgreementError>.Some(value), default, default, default);

    private static CreateFeePlanAgreementsError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static CreateFeePlanAgreementsError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateFeePlanAgreementsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetFeePlanAgreementError([NotNullWhen(true)] out FeePlanAgreementError? value) =>
        _feePlanAgreementErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<FeePlanAgreementError, TResult> onFeePlanAgreementError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFeePlanAgreementError(out var feePlanAgreementErrorValue) => onFeePlanAgreementError(
                feePlanAgreementErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateFeePlanAgreementsError)} holds no value.")
        };

    public void Match(Action<FeePlanAgreementError> onFeePlanAgreementError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetFeePlanAgreementError(out var feePlanAgreementErrorValue)) onFeePlanAgreementError(
            feePlanAgreementErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateFeePlanAgreementsError)} holds no value.");
    }

    private static Task<CreateFeePlanAgreementsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<FeePlanAgreementError>().As(AsFeePlanAgreementError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateFeePlanAgreementsError> Response { get; } = new(Create);
}
