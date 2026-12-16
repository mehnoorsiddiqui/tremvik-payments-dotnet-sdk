using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class AssignAccountCountriesError : ApiError
{
    private readonly Optional<AssignCountriesError> _assignCountriesErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private AssignAccountCountriesError(Optional<AssignCountriesError> assignCountriesErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _assignCountriesErrorValue = assignCountriesErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static AssignAccountCountriesError AsAssignCountriesError(AssignCountriesError value) =>
        new(Optional<AssignCountriesError>.Some(value), default, default, default);

    private static AssignAccountCountriesError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static AssignAccountCountriesError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static AssignAccountCountriesError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAssignCountriesError([NotNullWhen(true)] out AssignCountriesError? value) =>
        _assignCountriesErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AssignCountriesError, TResult> onAssignCountriesError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAssignCountriesError(out var assignCountriesErrorValue) => onAssignCountriesError(
                assignCountriesErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AssignAccountCountriesError)} holds no value.")
        };

    public void Match(Action<AssignCountriesError> onAssignCountriesError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetAssignCountriesError(out var assignCountriesErrorValue)) onAssignCountriesError(
            assignCountriesErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AssignAccountCountriesError)} holds no value.");
    }

    private static Task<AssignAccountCountriesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<AssignCountriesError>().As(AsAssignCountriesError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AssignAccountCountriesError> Response { get; } = new(Create);
}
