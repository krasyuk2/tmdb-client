using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.Movies;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<MovieDetails> GetMovieDetailsAsync(
        int movieId,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<MovieDetails>($"movie/{movieId}{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MovieImages> GetMovieImagesAsync(
        int movieId,
        string? includeImageLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("include_image_language", includeImageLanguage)
            .Add("language", language);

        return GetAsync<MovieImages>($"movie/{movieId}/images{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MovieAccountStates> GetMovieAccountStatesAsync(
        int movieId,
        string? sessionId = null,
        string? guestSessionId = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("session_id", sessionId)
            .Add("guest_session_id", guestSessionId);

        return GetAsync<MovieAccountStates>($"movie/{movieId}/account_states{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MovieAlternativeTitles> GetMovieAlternativeTitlesAsync(
        int movieId,
        string? country = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("country", country);

        return GetAsync<MovieAlternativeTitles>($"movie/{movieId}/alternative_titles{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MovieChanges> GetMovieChangesAsync(
        int movieId,
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("end_date", endDate)
            .Add("start_date", startDate);

        return GetAsync<MovieChanges>($"movie/{movieId}/changes{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MovieCredits> GetMovieCreditsAsync(
        int movieId,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<MovieCredits>($"movie/{movieId}/credits{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MovieExternalIds> GetMovieExternalIdsAsync(int movieId, CancellationToken cancellationToken = default)
    {
        return GetAsync<MovieExternalIds>($"movie/{movieId}/external_ids", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MovieKeywords> GetMovieKeywordsAsync(int movieId, CancellationToken cancellationToken = default)
    {
        return GetAsync<MovieKeywords>($"movie/{movieId}/keywords", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<UserListItem>> GetMovieListsAsync(
        int movieId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<UserListItem>>($"movie/{movieId}/lists{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TrendingMovieItem>> GetMovieRecommendationsAsync(
        int movieId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<TrendingMovieItem>>($"movie/{movieId}/recommendations{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MovieReleaseDates> GetMovieReleaseDatesAsync(int movieId, CancellationToken cancellationToken = default)
    {
        return GetAsync<MovieReleaseDates>($"movie/{movieId}/release_dates", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<Review>> GetMovieReviewsAsync(
        int movieId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<Review>>($"movie/{movieId}/reviews{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<MovieListItem>> GetMovieSimilarAsync(
        int movieId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<MovieListItem>>($"movie/{movieId}/similar{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MovieTranslations> GetMovieTranslationsAsync(int movieId, CancellationToken cancellationToken = default)
    {
        return GetAsync<MovieTranslations>($"movie/{movieId}/translations", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MovieVideos> GetMovieVideosAsync(
        int movieId,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<MovieVideos>($"movie/{movieId}/videos{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MovieWatchProviders> GetMovieWatchProvidersAsync(
        int movieId,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<MovieWatchProviders>($"movie/{movieId}/watch/providers", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<MovieListItem>> GetPopularMoviesAsync(
        int page = 1,
        string? region = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("region", region)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<MovieListItem>>($"movie/popular{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<MovieListItem>> GetTopRatedMoviesAsync(
        int page = 1,
        string? region = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("region", region)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<MovieListItem>>($"movie/top_rated{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DatedPageResponse<MovieListItem>> GetUpcomingMoviesAsync(
        int page = 1,
        string? region = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("region", region)
            .Add("language", language ?? _options.Language);

        return GetAsync<DatedPageResponse<MovieListItem>>($"movie/upcoming{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DatedPageResponse<MovieListItem>> GetNowPlayingMoviesAsync(
        int page = 1,
        string? region = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("region", region)
            .Add("language", language ?? _options.Language);

        return GetAsync<DatedPageResponse<MovieListItem>>($"movie/now_playing{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MovieDetails> GetLatestMovieAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync<MovieDetails>("movie/latest", cancellationToken);
    }
}
