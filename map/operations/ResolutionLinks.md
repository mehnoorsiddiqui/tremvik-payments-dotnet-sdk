<!-- Generated file — do not edit; regenerated with the SDK. -->

# ResolutionLinks — operations

Accessor: `client.ResolutionLinks` · Source: `src/TremvikPaymentsApi/Api/ResolutionLinks.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateResolutionLink

- **Auth**: `options.OAuth2Auth` (scopes: `write:profile`, `write:principals`, `write:files`)
- **Signature**: `CreateResolutionLink(CreateResolutionLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `ResolutionLink`
- **Result**: `Task<ApiResult<ResolutionLink, CreateResolutionLinkApiError>> CreateResolutionLinkAsResult(CreateResolutionLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateResolutionLinkApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetCreateResolutionLinkError([NotNullWhen(true)] out CreateResolutionLinkError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateResolutionLinkRequest` | `src/TremvikPaymentsApi/Requests/ResolutionLinks/CreateResolutionLinkRequest.cs` |
| `CreateResolutionLink` | `src/TremvikPaymentsApi/Models/CreateResolutionLink.cs` |
| `ResolutionLink` | `src/TremvikPaymentsApi/Models/ResolutionLink.cs` |
| `CreateResolutionLinkApiError` | `src/TremvikPaymentsApi/Errors/CreateResolutionLinkApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `CreateResolutionLinkError` | `src/TremvikPaymentsApi/Models/CreateResolutionLinkError.cs` |

### DisableResolutionLink

- **Auth**: `options.OAuth2Auth` (scopes: `write:profile`)
- **Signature**: `DisableResolutionLink(DisableResolutionLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResolutionLinkCode`, `AccountId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisableResolutionLinkError>> DisableResolutionLinkAsResult(DisableResolutionLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableResolutionLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableResolutionLinkRequest` | `src/TremvikPaymentsApi/Requests/ResolutionLinks/DisableResolutionLinkRequest.cs` |
| `DisableResolutionLinkError` | `src/TremvikPaymentsApi/Errors/DisableResolutionLinkError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetResolutionLink

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `GetResolutionLink(GetResolutionLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResolutionLinkCode`, `AccountId`
- **Returns**: `ResolutionLink`
- **Result**: `Task<ApiResult<ResolutionLink, GetResolutionLinkError>> GetResolutionLinkAsResult(GetResolutionLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResolutionLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResolutionLinkRequest` | `src/TremvikPaymentsApi/Requests/ResolutionLinks/GetResolutionLinkRequest.cs` |
| `ResolutionLink` | `src/TremvikPaymentsApi/Models/ResolutionLink.cs` |
| `GetResolutionLinkError` | `src/TremvikPaymentsApi/Errors/GetResolutionLinkError.cs` |

### ListResolutionLinks

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `ListResolutionLinks(ListResolutionLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `IReadOnlyList<ResolutionLink>`
- **Result**: `Task<ApiResult<IReadOnlyList<ResolutionLink>, ListResolutionLinksError>> ListResolutionLinksAsResult(ListResolutionLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListResolutionLinksError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResolutionLinksRequest` | `src/TremvikPaymentsApi/Requests/ResolutionLinks/ListResolutionLinksRequest.cs` |
| `ResolutionLink` | `src/TremvikPaymentsApi/Models/ResolutionLink.cs` |
| `ListResolutionLinksError` | `src/TremvikPaymentsApi/Errors/ListResolutionLinksError.cs` |

