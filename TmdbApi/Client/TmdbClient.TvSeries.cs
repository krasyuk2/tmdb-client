using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.TvSeries;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<TvSeriesDetails> GetTvSeriesDetailsAsync(
        int seriesId,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<TvSeriesDetails>($"tv/{seriesId}{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesImages> GetTvSeriesImagesAsync(
        int seriesId,
        string? includeImageLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("include_image_language", includeImageLanguage)
            .Add("language", language);

        return GetAsync<TvSeriesImages>($"tv/{seriesId}/images{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesAccountStates> GetTvSeriesAccountStatesAsync(
        int seriesId,
        string? sessionId = null,
        string? guestSessionId = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("session_id", sessionId)
            .Add("guest_session_id", guestSessionId);

        return GetAsync<TvSeriesAccountStates>($"tv/{seriesId}/account_states{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesChanges> GetTvSeriesChangesAsync(
        int seriesId,
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("end_date", endDate)
            .Add("start_date", startDate);

        return GetAsync<TvSeriesChanges>($"tv/{seriesId}/changes{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TvSeriesListItem>> GetAiringTodayTvSeriesAsync(
        int page = 1,
        string? timezone = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("timezone", timezone)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<TvSeriesListItem>>($"tv/airing_today{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TvSeriesListItem>> GetOnTheAirTvSeriesAsync(
        int page = 1,
        string? timezone = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("timezone", timezone)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<TvSeriesListItem>>($"tv/on_the_air{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TvSeriesListItem>> GetPopularTvSeriesAsync(
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<TvSeriesListItem>>($"tv/popular{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TvSeriesListItem>> GetTopRatedTvSeriesAsync(
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<TvSeriesListItem>>($"tv/top_rated{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesDetails> GetLatestTvSeriesAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync<TvSeriesDetails>("tv/latest", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesAggregateCredits> GetTvSeriesAggregateCreditsAsync(
        int seriesId,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<TvSeriesAggregateCredits>($"tv/{seriesId}/aggregate_credits{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesAlternativeTitles> GetTvSeriesAlternativeTitlesAsync(
        int seriesId,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<TvSeriesAlternativeTitles>($"tv/{seriesId}/alternative_titles", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesContentRatings> GetTvSeriesContentRatingsAsync(
        int seriesId,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<TvSeriesContentRatings>($"tv/{seriesId}/content_ratings", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesCredits> GetTvSeriesCreditsAsync(
        int seriesId,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<TvSeriesCredits>($"tv/{seriesId}/credits{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesEpisodeGroups> GetTvSeriesEpisodeGroupsAsync(
        int seriesId,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<TvSeriesEpisodeGroups>($"tv/{seriesId}/episode_groups", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesExternalIds> GetTvSeriesExternalIdsAsync(
        int seriesId,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<TvSeriesExternalIds>($"tv/{seriesId}/external_ids", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesKeywords> GetTvSeriesKeywordsAsync(int seriesId, CancellationToken cancellationToken = default)
    {
        return GetAsync<TvSeriesKeywords>($"tv/{seriesId}/keywords", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TrendingTvSeriesItem>> GetTvSeriesRecommendationsAsync(
        int seriesId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<TrendingTvSeriesItem>>($"tv/{seriesId}/recommendations{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<Review>> GetTvSeriesReviewsAsync(
        int seriesId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<Review>>($"tv/{seriesId}/reviews{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesScreenedTheatrically> GetTvSeriesScreenedTheatricallyAsync(
        int seriesId,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<TvSeriesScreenedTheatrically>($"tv/{seriesId}/screened_theatrically", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TvSeriesListItem>> GetTvSeriesSimilarAsync(
        int seriesId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<TvSeriesListItem>>($"tv/{seriesId}/similar{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesTranslations> GetTvSeriesTranslationsAsync(
        int seriesId,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<TvSeriesTranslations>($"tv/{seriesId}/translations", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesVideos> GetTvSeriesVideosAsync(
        int seriesId,
        string? includeVideoLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("include_video_language", includeVideoLanguage)
            .Add("language", language ?? _options.Language);

        return GetAsync<TvSeriesVideos>($"tv/{seriesId}/videos{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeriesWatchProviders> GetTvSeriesWatchProvidersAsync(
        int seriesId,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<TvSeriesWatchProviders>($"tv/{seriesId}/watch/providers", cancellationToken);
    }
}
