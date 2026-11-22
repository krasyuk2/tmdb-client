using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.Enums;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<PageResponse<RatedMovieItem>> GetGuestSessionRatedMoviesAsync(
        string guestSessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(guestSessionId);

        var query = new Query()
            .Add("page", page)
            .Add("sort_by", sortBy)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<RatedMovieItem>>($"guest_session/{Uri.EscapeDataString(guestSessionId)}/rated/movies{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<RatedTvSeriesItem>> GetGuestSessionRatedTvSeriesAsync(
        string guestSessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(guestSessionId);

        var query = new Query()
            .Add("page", page)
            .Add("sort_by", sortBy)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<RatedTvSeriesItem>>($"guest_session/{Uri.EscapeDataString(guestSessionId)}/rated/tv{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<RatedTvEpisodeItem>> GetGuestSessionRatedTvEpisodesAsync(
        string guestSessionId,
        int page = 1,
        SortByCreate? sortBy = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(guestSessionId);

        var query = new Query()
            .Add("page", page)
            .Add("sort_by", sortBy)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<RatedTvEpisodeItem>>($"guest_session/{Uri.EscapeDataString(guestSessionId)}/rated/tv/episodes{query}", cancellationToken);
    }
}
