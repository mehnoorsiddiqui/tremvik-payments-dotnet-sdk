<!-- Generated file — do not edit; regenerated with the SDK. -->

# Features — operations

Accessor: `client.Features` · Source: `src/TremvikPaymentsApi/Api/Features.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DisableFeature

- **Auth**: `options.OAuth2Auth` (scopes: `write:features`)
- **Signature**: `DisableFeature(DisableFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FeatureId`, `AccountId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisableFeatureError>> DisableFeatureAsResult(DisableFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableFeatureError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableFeatureRequest` | `src/TremvikPaymentsApi/Requests/Features/DisableFeatureRequest.cs` |
| `FeatureId` | `src/TremvikPaymentsApi/Models/Enums/FeatureId.cs` |
| `DisableFeatureError` | `src/TremvikPaymentsApi/Errors/DisableFeatureError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetFeature

- **Auth**: `options.OAuth2Auth` (scopes: `read:features`)
- **Signature**: `GetFeature(GetFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FeatureId`, `AccountId`
- **Returns**: `Feature`
- **Result**: `Task<ApiResult<Feature, GetFeatureError>> GetFeatureAsResult(GetFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFeatureError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFeatureRequest` | `src/TremvikPaymentsApi/Requests/Features/GetFeatureRequest.cs` |
| `FeatureId` | `src/TremvikPaymentsApi/Models/Enums/FeatureId.cs` |
| `Feature` | `src/TremvikPaymentsApi/Models/Feature.cs` |
| `GetFeatureError` | `src/TremvikPaymentsApi/Errors/GetFeatureError.cs` |

### ListFeatures

- **Auth**: `options.OAuth2Auth` (scopes: `read:features`)
- **Signature**: `ListFeatures(ListFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `IReadOnlyList<Feature>`
- **Result**: `Task<ApiResult<IReadOnlyList<Feature>, ListFeaturesError>> ListFeaturesAsResult(ListFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFeaturesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFeaturesRequest` | `src/TremvikPaymentsApi/Requests/Features/ListFeaturesRequest.cs` |
| `Feature` | `src/TremvikPaymentsApi/Models/Feature.cs` |
| `ListFeaturesError` | `src/TremvikPaymentsApi/Errors/ListFeaturesError.cs` |

### RequestFeatures

- **Auth**: `options.OAuth2Auth` (scopes: `write:features`)
- **Signature**: `RequestFeatures(RequestFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `IReadOnlyList<Feature>`
- **Result**: `Task<ApiResult<IReadOnlyList<Feature>, RequestFeaturesError>> RequestFeaturesAsResult(RequestFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RequestFeaturesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetAddFeaturesError([NotNullWhen(true)] out AddFeaturesError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RequestFeaturesRequest` | `src/TremvikPaymentsApi/Requests/Features/RequestFeaturesRequest.cs` |
| `AddFeatures` | `src/TremvikPaymentsApi/Models/AddFeatures.cs` |
| `Feature` | `src/TremvikPaymentsApi/Models/Feature.cs` |
| `RequestFeaturesError` | `src/TremvikPaymentsApi/Errors/RequestFeaturesError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `AddFeaturesError` | `src/TremvikPaymentsApi/Models/AddFeaturesError.cs` |

