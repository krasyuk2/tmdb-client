using TmdbApi.Models;
using TmdbApi.Models.Account;
using TmdbApi.Models.Common;
using TmdbApi.Models.Enums;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Account: Details. <c>GET /3/account/{account_id}</c>
    /// </summary>
    /// <param name="accountId">The account_id path parameter.</param>
    /// <param name="sessionId">User session ID (session_id).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<AccountDetails> GetAccountDetailsAsync(
        int accountId,
        string sessionId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Account: Lists. <c>GET /3/account/{account_id}/lists</c>
    /// </summary>
    /// <param name="accountId">The account_id path parameter.</param>
    /// <param name="sessionId">User session ID (session_id).</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<UserListItem>> GetAccountListsAsync(
        int accountId,
        string sessionId,
        int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Account: Favorite Movies. <c>GET /3/account/{account_id}/favorite/movies</c>
    /// </summary>
    /// <param name="accountId">The account_id path parameter.</param>
    /// <param name="sessionId">User session ID (session_id).</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="sortBy">Sort by the date the item was added.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<MovieListItem>> GetAccountFavoriteMoviesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Account: Favorite TV. <c>GET /3/account/{account_id}/favorite/tv</c>
    /// </summary>
    /// <param name="accountId">The account_id path parameter.</param>
    /// <param name="sessionId">User session ID (session_id).</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="sortBy">Sort by the date the item was added.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TvSeriesListItem>> GetAccountFavoriteTvSeriesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Account: Rated Movies. <c>GET /3/account/{account_id}/rated/movies</c>
    /// </summary>
    /// <param name="accountId">The account_id path parameter.</param>
    /// <param name="sessionId">User session ID (session_id).</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="sortBy">Sort by the date the item was added.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<RatedMovieItem>> GetAccountRatedMoviesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Account: Rated TV. <c>GET /3/account/{account_id}/rated/tv</c>
    /// </summary>
    /// <param name="accountId">The account_id path parameter.</param>
    /// <param name="sessionId">User session ID (session_id).</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="sortBy">Sort by the date the item was added.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<RatedTvSeriesItem>> GetAccountRatedTvSeriesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Account: Rated TV Episodes. <c>GET /3/account/{account_id}/rated/tv/episodes</c>
    /// </summary>
    /// <param name="accountId">The account_id path parameter.</param>
    /// <param name="sessionId">User session ID (session_id).</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="sortBy">Sort by the date the item was added.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<RatedTvEpisodeItem>> GetAccountRatedTvEpisodesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Account: Watchlist Movies. <c>GET /3/account/{account_id}/watchlist/movies</c>
    /// </summary>
    /// <param name="accountId">The account_id path parameter.</param>
    /// <param name="sessionId">User session ID (session_id).</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="sortBy">Sort by the date the item was added.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<MovieListItem>> GetAccountWatchlistMoviesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Account: Watchlist TV. <c>GET /3/account/{account_id}/watchlist/tv</c>
    /// </summary>
    /// <param name="accountId">The account_id path parameter.</param>
    /// <param name="sessionId">User session ID (session_id).</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="sortBy">Sort by the date the item was added.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TvSeriesListItem>> GetAccountWatchlistTvSeriesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default);
}
