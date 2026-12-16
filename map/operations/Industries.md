<!-- Generated file — do not edit; regenerated with the SDK. -->

# Industries — operations

Accessor: `client.Industries` · Source: `src/TremvikPaymentsApi/Api/Industries.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListIndustries

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile-augmentation`)
- **Signature**: `ListIndustries(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AugmentedIndustries`
- **Result**: `Task<ApiResult<AugmentedIndustries, ListIndustriesError>> ListIndustriesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIndustriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AugmentedIndustries` | `src/TremvikPaymentsApi/Models/AugmentedIndustries.cs` |
| `ListIndustriesError` | `src/TremvikPaymentsApi/Errors/ListIndustriesError.cs` |

