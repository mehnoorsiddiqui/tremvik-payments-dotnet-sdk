<!-- Generated file — do not edit; regenerated with the SDK. -->

# Products — operations

Accessor: `client.Products` · Source: `src/TremvikPaymentsApi/Api/Products.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateProduct

- **Auth**: `options.OAuth2Auth`
- **Signature**: `CreateProduct(CreateProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Product`
- **Result**: `Task<ApiResult<Product, CreateProductError>> CreateProductAsResult(CreateProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetProductRequestValidationError([NotNullWhen(true)] out ProductRequestValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProductRequest` | `src/TremvikPaymentsApi/Requests/Products/CreateProductRequest.cs` |
| `ProductRequest` | `src/TremvikPaymentsApi/Models/ProductRequest.cs` |
| `Product` | `src/TremvikPaymentsApi/Models/Product.cs` |
| `CreateProductError` | `src/TremvikPaymentsApi/Errors/CreateProductError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `ProductRequestValidationError` | `src/TremvikPaymentsApi/Models/ProductRequestValidationError.cs` |

### DisableProduct

- **Auth**: `options.OAuth2Auth`
- **Signature**: `DisableProduct(DisableProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`, `AccountId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisableProductError>> DisableProductAsResult(DisableProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableProductRequest` | `src/TremvikPaymentsApi/Requests/Products/DisableProductRequest.cs` |
| `DisableProductError` | `src/TremvikPaymentsApi/Errors/DisableProductError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetProduct

- **Auth**: `options.OAuth2Auth`
- **Signature**: `GetProduct(GetProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`, `AccountId`
- **Returns**: `Product`
- **Result**: `Task<ApiResult<Product, GetProductError>> GetProductAsResult(GetProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProductRequest` | `src/TremvikPaymentsApi/Requests/Products/GetProductRequest.cs` |
| `Product` | `src/TremvikPaymentsApi/Models/Product.cs` |
| `GetProductError` | `src/TremvikPaymentsApi/Errors/GetProductError.cs` |

### ListProductCategories

- **Auth**: `options.OAuth2Auth`
- **Signature**: `ListProductCategories(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ProductCategories`
- **Result**: `Task<ApiResult<ProductCategories, ListProductCategoriesError>> ListProductCategoriesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProductCategoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProductCategories` | `src/TremvikPaymentsApi/Models/ProductCategories.cs` |
| `ListProductCategoriesError` | `src/TremvikPaymentsApi/Errors/ListProductCategoriesError.cs` |

### ListProducts

- **Auth**: `options.OAuth2Auth`
- **Signature**: `ListProducts(ListProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `title` ← `Title`, `category` ← `Category`, `skip` ← `Skip`, `count` ← `Count`
- **Returns**: `IReadOnlyList<Product>`
- **Result**: `Task<ApiResult<IReadOnlyList<Product>, ListProductsError>> ListProductsAsResult(ListProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProductsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProductsRequest` | `src/TremvikPaymentsApi/Requests/Products/ListProductsRequest.cs` |
| `Product` | `src/TremvikPaymentsApi/Models/Product.cs` |
| `ListProductsError` | `src/TremvikPaymentsApi/Errors/ListProductsError.cs` |

### UpdateProduct

- **Auth**: `options.OAuth2Auth`
- **Signature**: `UpdateProduct(UpdateProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`, `AccountId`, `Body`
- **Returns**: `Product`
- **Result**: `Task<ApiResult<Product, UpdateProductError>> UpdateProductAsResult(UpdateProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetProductRequestValidationError([NotNullWhen(true)] out ProductRequestValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProductRequest` | `src/TremvikPaymentsApi/Requests/Products/UpdateProductRequest.cs` |
| `ProductRequest` | `src/TremvikPaymentsApi/Models/ProductRequest.cs` |
| `Product` | `src/TremvikPaymentsApi/Models/Product.cs` |
| `UpdateProductError` | `src/TremvikPaymentsApi/Errors/UpdateProductError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `ProductRequestValidationError` | `src/TremvikPaymentsApi/Models/ProductRequestValidationError.cs` |

