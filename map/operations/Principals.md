<!-- Generated file — do not edit; regenerated with the SDK. -->

# Principals — operations

Accessor: `client.Principals` · Source: `src/TremvikPaymentsApi/Api/Principals.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePrincipal

- **Auth**: `options.OAuth2Auth` (scopes: `write:principals`)
- **Signature**: `CreatePrincipal(CreatePrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Principal`
- **Result**: `Task<ApiResult<Principal, CreatePrincipalError>> CreatePrincipalAsResult(CreatePrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePrincipalError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetPrincipalValidationError([NotNullWhen(true)] out PrincipalValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePrincipalRequest` | `src/TremvikPaymentsApi/Requests/Principals/CreatePrincipalRequest.cs` |
| `CreatePrincipal` | `src/TremvikPaymentsApi/Models/AllOf/CreatePrincipal.cs` |
| `Principal` | `src/TremvikPaymentsApi/Models/Principal.cs` |
| `CreatePrincipalError` | `src/TremvikPaymentsApi/Errors/CreatePrincipalError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `PrincipalValidationError` | `src/TremvikPaymentsApi/Models/PrincipalValidationError.cs` |

### DeletePrincipal

- **Auth**: `options.OAuth2Auth` (scopes: `write:principals`)
- **Signature**: `DeletePrincipal(DeletePrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PrincipalId`, `AccountId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeletePrincipalError>> DeletePrincipalAsResult(DeletePrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePrincipalError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePrincipalRequest` | `src/TremvikPaymentsApi/Requests/Principals/DeletePrincipalRequest.cs` |
| `DeletePrincipalError` | `src/TremvikPaymentsApi/Errors/DeletePrincipalError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetPrincipal

- **Auth**: `options.OAuth2Auth` (scopes: `read:principals`)
- **Signature**: `GetPrincipal(GetPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PrincipalId`, `AccountId`
- **Returns**: `Principal`
- **Result**: `Task<ApiResult<Principal, GetPrincipalError>> GetPrincipalAsResult(GetPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPrincipalError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPrincipalRequest` | `src/TremvikPaymentsApi/Requests/Principals/GetPrincipalRequest.cs` |
| `Principal` | `src/TremvikPaymentsApi/Models/Principal.cs` |
| `GetPrincipalError` | `src/TremvikPaymentsApi/Errors/GetPrincipalError.cs` |

### ListPrincipals

- **Auth**: `options.OAuth2Auth` (scopes: `read:principals`)
- **Signature**: `ListPrincipals(ListPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `IReadOnlyList<Principal>`
- **Result**: `Task<ApiResult<IReadOnlyList<Principal>, ListPrincipalsError>> ListPrincipalsAsResult(ListPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPrincipalsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPrincipalsRequest` | `src/TremvikPaymentsApi/Requests/Principals/ListPrincipalsRequest.cs` |
| `Principal` | `src/TremvikPaymentsApi/Models/Principal.cs` |
| `ListPrincipalsError` | `src/TremvikPaymentsApi/Errors/ListPrincipalsError.cs` |

### UpdatePrincipal

- **Auth**: `options.OAuth2Auth` (scopes: `write:principals`)
- **Signature**: `UpdatePrincipal(UpdatePrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PrincipalId`, `AccountId`, `Body`
- **Returns**: `Principal`
- **Result**: `Task<ApiResult<Principal, UpdatePrincipalError>> UpdatePrincipalAsResult(UpdatePrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePrincipalError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePrincipalRequest` | `src/TremvikPaymentsApi/Requests/Principals/UpdatePrincipalRequest.cs` |
| `UpdatePrincipal` | `src/TremvikPaymentsApi/Models/UpdatePrincipal.cs` |
| `Principal` | `src/TremvikPaymentsApi/Models/Principal.cs` |
| `UpdatePrincipalError` | `src/TremvikPaymentsApi/Errors/UpdatePrincipalError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

