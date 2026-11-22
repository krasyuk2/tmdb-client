namespace TmdbApi.Models.Enums;

/// <summary>
/// sort_by for discover/tv (TMDB default: popularity.desc).
/// </summary>
public enum DiscoverTvSortBy
{
    [Query("first_air_date.asc")] FirstAirDateAsc,
    [Query("first_air_date.desc")] FirstAirDateDesc,
    [Query("name.asc")] NameAsc,
    [Query("name.desc")] NameDesc,
    [Query("original_name.asc")] OriginalNameAsc,
    [Query("original_name.desc")] OriginalNameDesc,
    [Query("popularity.asc")] PopularityAsc,
    [Query("popularity.desc")] PopularityDesc,
    [Query("vote_average.asc")] VoteAverageAsc,
    [Query("vote_average.desc")] VoteAverageDesc,
    [Query("vote_count.asc")] VoteCountAsc,
    [Query("vote_count.desc")] VoteCountDesc
}
