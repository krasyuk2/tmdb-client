using TmdbApi.Models.Enums;

namespace TmdbApi.Models.Discover;

/// <summary>
/// Filters for <c>GET /3/discover/movie</c>. Properties left null are not sent.
/// </summary>
public class DiscoverMovieRequest
{
    /// <summary>Use with CertificationCountry.</summary>
    [Query("certification")]
    public string? Certification { get; set; }

    /// <summary>Use with CertificationCountry.</summary>
    [Query("certification.gte")]
    public string? CertificationGte { get; set; }

    /// <summary>Use with CertificationCountry.</summary>
    [Query("certification.lte")]
    public string? CertificationLte { get; set; }

    /// <summary>Country for the certification filters (ISO 3166-1).</summary>
    [Query("certification_country")]
    public string? CertificationCountry { get; set; }

    [Query("include_adult")]
    public bool? IncludeAdult { get; set; }

    [Query("include_video")]
    public bool? IncludeVideo { get; set; }

    /// <summary>Language. If null, the client options language is used.</summary>
    public string? Language { get; set; }

    [Query("page")]
    public int Page { get; set; } = 1;

    [Query("primary_release_year")]
    public int? PrimaryReleaseYear { get; set; }

    [Query("primary_release_date.gte")]
    public DateOnly? PrimaryReleaseDateGte { get; set; }

    [Query("primary_release_date.lte")]
    public DateOnly? PrimaryReleaseDateLte { get; set; }

    /// <summary>ISO 3166-1 code, e.g. US.</summary>
    [Query("region")]
    public string? Region { get; set; }

    [Query("release_date.gte")]
    public DateOnly? ReleaseDateGte { get; set; }

    [Query("release_date.lte")]
    public DateOnly? ReleaseDateLte { get; set; }

    [Query("sort_by")]
    public DiscoverMovieSortBy? SortBy { get; set; }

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

    /// <summary>Cast person IDs: "1,2" means AND, "1|2" means OR.</summary>
    [Query("with_cast")]
    public string? WithCast { get; set; }

    /// <summary>Company IDs: "," means AND, "|" means OR.</summary>
    [Query("with_companies")]
    public string? WithCompanies { get; set; }

    /// <summary>Crew person IDs: "1,2" means AND, "1|2" means OR.</summary>
    [Query("with_crew")]
    public string? WithCrew { get; set; }

    /// <summary>Genre IDs: "28,12" means AND, "28|12" means OR.</summary>
    [Query("with_genres")]
    public string? WithGenres { get; set; }

    /// <summary>Keyword IDs: "," means AND, "|" means OR.</summary>
    [Query("with_keywords")]
    public string? WithKeywords { get; set; }

    /// <summary>ISO 3166-1.</summary>
    [Query("with_origin_country")]
    public string? WithOriginCountry { get; set; }

    /// <summary>ISO 639-1.</summary>
    [Query("with_original_language")]
    public string? WithOriginalLanguage { get; set; }

    /// <summary>Person IDs: "1,2" means AND, "1|2" means OR.</summary>
    [Query("with_people")]
    public string? WithPeople { get; set; }

    /// <summary>Release types 1–6: "," means AND, "|" means OR; use with Region.</summary>
    [Query("with_release_type")]
    public string? WithReleaseType { get; set; }

    [Query("with_runtime.gte")]
    public int? WithRuntimeGte { get; set; }

    [Query("with_runtime.lte")]
    public int? WithRuntimeLte { get; set; }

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

    [Query("year")]
    public int? Year { get; set; }
}
