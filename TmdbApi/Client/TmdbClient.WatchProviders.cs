using TmdbApi.Models;
using TmdbApi.Models.WatchProviders;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<WatchProvidersAvailableRegions> GetWatchProviderRegionsAsync(
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<WatchProvidersAvailableRegions>($"watch/providers/regions{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<WatchProvidersMovieList> GetMovieWatchProviderListAsync(
        string? watchRegion = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("watch_region", watchRegion)
            .Add("language", language ?? _options.Language);

        return GetAsync<WatchProvidersMovieList>($"watch/providers/movie{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<WatchProvidersTvList> GetTvWatchProviderListAsync(
        string? watchRegion = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("watch_region", watchRegion)
            .Add("language", language ?? _options.Language);

        return GetAsync<WatchProvidersTvList>($"watch/providers/tv{query}", cancellationToken);
    }
}
