<!-- Generated file — do not edit; regenerated with the SDK. -->

# Cards — operations

Accessor: `client.Cards` · Source: `src/TremvikPaymentsApi/Api/Cards.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DisableCard

- **Auth**: `options.OAuth2Auth` (scopes: `write:cards`)
- **Signature**: `DisableCard(DisableCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CardId`, `AccountId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisableCardError>> DisableCardAsResult(DisableCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableCardError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableCardRequest` | `src/TremvikPaymentsApi/Requests/Cards/DisableCardRequest.cs` |
| `DisableCardError` | `src/TremvikPaymentsApi/Errors/DisableCardError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetCard

- **Auth**: `options.OAuth2Auth` (scopes: `read:cards`)
- **Signature**: `GetCard(GetCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CardId`, `AccountId`
- **Returns**: `Card`
- **Result**: `Task<ApiResult<Card, GetCardError>> GetCardAsResult(GetCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCardError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCardRequest` | `src/TremvikPaymentsApi/Requests/Cards/GetCardRequest.cs` |
| `Card` | `src/TremvikPaymentsApi/Models/Card.cs` |
| `GetCardError` | `src/TremvikPaymentsApi/Errors/GetCardError.cs` |

### GetCardMetadata

- **Auth**: `options.OAuth2Auth` (scopes: `read:card-metadata`)
- **Signature**: `GetCardMetadata(GetCardMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CardMetadata`
- **Result**: `Task<ApiResult<CardMetadata, GetCardMetadataError>> GetCardMetadataAsResult(GetCardMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCardMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetCardMetadataRequestError([NotNullWhen(true)] out CardMetadataRequestError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCardMetadataRequest` | `src/TremvikPaymentsApi/Requests/Cards/GetCardMetadataRequest.cs` |
| `CardMetadataRequest` | `src/TremvikPaymentsApi/Models/CardMetadataRequest.cs` |
| `CardMetadata` | `src/TremvikPaymentsApi/Models/CardMetadata.cs` |
| `GetCardMetadataError` | `src/TremvikPaymentsApi/Errors/GetCardMetadataError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `CardMetadataRequestError` | `src/TremvikPaymentsApi/Models/CardMetadataRequestError.cs` |

### LinkCard

- **Auth**: `options.OAuth2Auth` (scopes: `write:cards`)
- **Signature**: `LinkCard(LinkCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Card`
- **Result**: `Task<ApiResult<Card, LinkCardApiError>> LinkCardAsResult(LinkCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<LinkCardApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetDuplicateCardError([NotNullWhen(true)] out DuplicateCardError? value)` [409] · `TryGetLinkCardError([NotNullWhen(true)] out LinkCardError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LinkCardRequest` | `src/TremvikPaymentsApi/Requests/Cards/LinkCardRequest.cs` |
| `LinkCardResponseMode` | `src/TremvikPaymentsApi/Models/Enums/LinkCardResponseMode.cs` |
| `LinkCard` | `src/TremvikPaymentsApi/Models/LinkCard.cs` |
| `Card` | `src/TremvikPaymentsApi/Models/Card.cs` |
| `LinkCardApiError` | `src/TremvikPaymentsApi/Errors/LinkCardApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `DuplicateCardError` | `src/TremvikPaymentsApi/Models/DuplicateCardError.cs` |
| `LinkCardError` | `src/TremvikPaymentsApi/Models/LinkCardError.cs` |

### ListCards

- **Auth**: `options.OAuth2Auth` (scopes: `read:cards`)
- **Signature**: `ListCards(ListCardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `Pageable<CardPage, Card>`
- **Result**: `Pageable<ApiResult<CardPage, ListCardsError>, Card> ListCardsAsResult(ListCardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCardsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]
- **Pagination**: link-based via `Pageable` — next-page URL from the response

| Type | Source |
| --- | --- |
| `ListCardsRequest` | `src/TremvikPaymentsApi/Requests/Cards/ListCardsRequest.cs` |
| `CardPage` | `src/TremvikPaymentsApi/Models/CardPage.cs` |
| `ListCardsError` | `src/TremvikPaymentsApi/Errors/ListCardsError.cs` |

### UpdateCard

- **Auth**: `options.OAuth2Auth` (scopes: `write:cards`)
- **Signature**: `UpdateCard(UpdateCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CardId`, `AccountId`, `Body`
- **Returns**: `Card`
- **Result**: `Task<ApiResult<Card, UpdateCardApiError>> UpdateCardAsResult(UpdateCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCardApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetUpdateCardError([NotNullWhen(true)] out UpdateCardError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCardRequest` | `src/TremvikPaymentsApi/Requests/Cards/UpdateCardRequest.cs` |
| `UpdateCard` | `src/TremvikPaymentsApi/Models/UpdateCard.cs` |
| `Card` | `src/TremvikPaymentsApi/Models/Card.cs` |
| `UpdateCardApiError` | `src/TremvikPaymentsApi/Errors/UpdateCardApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `UpdateCardError` | `src/TremvikPaymentsApi/Models/UpdateCardError.cs` |

