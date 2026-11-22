using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.Discover;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<PageResponse<MovieListItem>> DiscoverMoviesAsync(
        DiscoverMovieRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        request ??= new();
        var query = new Query()
            .Add("language", request.Language ?? _options.Language)
            .AddObject(request);

        return GetAsync<PageResponse<MovieListItem>>($"discover/movie{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TvSeriesListItem>> DiscoverTvSeriesAsync(
        DiscoverTvRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        request ??= new();
        var query = new Query()
            .Add("language", request.Language ?? _options.Language)
            .AddObject(request);

        return GetAsync<PageResponse<TvSeriesListItem>>($"discover/tv{query}", cancellationToken);
    }
}
