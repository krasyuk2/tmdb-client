using TmdbApi.Models.Enums;

namespace TmdbApi.Models.Discover;

/// <summary>
/// Filters for <c>GET /3/discover/tv</c>. Properties left null are not sent.
/// </summary>
public class DiscoverTvRequest
{
    [Query("air_date.gte")]
    public DateOnly? AirDateGte { get; set; }

    [Query("air_date.lte")]
    public DateOnly? AirDateLte { get; set; }

    [Query("first_air_date_year")]
    public int? FirstAirDateYear { get; set; }

    [Query("first_air_date.gte")]
    public DateOnly? FirstAirDateGte { get; set; }

    [Query("first_air_date.lte")]
    public DateOnly? FirstAirDateLte { get; set; }

    [Query("include_adult")]
    public bool? IncludeAdult { get; set; }

    [Query("include_null_first_air_dates")]
    public bool? IncludeNullFirstAirDates { get; set; }

    /// <summary>Language. If null, the client options language is used.</summary>
    public string? Language { get; set; }

    [Query("page")]
    public int Page { get; set; } = 1;

    [Query("screened_theatrically")]
    public bool? ScreenedTheatrically { get; set; }

    [Query("sort_by")]
    public DiscoverTvSortBy? SortBy { get; set; }

    /// <summary>Time zone, e.g. America/New_York.</summary>
    [Query("timezone")]
    public string? Timezone { get; set; }

    [Query("vote_average.gte")]
    public double? VoteAverageGte { get; set; }

    [Query("vote_average.lte")]
    public double? VoteAverageLte { get; set; }

    [Query("vote_count.gte")]
    public int? VoteCountGte { get; set; }

    [Query("vote_count.lte")]
    public int? VoteCountLte { get; set; }

    /// <summary>ISO 3166-1 code, e.g. US.</summary>
    [Query("watch_region")]
    public string? WatchRegion { get; set; }

    /// <summary>Company IDs: "," means AND, "|" means OR.</summary>
    [Query("with_companies")]
    public string? WithCompanies { get; set; }

    /// <summary>Genre IDs: "28,12" means AND, "28|12" means OR.</summary>
    [Query("with_genres")]
    public string? WithGenres { get; set; }

    /// <summary>Keyword IDs: "," means AND, "|" means OR.</summary>
    [Query("with_keywords")]
    public string? WithKeywords { get; set; }

    [Query("with_networks")]
    public int? WithNetworks { get; set; }

    /// <summary>ISO 3166-1.</summary>
    [Query("with_origin_country")]
    public string? WithOriginCountry { get; set; }

    /// <summary>ISO 639-1.</summary>
    [Query("with_original_language")]
    public string? WithOriginalLanguage { get; set; }

    [Query("with_runtime.gte")]
    public int? WithRuntimeGte { get; set; }

    [Query("with_runtime.lte")]
    public int? WithRuntimeLte { get; set; }

    /// <summary>Status 0–5: "," means AND, "|" means OR.</summary>
    [Query("with_status")]
    public string? WithStatus { get; set; }

    /// <summary>flatrate, free, ads, rent, buy; use with WatchRegion; "," means AND, "|" means OR.</summary>
    [Query("with_watch_monetization_types")]
    public string? WithWatchMonetizationTypes { get; set; }

    /// <summary>Watch provider IDs, use with WatchRegion: "," means AND, "|" means OR.</summary>
    [Query("with_watch_providers")]
    public string? WithWatchProviders { get; set; }

    [Query("without_companies")]
    public string? WithoutCompanies { get; set; }

    [Query("without_genres")]
    public string? WithoutGenres { get; set; }

    [Query("without_keywords")]
    public string? WithoutKeywords { get; set; }

    [Query("without_watch_providers")]
    public string? WithoutWatchProviders { get; set; }

    /// <summary>Type 0–6: "," means AND, "|" means OR.</summary>
    [Query("with_type")]
    public string? WithType { get; set; }
}
