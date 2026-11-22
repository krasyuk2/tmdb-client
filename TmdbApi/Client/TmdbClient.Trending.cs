using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.Enums;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<PageResponse<MediaListItem>> GetTrendingAllAsync(
        TimeWindow timeWindow = TimeWindow.Day,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<MediaListItem>>($"trending/all/{timeWindow.ToQueryValue()}{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TrendingMovieItem>> GetTrendingMoviesAsync(
        TimeWindow timeWindow = TimeWindow.Day,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<TrendingMovieItem>>($"trending/movie/{timeWindow.ToQueryValue()}{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TrendingTvSeriesItem>> GetTrendingTvSeriesAsync(
        TimeWindow timeWindow = TimeWindow.Day,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<TrendingTvSeriesItem>>($"trending/tv/{timeWindow.ToQueryValue()}{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TrendingPersonItem>> GetTrendingPeopleAsync(
        TimeWindow timeWindow = TimeWindow.Day,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<TrendingPersonItem>>($"trending/person/{timeWindow.ToQueryValue()}{query}", cancellationToken);
    }
}
