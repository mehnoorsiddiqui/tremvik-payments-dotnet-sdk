<!-- Generated file — do not edit; regenerated with the SDK. -->

# Branding — operations

Accessor: `client.Branding` · Source: `src/TremvikPaymentsApi/Api/Branding.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBrand

- **Auth**: `options.OAuth2Auth` (scopes: `write:branding`)
- **Signature**: `CreateBrand(CreateBrandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `BrandProperties`
- **Result**: `Task<ApiResult<BrandProperties, CreateBrandError>> CreateBrandAsResult(CreateBrandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBrandError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetBrandValidationError([NotNullWhen(true)] out BrandValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBrandRequest` | `src/TremvikPaymentsApi/Requests/Branding/CreateBrandRequest.cs` |
| `BrandProperties` | `src/TremvikPaymentsApi/Models/BrandProperties.cs` |
| `CreateBrandError` | `src/TremvikPaymentsApi/Errors/CreateBrandError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `BrandValidationError` | `src/TremvikPaymentsApi/Models/BrandValidationError.cs` |

### GetBrand

- **Auth**: `options.OAuth2Auth` (scopes: `read:branding`)
- **Signature**: `GetBrand(GetBrandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `BrandProperties`
- **Result**: `Task<ApiResult<BrandProperties, GetBrandError>> GetBrandAsResult(GetBrandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBrandError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBrandRequest` | `src/TremvikPaymentsApi/Requests/Branding/GetBrandRequest.cs` |
| `BrandProperties` | `src/TremvikPaymentsApi/Models/BrandProperties.cs` |
| `GetBrandError` | `src/TremvikPaymentsApi/Errors/GetBrandError.cs` |

### UpsertBrand

- **Auth**: `options.OAuth2Auth` (scopes: `write:branding`)
- **Signature**: `UpsertBrand(UpsertBrandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `BrandProperties`
- **Result**: `Task<ApiResult<BrandProperties, UpsertBrandError>> UpsertBrandAsResult(UpsertBrandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpsertBrandError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetBrandValidationError([NotNullWhen(true)] out BrandValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpsertBrandRequest` | `src/TremvikPaymentsApi/Requests/Branding/UpsertBrandRequest.cs` |
| `BrandProperties` | `src/TremvikPaymentsApi/Models/BrandProperties.cs` |
| `UpsertBrandError` | `src/TremvikPaymentsApi/Errors/UpsertBrandError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `BrandValidationError` | `src/TremvikPaymentsApi/Models/BrandValidationError.cs` |

