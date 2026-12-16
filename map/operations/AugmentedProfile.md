<!-- Generated file — do not edit; regenerated with the SDK. -->

# AugmentedProfile — operations

Accessor: `client.AugmentedProfile` · Source: `src/TremvikPaymentsApi/Api/AugmentedProfile.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAugmentationProfile

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile-augmentation`)
- **Signature**: `GetAugmentationProfile(GetAugmentationProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Email`
- **Query params (wire ← C#)**: `email` ← `Email`
- **Returns**: `AugmentedBusinessResponse`
- **Result**: `Task<ApiResult<AugmentedBusinessResponse, GetAugmentationProfileError>> GetAugmentationProfileAsResult(GetAugmentationProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAugmentationProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAugmentationProfileRequest` | `src/TremvikPaymentsApi/Requests/AugmentedProfile/GetAugmentationProfileRequest.cs` |
| `AugmentedBusinessResponse` | `src/TremvikPaymentsApi/Models/AugmentedBusinessResponse.cs` |
| `GetAugmentationProfileError` | `src/TremvikPaymentsApi/Errors/GetAugmentationProfileError.cs` |

