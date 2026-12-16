using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core;
using TremvikPaymentsApi.Core.Exceptions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Request;
using TremvikPaymentsApi.Core.Response;
using TremvikPaymentsApi.Errors;
using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Requests.Products;

namespace TremvikPaymentsApi.Api;

public sealed class Products
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Products(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Product"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProductError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new product for the specified account.
    /// </remarks>
    public Task<Product> CreateProduct(CreateProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/products"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Product>(),
            CreateProductError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Product"/> of <see cref="CreateProductError"/> instance.</returns>
    /// <remarks>
    /// Creates a new product for the specified account.
    /// </remarks>
    public Task<ApiResult<Product, CreateProductError>> CreateProductAsResult(CreateProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/products"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Product>(),
            CreateProductError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisableProductError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disable a product by ID.
    /// <para>
    /// The product will no longer be available, but will remain in the system for historical and reporting purposes.
    /// </para>
    /// </remarks>
    public Task DisableProduct(DisableProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/products/{productId}"),
            [new TemplateParam("productId", request.ProductId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisableProductError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DisableProductError"/> instance.</returns>
    /// <remarks>
    /// Disable a product by ID.
    /// <para>
    /// The product will no longer be available, but will remain in the system for historical and reporting purposes.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, DisableProductError>> DisableProductAsResult(DisableProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/products/{productId}"),
            [new TemplateParam("productId", request.ProductId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisableProductError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Product"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProductError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a product by ID.
    /// </remarks>
    public Task<Product> GetProduct(GetProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/products/{productId}"),
            [new TemplateParam("productId", request.ProductId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Product>(),
            GetProductError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Product"/> of <see cref="GetProductError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a product by ID.
    /// </remarks>
    public Task<ApiResult<Product, GetProductError>> GetProductAsResult(GetProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/products/{productId}"),
            [new TemplateParam("productId", request.ProductId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Product>(),
            GetProductError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List product categories
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProductCategories"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProductCategoriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full, read-only list of product categories from the product taxonomy.
    /// </remarks>
    public Task<ProductCategories> ListProductCategories(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/product-categories"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ProductCategories>(),
            ListProductCategoriesError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List product categories
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ProductCategories"/> of <see cref="ListProductCategoriesError"/> instance.</returns>
    /// <remarks>
    /// Returns the full, read-only list of product categories from the product taxonomy.
    /// </remarks>
    public Task<ApiResult<ProductCategories, ListProductCategoriesError>> ListProductCategoriesAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/product-categories"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ProductCategories>(),
            ListProductCategoriesError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List products
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Product"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProductsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List active (non-disabled) products for an account.
    /// </remarks>
    public Task<IReadOnlyList<Product>> ListProducts(ListProductsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/products"),
            [],
            [
                new Param("title", request.Title),
                new Param("category", request.Category),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Product>>(),
            ListProductsError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List products
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Product"/> of <see cref="ListProductsError"/> instance.</returns>
    /// <remarks>
    /// List active (non-disabled) products for an account.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Product>, ListProductsError>> ListProductsAsResult(ListProductsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/products"),
            [],
            [
                new Param("title", request.Title),
                new Param("category", request.Category),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Product>>(),
            ListProductsError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Product"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateProductError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a product and its options.
    /// </remarks>
    public Task<Product> UpdateProduct(UpdateProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/products/{productId}"),
            [new TemplateParam("productId", request.ProductId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Product>(),
            UpdateProductError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Product"/> of <see cref="UpdateProductError"/> instance.</returns>
    /// <remarks>
    /// Update a product and its options.
    /// </remarks>
    public Task<ApiResult<Product, UpdateProductError>> UpdateProductAsResult(UpdateProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/products/{productId}"),
            [new TemplateParam("productId", request.ProductId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Product>(),
            UpdateProductError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);
}
