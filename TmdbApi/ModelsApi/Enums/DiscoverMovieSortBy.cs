namespace TmdbApi.Models.Enums;

/// <summary>
/// sort_by for discover/movie (TMDB default: popularity.desc).
/// </summary>
public enum DiscoverMovieSortBy
{
    [Query("original_title.asc")] OriginalTitleAsc,
    [Query("original_title.desc")] OriginalTitleDesc,
    [Query("popularity.asc")] PopularityAsc,
    [Query("popularity.desc")] PopularityDesc,
    [Query("revenue.asc")] RevenueAsc,
    [Query("revenue.desc")] RevenueDesc,
    [Query("primary_release_date.asc")] PrimaryReleaseDateAsc,
    [Query("primary_release_date.desc")] PrimaryReleaseDateDesc,
    [Query("title.asc")] TitleAsc,
    [Query("title.desc")] TitleDesc,
    [Query("vote_average.asc")] VoteAverageAsc,
    [Query("vote_average.desc")] VoteAverageDesc,
    [Query("vote_count.asc")] VoteCountAsc,
    [Query("vote_count.desc")] VoteCountDesc
}
