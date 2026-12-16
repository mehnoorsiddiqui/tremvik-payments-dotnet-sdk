<!-- Generated file — do not edit; regenerated with the SDK. -->

# Remits — operations

Accessor: `client.Remits` · Source: `src/TremvikPaymentsApi/Api/Remits.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRemitConfig

- **Auth**: `options.OAuth2Auth` (scopes: `write:purses`)
- **Signature**: `CreateRemitConfig(CreateRemitConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `RemitConfig`
- **Result**: `Task<ApiResult<RemitConfig, CreateRemitConfigApiError>> CreateRemitConfigAsResult(CreateRemitConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRemitConfigApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetCreateRemitConfigError([NotNullWhen(true)] out CreateRemitConfigError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRemitConfigRequest` | `src/TremvikPaymentsApi/Requests/Remits/CreateRemitConfigRequest.cs` |
| `CreateRemitConfig` | `src/TremvikPaymentsApi/Models/CreateRemitConfig.cs` |
| `RemitConfig` | `src/TremvikPaymentsApi/Models/RemitConfig.cs` |
| `CreateRemitConfigApiError` | `src/TremvikPaymentsApi/Errors/CreateRemitConfigApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `CreateRemitConfigError` | `src/TremvikPaymentsApi/Models/CreateRemitConfigError.cs` |

### GetRemit

- **Auth**: `options.OAuth2Auth` (scopes: `read:purses`)
- **Signature**: `GetRemit(GetRemitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PurseId`, `RemitId`, `AccountId`
- **Returns**: `Remit`
- **Result**: `Task<ApiResult<Remit, GetRemitError>> GetRemitAsResult(GetRemitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRemitError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRemitRequest` | `src/TremvikPaymentsApi/Requests/Remits/GetRemitRequest.cs` |
| `Remit` | `src/TremvikPaymentsApi/Models/Remit.cs` |
| `GetRemitError` | `src/TremvikPaymentsApi/Errors/GetRemitError.cs` |

### GetRemitConfig

- **Auth**: `options.OAuth2Auth` (scopes: `read:purses`)
- **Signature**: `GetRemitConfig(GetRemitConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RemitConfigId`, `AccountId`
- **Returns**: `RemitConfig`
- **Result**: `Task<ApiResult<RemitConfig, GetRemitConfigError>> GetRemitConfigAsResult(GetRemitConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRemitConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRemitConfigRequest` | `src/TremvikPaymentsApi/Requests/Remits/GetRemitConfigRequest.cs` |
| `RemitConfig` | `src/TremvikPaymentsApi/Models/RemitConfig.cs` |
| `GetRemitConfigError` | `src/TremvikPaymentsApi/Errors/GetRemitConfigError.cs` |

### ListRemitConfigs

- **Auth**: `options.OAuth2Auth` (scopes: `read:purses`)
- **Signature**: `ListRemitConfigs(ListRemitConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `IReadOnlyList<RemitConfig>`
- **Result**: `Task<ApiResult<IReadOnlyList<RemitConfig>, ListRemitConfigsError>> ListRemitConfigsAsResult(ListRemitConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRemitConfigsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRemitConfigsRequest` | `src/TremvikPaymentsApi/Requests/Remits/ListRemitConfigsRequest.cs` |
| `RemitConfig` | `src/TremvikPaymentsApi/Models/RemitConfig.cs` |
| `ListRemitConfigsError` | `src/TremvikPaymentsApi/Errors/ListRemitConfigsError.cs` |

### ListRemits

- **Auth**: `options.OAuth2Auth` (scopes: `read:purses`)
- **Signature**: `ListRemits(ListRemitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PurseId`, `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `status` ← `Status`, `statementDescriptor` ← `StatementDescriptor`
- **Returns**: `IReadOnlyList<Remit>`
- **Result**: `Task<ApiResult<IReadOnlyList<Remit>, ListRemitsError>> ListRemitsAsResult(ListRemitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRemitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRemitsRequest` | `src/TremvikPaymentsApi/Requests/Remits/ListRemitsRequest.cs` |
| `RemitStatus` | `src/TremvikPaymentsApi/Models/Enums/RemitStatus.cs` |
| `Remit` | `src/TremvikPaymentsApi/Models/Remit.cs` |
| `ListRemitsError` | `src/TremvikPaymentsApi/Errors/ListRemitsError.cs` |

### UpdateRemitConfig

- **Auth**: `options.OAuth2Auth` (scopes: `write:purses`)
- **Signature**: `UpdateRemitConfig(UpdateRemitConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RemitConfigId`, `AccountId`, `Body`
- **Returns**: `RemitConfig`
- **Result**: `Task<ApiResult<RemitConfig, UpdateRemitConfigError>> UpdateRemitConfigAsResult(UpdateRemitConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRemitConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetPatchRemitConfigError([NotNullWhen(true)] out PatchRemitConfigError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRemitConfigRequest` | `src/TremvikPaymentsApi/Requests/Remits/UpdateRemitConfigRequest.cs` |
| `PatchRemitConfig` | `src/TremvikPaymentsApi/Models/PatchRemitConfig.cs` |
| `RemitConfig` | `src/TremvikPaymentsApi/Models/RemitConfig.cs` |
| `UpdateRemitConfigError` | `src/TremvikPaymentsApi/Errors/UpdateRemitConfigError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `PatchRemitConfigError` | `src/TremvikPaymentsApi/Models/PatchRemitConfigError.cs` |

