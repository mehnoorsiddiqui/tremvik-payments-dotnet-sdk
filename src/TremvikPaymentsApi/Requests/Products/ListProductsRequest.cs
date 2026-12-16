namespace TremvikPaymentsApi.Requests.Products;

/// <summary>
/// The inputs of the ListProducts operation.
/// </summary>
public sealed record ListProductsRequest
{
    /// <summary>
    /// Allows filtering products by title. This supports partial matches and is case-insensitive
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// Filter products by category. Accepts a category ID at any level of the taxonomy;
    /// a product matches when the given category is anywhere in its category's breadcrumb
    /// (i.e. filtering by a top-level category returns products in any of its descendants).
    /// </summary>
    public string? Category { get; init; }

    public long? Skip { get; init; }

    /// <summary>
    /// Page size. When omitted, the server defaults to <c>200</c>.
    /// </summary>
    public long? Count { get; init; }

    /// <summary>
    /// ID of the account the request acts for. Resources named in the path or body (a payment, card, payment method, product and so on) are looked up under this account, and new ones are created under it. For payments, refunds, reversals and voids, use the partner account the payment was made under. A request without this header is rejected with a <c>400</c>.
    /// </summary>
    public required string AccountId { get; init; }
}
