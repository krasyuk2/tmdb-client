using TmdbApi.Models.WatchProviders;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Watch Providers: Available Regions. <c>GET /3/watch/providers/regions</c>
    /// </summary>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<WatchProvidersAvailableRegions> GetWatchProviderRegionsAsync(
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Watch Providers: Movie Providers. <c>GET /3/watch/providers/movie</c>
    /// </summary>
    /// <param name="watchRegion">ISO 3166-1 region code for the provider list.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<WatchProvidersMovieList> GetMovieWatchProviderListAsync(
        string? watchRegion = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Watch Providers: TV Providers. <c>GET /3/watch/providers/tv</c>
    /// </summary>
    /// <param name="watchRegion">ISO 3166-1 region code for the provider list.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<WatchProvidersTvList> GetTvWatchProviderListAsync(
        string? watchRegion = null,
        string? language = null,
        CancellationToken cancellationToken = default);
}
