<!-- Generated file — do not edit; regenerated with the SDK. -->

# VettingApi — operations

Accessor: `client.VettingApi` · Source: `src/TremvikPaymentsApi/Api/VettingApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetVetting

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `GetVetting(GetVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `Vetting`
- **Result**: `Task<ApiResult<Vetting, GetVettingError>> GetVettingAsResult(GetVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetVettingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVettingRequest` | `src/TremvikPaymentsApi/Requests/VettingApi/GetVettingRequest.cs` |
| `Vetting` | `src/TremvikPaymentsApi/Models/Vetting.cs` |
| `GetVettingError` | `src/TremvikPaymentsApi/Errors/GetVettingError.cs` |

### SaveVetting

- **Auth**: `options.OAuth2Auth` (scopes: `write:profile`)
- **Signature**: `SaveVetting(SaveVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Vetting`
- **Result**: `Task<ApiResult<Vetting, SaveVettingError>> SaveVettingAsResult(SaveVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SaveVettingError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetUpsertVettingError([NotNullWhen(true)] out UpsertVettingError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SaveVettingRequest` | `src/TremvikPaymentsApi/Requests/VettingApi/SaveVettingRequest.cs` |
| `UpsertVetting` | `src/TremvikPaymentsApi/Models/UpsertVetting.cs` |
| `Vetting` | `src/TremvikPaymentsApi/Models/Vetting.cs` |
| `SaveVettingError` | `src/TremvikPaymentsApi/Errors/SaveVettingError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `UpsertVettingError` | `src/TremvikPaymentsApi/Models/UpsertVettingError.cs` |

### UpsertVetting

- **Auth**: `options.OAuth2Auth` (scopes: `write:profile`)
- **Signature**: `UpsertVetting(UpsertVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Vetting`
- **Result**: `Task<ApiResult<Vetting, UpsertVettingApiError>> UpsertVettingAsResult(UpsertVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpsertVettingApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetUpdateVettingError([NotNullWhen(true)] out UpdateVettingError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpsertVettingRequest` | `src/TremvikPaymentsApi/Requests/VettingApi/UpsertVettingRequest.cs` |
| `UpdateVetting` | `src/TremvikPaymentsApi/Models/UpdateVetting.cs` |
| `Vetting` | `src/TremvikPaymentsApi/Models/Vetting.cs` |
| `UpsertVettingApiError` | `src/TremvikPaymentsApi/Errors/UpsertVettingApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `UpdateVettingError` | `src/TremvikPaymentsApi/Models/UpdateVettingError.cs` |

