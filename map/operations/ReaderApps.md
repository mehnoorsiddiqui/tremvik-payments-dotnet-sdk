<!-- Generated file — do not edit; regenerated with the SDK. -->

# ReaderApps — operations

Accessor: `client.ReaderApps` · Source: `src/TremvikPaymentsApi/Api/ReaderApps.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReaderApp

- **Auth**: `options.OAuth2Auth` (scopes: `write:reader-apps`)
- **Signature**: `CreateReaderApp(CreateReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ReaderApp`
- **Result**: `Task<ApiResult<ReaderApp, CreateReaderAppError>> CreateReaderAppAsResult(CreateReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReaderAppError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetReaderAppError([NotNullWhen(true)] out ReaderAppError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReaderAppRequest` | `src/TremvikPaymentsApi/Requests/ReaderApps/CreateReaderAppRequest.cs` |
| `CreateReaderApp` | `src/TremvikPaymentsApi/Models/CreateReaderApp.cs` |
| `ReaderApp` | `src/TremvikPaymentsApi/Models/ReaderApp.cs` |
| `CreateReaderAppError` | `src/TremvikPaymentsApi/Errors/CreateReaderAppError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `ReaderAppError` | `src/TremvikPaymentsApi/Models/ReaderAppError.cs` |

### CreateReaderAppVersion

- **Auth**: `options.OAuth2Auth` (scopes: `write:reader-apps`)
- **Signature**: `CreateReaderAppVersion(CreateReaderAppVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReaderAppId`, `Body`
- **Returns**: `ReaderAppVersion`
- **Result**: `Task<ApiResult<ReaderAppVersion, CreateReaderAppVersionError>> CreateReaderAppVersionAsResult(CreateReaderAppVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReaderAppVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetReaderAppError([NotNullWhen(true)] out ReaderAppError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReaderAppVersionRequest` | `src/TremvikPaymentsApi/Requests/ReaderApps/CreateReaderAppVersionRequest.cs` |
| `ReaderAppVersion` | `src/TremvikPaymentsApi/Models/ReaderAppVersion.cs` |
| `CreateReaderAppVersionError` | `src/TremvikPaymentsApi/Errors/CreateReaderAppVersionError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `ReaderAppError` | `src/TremvikPaymentsApi/Models/ReaderAppError.cs` |

### DeleteReaderApp

- **Auth**: `options.OAuth2Auth` (scopes: `write:reader-apps`)
- **Signature**: `DeleteReaderApp(DeleteReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReaderAppId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteReaderAppError>> DeleteReaderAppAsResult(DeleteReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReaderAppError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReaderAppRequest` | `src/TremvikPaymentsApi/Requests/ReaderApps/DeleteReaderAppRequest.cs` |
| `DeleteReaderAppError` | `src/TremvikPaymentsApi/Errors/DeleteReaderAppError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetReaderApp

- **Auth**: `options.OAuth2Auth` (scopes: `read:reader-apps`)
- **Signature**: `GetReaderApp(GetReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReaderAppId`
- **Returns**: `ReaderApp`
- **Result**: `Task<ApiResult<ReaderApp, GetReaderAppError>> GetReaderAppAsResult(GetReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReaderAppError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReaderAppRequest` | `src/TremvikPaymentsApi/Requests/ReaderApps/GetReaderAppRequest.cs` |
| `ReaderApp` | `src/TremvikPaymentsApi/Models/ReaderApp.cs` |
| `GetReaderAppError` | `src/TremvikPaymentsApi/Errors/GetReaderAppError.cs` |

### ListReaderApps

- **Auth**: `options.OAuth2Auth` (scopes: `read:reader-apps`)
- **Signature**: `ListReaderApps(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ReaderApp>`
- **Result**: `Task<ApiResult<IReadOnlyList<ReaderApp>, ListReaderAppsError>> ListReaderAppsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReaderAppsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReaderApp` | `src/TremvikPaymentsApi/Models/ReaderApp.cs` |
| `ListReaderAppsError` | `src/TremvikPaymentsApi/Errors/ListReaderAppsError.cs` |

