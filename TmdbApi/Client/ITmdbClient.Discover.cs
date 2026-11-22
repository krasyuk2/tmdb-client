using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.Discover;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Discover: Movie. <c>GET /3/discover/movie</c>
    /// </summary>
    /// <param name="request">Filters. If null, no filters are applied.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<MovieListItem>> DiscoverMoviesAsync(
        DiscoverMovieRequest? request = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Discover: TV. <c>GET /3/discover/tv</c>
    /// </summary>
    /// <param name="request">Filters. If null, no filters are applied.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TvSeriesListItem>> DiscoverTvSeriesAsync(
        DiscoverTvRequest? request = null,
        CancellationToken cancellationToken = default);
}
