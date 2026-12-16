<!-- Generated file — do not edit; regenerated with the SDK. -->

# Institutions — operations

Accessor: `client.Institutions` · Source: `src/TremvikPaymentsApi/Api/Institutions.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListInstitutions

- **Auth**: `options.OAuth2Auth` (scopes: `read:fed`)
- **Signature**: `ListInstitutions(ListInstitutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `name` ← `Name`, `routingNumber` ← `RoutingNumber`, `state` ← `State`, `limit` ← `Limit`
- **Returns**: `FinancialInstitutions`
- **Result**: `Task<ApiResult<FinancialInstitutions, ListInstitutionsError>> ListInstitutionsAsResult(ListInstitutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstitutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstitutionsRequest` | `src/TremvikPaymentsApi/Requests/Institutions/ListInstitutionsRequest.cs` |
| `FinancialInstitutions` | `src/TremvikPaymentsApi/Models/FinancialInstitutions.cs` |
| `ListInstitutionsError` | `src/TremvikPaymentsApi/Errors/ListInstitutionsError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### SearchInstitutions

- **Auth**: `options.OAuth2Auth` (scopes: `read:institutions`)
- **Signature**: `SearchInstitutions(SearchInstitutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `name` ← `Name`, `routingNumber` ← `RoutingNumber`, `limit` ← `Limit`
- **Returns**: `InstitutionsSearchResponse`
- **Result**: `Task<ApiResult<InstitutionsSearchResponse, SearchInstitutionsError>> SearchInstitutionsAsResult(SearchInstitutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchInstitutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchInstitutionsRequest` | `src/TremvikPaymentsApi/Requests/Institutions/SearchInstitutionsRequest.cs` |
| `InstitutionsSearchResponse` | `src/TremvikPaymentsApi/Models/InstitutionsSearchResponse.cs` |
| `SearchInstitutionsError` | `src/TremvikPaymentsApi/Errors/SearchInstitutionsError.cs` |

