<!-- Generated file — do not edit; regenerated with the SDK. -->

# Purses — operations

Accessor: `client.Purses` · Source: `src/TremvikPaymentsApi/Api/Purses.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePurse

- **Auth**: `options.OAuth2Auth` (scopes: `write:purses`)
- **Signature**: `CreatePurse(CreatePurseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Purse`
- **Result**: `Task<ApiResult<Purse, CreatePurseError>> CreatePurseAsResult(CreatePurseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePurseError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetCreatePurseValidationError([NotNullWhen(true)] out CreatePurseValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePurseRequest` | `src/TremvikPaymentsApi/Requests/Purses/CreatePurseRequest.cs` |
| `CreatePurse` | `src/TremvikPaymentsApi/Models/CreatePurse.cs` |
| `Purse` | `src/TremvikPaymentsApi/Models/Purse.cs` |
| `CreatePurseError` | `src/TremvikPaymentsApi/Errors/CreatePurseError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `CreatePurseValidationError` | `src/TremvikPaymentsApi/Models/CreatePurseValidationError.cs` |

### GetPurse

- **Auth**: `options.OAuth2Auth` (scopes: `read:purses`)
- **Signature**: `GetPurse(GetPurseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PurseId`, `AccountId`
- **Returns**: `Purse`
- **Result**: `Task<ApiResult<Purse, GetPurseError>> GetPurseAsResult(GetPurseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPurseError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPurseRequest` | `src/TremvikPaymentsApi/Requests/Purses/GetPurseRequest.cs` |
| `Purse` | `src/TremvikPaymentsApi/Models/Purse.cs` |
| `GetPurseError` | `src/TremvikPaymentsApi/Errors/GetPurseError.cs` |

### ListPurses

- **Auth**: `options.OAuth2Auth` (scopes: `read:purses`)
- **Signature**: `ListPurses(ListPursesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `status` ← `Status`, `purseType` ← `PurseType`, `skip` ← `Skip`, `count` ← `Count`
- **Returns**: `IReadOnlyList<Purse>`
- **Result**: `Task<ApiResult<IReadOnlyList<Purse>, ListPursesError>> ListPursesAsResult(ListPursesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPursesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetListPursesValidationError([NotNullWhen(true)] out ListPursesValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPursesRequest` | `src/TremvikPaymentsApi/Requests/Purses/ListPursesRequest.cs` |
| `PurseStatus` | `src/TremvikPaymentsApi/Models/Enums/PurseStatus.cs` |
| `PurseType` | `src/TremvikPaymentsApi/Models/Enums/PurseType.cs` |
| `Purse` | `src/TremvikPaymentsApi/Models/Purse.cs` |
| `ListPursesError` | `src/TremvikPaymentsApi/Errors/ListPursesError.cs` |
| `ListPursesValidationError` | `src/TremvikPaymentsApi/Models/ListPursesValidationError.cs` |

### UpdatePurse

- **Auth**: `options.OAuth2Auth` (scopes: `write:purses`)
- **Signature**: `UpdatePurse(UpdatePurseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PurseId`, `AccountId`, `Body`
- **Returns**: `Purse`
- **Result**: `Task<ApiResult<Purse, UpdatePurseError>> UpdatePurseAsResult(UpdatePurseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePurseError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetPatchPurseValidationError([NotNullWhen(true)] out PatchPurseValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePurseRequest` | `src/TremvikPaymentsApi/Requests/Purses/UpdatePurseRequest.cs` |
| `PatchPurse` | `src/TremvikPaymentsApi/Models/PatchPurse.cs` |
| `Purse` | `src/TremvikPaymentsApi/Models/Purse.cs` |
| `UpdatePurseError` | `src/TremvikPaymentsApi/Errors/UpdatePurseError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `PatchPurseValidationError` | `src/TremvikPaymentsApi/Models/PatchPurseValidationError.cs` |

