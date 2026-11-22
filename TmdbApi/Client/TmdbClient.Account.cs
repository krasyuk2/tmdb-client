using TmdbApi.Models;
using TmdbApi.Models.Account;
using TmdbApi.Models.Common;
using TmdbApi.Models.Enums;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<AccountDetails> GetAccountDetailsAsync(
        int accountId,
        string sessionId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);

        var query = new Query()
            .Add("session_id", sessionId);

        return GetAsync<AccountDetails>($"account/{accountId}{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<UserListItem>> GetAccountListsAsync(
        int accountId,
        string sessionId,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);

        var query = new Query()
            .Add("session_id", sessionId)
            .Add("page", page);

        return GetAsync<PageResponse<UserListItem>>($"account/{accountId}/lists{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<MovieListItem>> GetAccountFavoriteMoviesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);

        var query = new Query()
            .Add("session_id", sessionId)
            .Add("page", page)
            .Add("sort_by", sortBy)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<MovieListItem>>($"account/{accountId}/favorite/movies{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TvSeriesListItem>> GetAccountFavoriteTvSeriesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);

        var query = new Query()
            .Add("session_id", sessionId)
            .Add("page", page)
            .Add("sort_by", sortBy)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<TvSeriesListItem>>($"account/{accountId}/favorite/tv{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<RatedMovieItem>> GetAccountRatedMoviesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);

        var query = new Query()
            .Add("session_id", sessionId)
            .Add("page", page)
            .Add("sort_by", sortBy)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<RatedMovieItem>>($"account/{accountId}/rated/movies{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<RatedTvSeriesItem>> GetAccountRatedTvSeriesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);

        var query = new Query()
            .Add("session_id", sessionId)
            .Add("page", page)
            .Add("sort_by", sortBy)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<RatedTvSeriesItem>>($"account/{accountId}/rated/tv{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<RatedTvEpisodeItem>> GetAccountRatedTvEpisodesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);

        var query = new Query()
            .Add("session_id", sessionId)
            .Add("page", page)
            .Add("sort_by", sortBy)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<RatedTvEpisodeItem>>($"account/{accountId}/rated/tv/episodes{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<MovieListItem>> GetAccountWatchlistMoviesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);

        var query = new Query()
            .Add("session_id", sessionId)
            .Add("page", page)
            .Add("sort_by", sortBy)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<MovieListItem>>($"account/{accountId}/watchlist/movies{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TvSeriesListItem>> GetAccountWatchlistTvSeriesAsync(
        int accountId,
        string sessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);

        var query = new Query()
            .Add("session_id", sessionId)
            .Add("page", page)
            .Add("sort_by", sortBy)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<TvSeriesListItem>>($"account/{accountId}/watchlist/tv{query}", cancellationToken);
    }
}
