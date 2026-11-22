using TmdbApi.Models.MovieLists;

namespace TmdbApi.Models;

/// <summary>
/// Paged response with a date range (movie/now_playing, movie/upcoming).
/// </summary>
public class DatedPageResponse<TResult> : PageResponse<TResult>
{
    public DateRange? Dates { get; set; }
}
