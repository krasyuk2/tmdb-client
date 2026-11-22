using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.Enums;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Trending: All. <c>GET /3/trending/all/{time_window}</c>
    /// </summary>
    /// <param name="timeWindow">Time window: day or week.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<MediaListItem>> GetTrendingAllAsync(
        TimeWindow timeWindow = TimeWindow.Day,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Trending: Movies. <c>GET /3/trending/movie/{time_window}</c>
    /// </summary>
    /// <param name="timeWindow">Time window: day or week.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TrendingMovieItem>> GetTrendingMoviesAsync(
        TimeWindow timeWindow = TimeWindow.Day,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Trending: TV. <c>GET /3/trending/tv/{time_window}</c>
    /// </summary>
    /// <param name="timeWindow">Time window: day or week.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TrendingTvSeriesItem>> GetTrendingTvSeriesAsync(
        TimeWindow timeWindow = TimeWindow.Day,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Trending: People. <c>GET /3/trending/person/{time_window}</c>
    /// </summary>
    /// <param name="timeWindow">Time window: day or week.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TrendingPersonItem>> GetTrendingPeopleAsync(
        TimeWindow timeWindow = TimeWindow.Day,
        string? language = null,
        CancellationToken cancellationToken = default);
}
