namespace TremvikPaymentsApi.Requests.AugmentedAddress;

/// <summary>
/// The inputs of the GetAugmentationAddress operation.
/// </summary>
public sealed record GetAugmentationAddressRequest
{
    /// <summary>
    /// Partial or complete address to search.
    /// </summary>
    public required string Search { get; init; }

    /// <summary>
    /// Maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Limits results to a list of given cities.
    /// </summary>
    public string? IncludeCities { get; init; }

    /// <summary>
    /// Limits results to a list of given states.
    /// </summary>
    public string? IncludeStates { get; init; }

    /// <summary>
    /// Limits results to a list of given zipcodes.
    /// </summary>
    public string? IncludeZipcodes { get; init; }

    /// <summary>
    /// Exclude list of states from results. No <c>include</c> pararmeters may be used with this parameter.
    /// </summary>
    public string? ExcludeStates { get; init; }

    /// <summary>
    /// Display results with the listed cities at the top.
    /// </summary>
    public string? PreferCities { get; init; }

    /// <summary>
    /// Display results with the listed states at the top.
    /// </summary>
    public string? PreferStates { get; init; }

    /// <summary>
    /// Display results with the listed zipcodes at the top.
    /// </summary>
    public string? PreferZipcodes { get; init; }

    /// <summary>
    /// Specifies the percentage of address suggestions that should be preferred and will appear at the top of the results.
    /// </summary>
    public int? PreferRatio { get; init; }

    /// <summary>
    /// If omitted or set to <c>city</c>, it uses the sender's IP address to determine location, then automatically adds the city and state
    ///   to the preferCities value. This parameter takes precedence over other <c>include</c> or <c>exclude</c> parameters meaning that if it is
    ///   not set to <c>none</c>, you may see addresses from areas you do not wish to see.
    /// </summary>
    public string? PreferGeolocation { get; init; }

    /// <summary>
    /// Useful for narrowing results with <c>addressLine2</c> suggestions such as <c>Apt</c> (denotes an apartment building with multiple residences).
    /// </summary>
    public string? Selected { get; init; }

    /// <summary>
    /// Include results from alternate data sources. Allowed values are <c>all</c> (non-postal addresses), or <c>postal</c> (postal addresses only).
    /// </summary>
    public string? Source { get; init; }
}
