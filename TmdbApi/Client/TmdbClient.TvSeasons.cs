using TmdbApi.Models;
using TmdbApi.Models.TvSeasons;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<TvSeasonDetails> GetTvSeasonDetailsAsync(
        int seriesId,
        int seasonNumber,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<TvSeasonDetails>($"tv/{seriesId}/season/{seasonNumber}{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeasonImages> GetTvSeasonImagesAsync(
        int seriesId,
        int seasonNumber,
        string? includeImageLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("include_image_language", includeImageLanguage)
            .Add("language", language);

        return GetAsync<TvSeasonImages>($"tv/{seriesId}/season/{seasonNumber}/images{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeasonAccountStates> GetTvSeasonAccountStatesAsync(
        int seriesId,
        int seasonNumber,
        string? sessionId = null,
        string? guestSessionId = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("session_id", sessionId)
            .Add("guest_session_id", guestSessionId);

        return GetAsync<TvSeasonAccountStates>($"tv/{seriesId}/season/{seasonNumber}/account_states{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeasonAggregateCredits> GetTvSeasonAggregateCreditsAsync(
        int seriesId,
        int seasonNumber,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<TvSeasonAggregateCredits>($"tv/{seriesId}/season/{seasonNumber}/aggregate_credits{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeasonChanges> GetTvSeasonChangesAsync(
        int seasonId,
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("end_date", endDate)
            .Add("start_date", startDate);

        return GetAsync<TvSeasonChanges>($"tv/season/{seasonId}/changes{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeasonCredits> GetTvSeasonCreditsAsync(
        int seriesId,
        int seasonNumber,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<TvSeasonCredits>($"tv/{seriesId}/season/{seasonNumber}/credits{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeasonExternalIds> GetTvSeasonExternalIdsAsync(
        int seriesId,
        int seasonNumber,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<TvSeasonExternalIds>($"tv/{seriesId}/season/{seasonNumber}/external_ids", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeasonTranslations> GetTvSeasonTranslationsAsync(
        int seriesId,
        int seasonNumber,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<TvSeasonTranslations>($"tv/{seriesId}/season/{seasonNumber}/translations", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeasonVideos> GetTvSeasonVideosAsync(
        int seriesId,
        int seasonNumber,
        string? includeVideoLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("include_video_language", includeVideoLanguage)
            .Add("language", language ?? _options.Language);

        return GetAsync<TvSeasonVideos>($"tv/{seriesId}/season/{seasonNumber}/videos{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvSeasonWatchProviders> GetTvSeasonWatchProvidersAsync(
        int seriesId,
        int seasonNumber,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<TvSeasonWatchProviders>($"tv/{seriesId}/season/{seasonNumber}/watch/providers{query}", cancellationToken);
    }
}
