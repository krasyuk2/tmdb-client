using TmdbApi.Models;
using TmdbApi.Models.TvEpisodeGroups;
using TmdbApi.Models.TvEpisodes;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<TvEpisodeDetails> GetTvEpisodeDetailsAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<TvEpisodeDetails>($"tv/{seriesId}/season/{seasonNumber}/episode/{episodeNumber}{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvEpisodeImages> GetTvEpisodeImagesAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        string? includeImageLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("include_image_language", includeImageLanguage)
            .Add("language", language);

        return GetAsync<TvEpisodeImages>($"tv/{seriesId}/season/{seasonNumber}/episode/{episodeNumber}/images{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvEpisodeAccountStates> GetTvEpisodeAccountStatesAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        string? sessionId = null,
        string? guestSessionId = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("session_id", sessionId)
            .Add("guest_session_id", guestSessionId);

        return GetAsync<TvEpisodeAccountStates>($"tv/{seriesId}/season/{seasonNumber}/episode/{episodeNumber}/account_states{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvEpisodeCredits> GetTvEpisodeCreditsAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<TvEpisodeCredits>($"tv/{seriesId}/season/{seasonNumber}/episode/{episodeNumber}/credits{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvEpisodeExternalIds> GetTvEpisodeExternalIdsAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<TvEpisodeExternalIds>($"tv/{seriesId}/season/{seasonNumber}/episode/{episodeNumber}/external_ids", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvEpisodeTranslations> GetTvEpisodeTranslationsAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<TvEpisodeTranslations>($"tv/{seriesId}/season/{seasonNumber}/episode/{episodeNumber}/translations", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvEpisodeVideos> GetTvEpisodeVideosAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        string? includeVideoLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("include_video_language", includeVideoLanguage)
            .Add("language", language ?? _options.Language);

        return GetAsync<TvEpisodeVideos>($"tv/{seriesId}/season/{seasonNumber}/episode/{episodeNumber}/videos{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvEpisodeChanges> GetTvEpisodeChangesAsync(int episodeId, CancellationToken cancellationToken = default)
    {
        return GetAsync<TvEpisodeChanges>($"tv/episode/{episodeId}/changes", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TvEpisodeGroupDetails> GetTvEpisodeGroupDetailsAsync(
        string tvEpisodeGroupId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tvEpisodeGroupId);

        return GetAsync<TvEpisodeGroupDetails>($"tv/episode_group/{Uri.EscapeDataString(tvEpisodeGroupId)}", cancellationToken);
    }
}
