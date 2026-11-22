using TmdbApi.Models.TvEpisodeGroups;
using TmdbApi.Models.TvEpisodes;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// TV Episodes: Details. <c>GET /3/tv/{series_id}/season/{season_number}/episode/{episode_number}</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="episodeNumber">The episode_number path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvEpisodeDetails> GetTvEpisodeDetailsAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Episodes: Images. <c>GET /3/tv/{series_id}/season/{season_number}/episode/{episode_number}/images</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="episodeNumber">The episode_number path parameter.</param>
    /// <param name="includeImageLanguage">Additional image languages, comma-separated, e.g. "en,null".</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvEpisodeImages> GetTvEpisodeImagesAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        string? includeImageLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Episodes: Account States. <c>GET /3/tv/{series_id}/season/{season_number}/episode/{episode_number}/account_states</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="episodeNumber">The episode_number path parameter.</param>
    /// <param name="sessionId">User session ID (session_id).</param>
    /// <param name="guestSessionId">Guest session ID (guest_session_id).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvEpisodeAccountStates> GetTvEpisodeAccountStatesAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        string? sessionId = null,
        string? guestSessionId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Episodes: Credits. <c>GET /3/tv/{series_id}/season/{season_number}/episode/{episode_number}/credits</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="episodeNumber">The episode_number path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvEpisodeCredits> GetTvEpisodeCreditsAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Episodes: External IDs. <c>GET /3/tv/{series_id}/season/{season_number}/episode/{episode_number}/external_ids</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="episodeNumber">The episode_number path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvEpisodeExternalIds> GetTvEpisodeExternalIdsAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Episodes: Translations. <c>GET /3/tv/{series_id}/season/{season_number}/episode/{episode_number}/translations</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="episodeNumber">The episode_number path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvEpisodeTranslations> GetTvEpisodeTranslationsAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Episodes: Videos. <c>GET /3/tv/{series_id}/season/{season_number}/episode/{episode_number}/videos</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="episodeNumber">The episode_number path parameter.</param>
    /// <param name="includeVideoLanguage">Additional video languages, comma-separated.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvEpisodeVideos> GetTvEpisodeVideosAsync(
        int seriesId,
        int seasonNumber,
        int episodeNumber,
        string? includeVideoLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Episodes: Changes. <c>GET /3/tv/episode/{episode_id}/changes</c>
    /// </summary>
    /// <param name="episodeId">The episode_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvEpisodeChanges> GetTvEpisodeChangesAsync(int episodeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Episodes: Details. <c>GET /3/tv/episode_group/{tv_episode_group_id}</c>
    /// </summary>
    /// <param name="tvEpisodeGroupId">The tv_episode_group_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvEpisodeGroupDetails> GetTvEpisodeGroupDetailsAsync(
        string tvEpisodeGroupId,
        CancellationToken cancellationToken = default);
}
