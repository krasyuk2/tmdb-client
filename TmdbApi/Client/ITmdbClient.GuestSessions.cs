using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.Enums;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Guest Sessions: Rated Movies. <c>GET /3/guest_session/{guest_session_id}/rated/movies</c>
    /// </summary>
    /// <param name="guestSessionId">Guest session ID (guest_session_id).</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="sortBy">Sort by the date the item was added.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<RatedMovieItem>> GetGuestSessionRatedMoviesAsync(
        string guestSessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Guest Sessions: Rated TV. <c>GET /3/guest_session/{guest_session_id}/rated/tv</c>
    /// </summary>
    /// <param name="guestSessionId">Guest session ID (guest_session_id).</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="sortBy">Sort by the date the item was added.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<RatedTvSeriesItem>> GetGuestSessionRatedTvSeriesAsync(
        string guestSessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Guest Sessions: Rated TV Episodes. <c>GET /3/guest_session/{guest_session_id}/rated/tv/episodes</c>
    /// </summary>
    /// <param name="guestSessionId">Guest session ID (guest_session_id).</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="sortBy">Sort by the date the item was added.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<RatedTvEpisodeItem>> GetGuestSessionRatedTvEpisodesAsync(
        string guestSessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default);
}
