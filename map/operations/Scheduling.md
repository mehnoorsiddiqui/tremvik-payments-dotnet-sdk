<!-- Generated file — do not edit; regenerated with the SDK. -->

# Scheduling — operations

Accessor: `client.Scheduling` · Source: `src/TremvikPaymentsApi/Api/Scheduling.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelSchedule

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `CancelSchedule(CancelScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScheduleId`, `AccountId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CancelScheduleError>> CancelScheduleAsResult(CancelScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelScheduleRequest` | `src/TremvikPaymentsApi/Requests/Scheduling/CancelScheduleRequest.cs` |
| `CancelScheduleError` | `src/TremvikPaymentsApi/Errors/CancelScheduleError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### CreateSchedule

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `CreateSchedule(CreateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `ScheduleResponse`
- **Result**: `Task<ApiResult<ScheduleResponse, CreateScheduleError>> CreateScheduleAsResult(CreateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetScheduleValidationError([NotNullWhen(true)] out ScheduleValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateScheduleRequest` | `src/TremvikPaymentsApi/Requests/Scheduling/CreateScheduleRequest.cs` |
| `UpsertSchedule` | `src/TremvikPaymentsApi/Models/UpsertSchedule.cs` |
| `ScheduleResponse` | `src/TremvikPaymentsApi/Models/ScheduleResponse.cs` |
| `CreateScheduleError` | `src/TremvikPaymentsApi/Errors/CreateScheduleError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `ScheduleValidationError` | `src/TremvikPaymentsApi/Models/ScheduleValidationError.cs` |

### GetScheduledOccurrence

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `GetScheduledOccurrence(GetScheduledOccurrenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScheduleId`, `OccurrenceFilter`, `AccountId`
- **Returns**: `OccurrencesResponse`
- **Result**: `Task<ApiResult<OccurrencesResponse, GetScheduledOccurrenceError>> GetScheduledOccurrenceAsResult(GetScheduledOccurrenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetScheduledOccurrenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetScheduledOccurrenceRequest` | `src/TremvikPaymentsApi/Requests/Scheduling/GetScheduledOccurrenceRequest.cs` |
| `OccurrencesResponse` | `src/TremvikPaymentsApi/Models/OccurrencesResponse.cs` |
| `GetScheduledOccurrenceError` | `src/TremvikPaymentsApi/Errors/GetScheduledOccurrenceError.cs` |

### GetSchedules

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `GetSchedules(GetSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScheduleId`, `AccountId`
- **Returns**: `ScheduleResponse`
- **Result**: `Task<ApiResult<ScheduleResponse, GetSchedulesError>> GetSchedulesAsResult(GetSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSchedulesRequest` | `src/TremvikPaymentsApi/Requests/Scheduling/GetSchedulesRequest.cs` |
| `ScheduleResponse` | `src/TremvikPaymentsApi/Models/ScheduleResponse.cs` |
| `GetSchedulesError` | `src/TremvikPaymentsApi/Errors/GetSchedulesError.cs` |

### ListSchedules

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `ListSchedules(ListSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `hydrate` ← `Hydrate`
- **Returns**: `IReadOnlyList<ScheduleListResponse>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScheduleListResponse>, ListSchedulesError>> ListSchedulesAsResult(ListSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSchedulesRequest` | `src/TremvikPaymentsApi/Requests/Scheduling/ListSchedulesRequest.cs` |
| `Hydrate` | `src/TremvikPaymentsApi/Models/Enums/Hydrate.cs` |
| `ScheduleListResponse` | `src/TremvikPaymentsApi/Models/AllOf/ScheduleListResponse.cs` |
| `ListSchedulesError` | `src/TremvikPaymentsApi/Errors/ListSchedulesError.cs` |

### UpdateSchedule

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `UpdateSchedule(UpdateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScheduleId`, `AccountId`, `Body`
- **Returns**: `ScheduleResponse`
- **Result**: `Task<ApiResult<ScheduleResponse, UpdateScheduleError>> UpdateScheduleAsResult(UpdateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetScheduleValidationError([NotNullWhen(true)] out ScheduleValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScheduleRequest` | `src/TremvikPaymentsApi/Requests/Scheduling/UpdateScheduleRequest.cs` |
| `UpsertSchedule` | `src/TremvikPaymentsApi/Models/UpsertSchedule.cs` |
| `ScheduleResponse` | `src/TremvikPaymentsApi/Models/ScheduleResponse.cs` |
| `UpdateScheduleError` | `src/TremvikPaymentsApi/Errors/UpdateScheduleError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `ScheduleValidationError` | `src/TremvikPaymentsApi/Models/ScheduleValidationError.cs` |

