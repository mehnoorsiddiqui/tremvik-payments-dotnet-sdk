using System.ComponentModel.DataAnnotations;

namespace TremvikPaymentsApi.Requests.Images;

/// <summary>
/// The inputs of the GetPublicImage operation.
/// </summary>
public sealed record GetPublicImageRequest
{
    [RegularExpression("[A-Za-z0-9_-]{21}")]
    public required string PublicId { get; init; }

    /// <summary>
    /// Optional parameter to request a resized version of the image (WxH).
    /// <para>
    /// If either dimension is 0, the image will be scaled proportionally based on
    /// the non-zero dimension. Dimensions are capped at 2048 pixels. A default size
    /// of 400x400 will be used if this parameter is omitted.
    /// </para>
    /// </summary>
    public string Size { get; init; } = "400x400";

    public string? IfNoneMatch { get; init; }
}
