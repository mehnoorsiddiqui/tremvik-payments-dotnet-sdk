<!-- Generated file — do not edit; regenerated with the SDK. -->

# AugmentedAddress — operations

Accessor: `client.AugmentedAddress` · Source: `src/TremvikPaymentsApi/Api/AugmentedAddress.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAugmentationAddress

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile-augmentation`)
- **Signature**: `GetAugmentationAddress(GetAugmentationAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Search`
- **Query params (wire ← C#)**: `search` ← `Search`, `maxResults` ← `MaxResults`, `includeCities` ← `IncludeCities`, `includeStates` ← `IncludeStates`, `includeZipcodes` ← `IncludeZipcodes`, `excludeStates` ← `ExcludeStates`, `preferCities` ← `PreferCities`, `preferStates` ← `PreferStates`, `preferZipcodes` ← `PreferZipcodes`, `preferRatio` ← `PreferRatio`, `preferGeolocation` ← `PreferGeolocation`, `selected` ← `Selected`, `source` ← `Source`
- **Returns**: `AugmentedAddressResponse`
- **Result**: `Task<ApiResult<AugmentedAddressResponse, GetAugmentationAddressError>> GetAugmentationAddressAsResult(GetAugmentationAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAugmentationAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAugmentationAddressRequest` | `src/TremvikPaymentsApi/Requests/AugmentedAddress/GetAugmentationAddressRequest.cs` |
| `AugmentedAddressResponse` | `src/TremvikPaymentsApi/Models/AugmentedAddressResponse.cs` |
| `GetAugmentationAddressError` | `src/TremvikPaymentsApi/Errors/GetAugmentationAddressError.cs` |

