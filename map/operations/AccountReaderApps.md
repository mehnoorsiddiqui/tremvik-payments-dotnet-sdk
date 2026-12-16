<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccountReaderApps — operations

Accessor: `client.AccountReaderApps` · Source: `src/TremvikPaymentsApi/Api/AccountReaderApps.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAccountReaderApp

- **Auth**: `options.OAuth2Auth` (scopes: `read:reader-apps`)
- **Signature**: `GetAccountReaderApp(GetAccountReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ReaderAppId`
- **Returns**: `AccountReaderApp`
- **Result**: `Task<ApiResult<AccountReaderApp, GetAccountReaderAppError>> GetAccountReaderAppAsResult(GetAccountReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccountReaderAppError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountReaderAppRequest` | `src/TremvikPaymentsApi/Requests/AccountReaderApps/GetAccountReaderAppRequest.cs` |
| `AccountReaderApp` | `src/TremvikPaymentsApi/Models/AccountReaderApp.cs` |
| `GetAccountReaderAppError` | `src/TremvikPaymentsApi/Errors/GetAccountReaderAppError.cs` |

### GetTerminalConfiguration

- **Auth**: `options.OAuth2Auth` (scopes: `read:terminal-configuration`)
- **Signature**: `GetTerminalConfiguration(GetTerminalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReaderAppId`, `AccountId`
- **Returns**: `TerminalConfiguration`
- **Result**: `Task<ApiResult<TerminalConfiguration, GetTerminalConfigurationError>> GetTerminalConfigurationAsResult(GetTerminalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTerminalConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTerminalConfigurationRequest` | `src/TremvikPaymentsApi/Requests/AccountReaderApps/GetTerminalConfigurationRequest.cs` |
| `TerminalConfiguration` | `src/TremvikPaymentsApi/Models/TerminalConfiguration.cs` |
| `GetTerminalConfigurationError` | `src/TremvikPaymentsApi/Errors/GetTerminalConfigurationError.cs` |

### LinkAccountReaderApp

- **Auth**: `options.OAuth2Auth` (scopes: `write:reader-apps`)
- **Signature**: `LinkAccountReaderApp(LinkAccountReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `AccountReaderApp`
- **Result**: `Task<ApiResult<AccountReaderApp, LinkAccountReaderAppError>> LinkAccountReaderAppAsResult(LinkAccountReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<LinkAccountReaderAppError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetAccountReaderAppError([NotNullWhen(true)] out AccountReaderAppError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LinkAccountReaderAppRequest` | `src/TremvikPaymentsApi/Requests/AccountReaderApps/LinkAccountReaderAppRequest.cs` |
| `LinkAccountReaderApp` | `src/TremvikPaymentsApi/Models/LinkAccountReaderApp.cs` |
| `AccountReaderApp` | `src/TremvikPaymentsApi/Models/AccountReaderApp.cs` |
| `LinkAccountReaderAppError` | `src/TremvikPaymentsApi/Errors/LinkAccountReaderAppError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `AccountReaderAppError` | `src/TremvikPaymentsApi/Models/AccountReaderAppError.cs` |

### ListAccountReaderApps

- **Auth**: `options.OAuth2Auth` (scopes: `read:reader-apps`)
- **Signature**: `ListAccountReaderApps(ListAccountReaderAppsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `IReadOnlyList<AccountReaderApp>`
- **Result**: `Task<ApiResult<IReadOnlyList<AccountReaderApp>, ListAccountReaderAppsError>> ListAccountReaderAppsAsResult(ListAccountReaderAppsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccountReaderAppsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountReaderAppsRequest` | `src/TremvikPaymentsApi/Requests/AccountReaderApps/ListAccountReaderAppsRequest.cs` |
| `AccountReaderApp` | `src/TremvikPaymentsApi/Models/AccountReaderApp.cs` |
| `ListAccountReaderAppsError` | `src/TremvikPaymentsApi/Errors/ListAccountReaderAppsError.cs` |

