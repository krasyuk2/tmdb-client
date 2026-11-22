using TmdbApi.Models.TvSeasons;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// TV Seasons: Details. <c>GET /3/tv/{series_id}/season/{season_number}</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeasonDetails> GetTvSeasonDetailsAsync(
        int seriesId,
        int seasonNumber,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Seasons: Images. <c>GET /3/tv/{series_id}/season/{season_number}/images</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="includeImageLanguage">Additional image languages, comma-separated, e.g. "en,null".</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeasonImages> GetTvSeasonImagesAsync(
        int seriesId,
        int seasonNumber,
        string? includeImageLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Seasons: Account States. <c>GET /3/tv/{series_id}/season/{season_number}/account_states</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="sessionId">User session ID (session_id).</param>
    /// <param name="guestSessionId">Guest session ID (guest_session_id).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeasonAccountStates> GetTvSeasonAccountStatesAsync(
        int seriesId,
        int seasonNumber,
        string? sessionId = null,
        string? guestSessionId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Seasons: Aggregate Credits. <c>GET /3/tv/{series_id}/season/{season_number}/aggregate_credits</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeasonAggregateCredits> GetTvSeasonAggregateCreditsAsync(
        int seriesId,
        int seasonNumber,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Seasons: Changes. <c>GET /3/tv/season/{season_id}/changes</c>
    /// </summary>
    /// <param name="seasonId">The season_id path parameter.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="endDate">End of the period.</param>
    /// <param name="startDate">Start of the period (at most 14 days before endDate).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeasonChanges> GetTvSeasonChangesAsync(
        int seasonId,
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Seasons: Credits. <c>GET /3/tv/{series_id}/season/{season_number}/credits</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeasonCredits> GetTvSeasonCreditsAsync(
        int seriesId,
        int seasonNumber,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Seasons: External IDs. <c>GET /3/tv/{series_id}/season/{season_number}/external_ids</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeasonExternalIds> GetTvSeasonExternalIdsAsync(
        int seriesId,
        int seasonNumber,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Seasons: Translations. <c>GET /3/tv/{series_id}/season/{season_number}/translations</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeasonTranslations> GetTvSeasonTranslationsAsync(
        int seriesId,
        int seasonNumber,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Seasons: Videos. <c>GET /3/tv/{series_id}/season/{season_number}/videos</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="includeVideoLanguage">Additional video languages, comma-separated.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeasonVideos> GetTvSeasonVideosAsync(
        int seriesId,
        int seasonNumber,
        string? includeVideoLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Seasons: Watch Providers. <c>GET /3/tv/{series_id}/season/{season_number}/watch/providers</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="seasonNumber">The season_number path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeasonWatchProviders> GetTvSeasonWatchProvidersAsync(
        int seriesId,
        int seasonNumber,
        string? language = null,
        CancellationToken cancellationToken = default);
}
