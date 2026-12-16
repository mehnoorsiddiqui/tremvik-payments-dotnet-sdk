using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UpdateScheduleError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<ScheduleValidationError> _scheduleValidationErrorValue;

    private UpdateScheduleError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<ScheduleValidationError> scheduleValidationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _scheduleValidationErrorValue = scheduleValidationErrorValue;
    }

    private static UpdateScheduleError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static UpdateScheduleError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static UpdateScheduleError AsScheduleValidationError(ScheduleValidationError value) =>
        new(default, default, Optional<ScheduleValidationError>.Some(value), default);

    private static UpdateScheduleError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetScheduleValidationError([NotNullWhen(true)] out ScheduleValidationError? value) =>
        _scheduleValidationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<ScheduleValidationError, TResult> onScheduleValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetScheduleValidationError(out var scheduleValidationErrorValue) => onScheduleValidationError(
                scheduleValidationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateScheduleError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<ScheduleValidationError> onScheduleValidationError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetScheduleValidationError(out var scheduleValidationErrorValue)) onScheduleValidationError(
            scheduleValidationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateScheduleError)} holds no value.");
    }

    private static Task<UpdateScheduleError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<ScheduleValidationError>().As(AsScheduleValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateScheduleError> Response { get; } = new(Create);
}
