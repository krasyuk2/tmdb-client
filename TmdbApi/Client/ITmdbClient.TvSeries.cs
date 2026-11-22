using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.TvSeries;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// TV Series: Details. <c>GET /3/tv/{series_id}</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesDetails> GetTvSeriesDetailsAsync(
        int seriesId,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Images. <c>GET /3/tv/{series_id}/images</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="includeImageLanguage">Additional image languages, comma-separated, e.g. "en,null".</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesImages> GetTvSeriesImagesAsync(
        int seriesId,
        string? includeImageLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Account States. <c>GET /3/tv/{series_id}/account_states</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="sessionId">User session ID (session_id).</param>
    /// <param name="guestSessionId">Guest session ID (guest_session_id).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesAccountStates> GetTvSeriesAccountStatesAsync(
        int seriesId,
        string? sessionId = null,
        string? guestSessionId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Changes. <c>GET /3/tv/{series_id}/changes</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="endDate">End of the period.</param>
    /// <param name="startDate">Start of the period (at most 14 days before endDate).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesChanges> GetTvSeriesChangesAsync(
        int seriesId,
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Airing Today. <c>GET /3/tv/airing_today</c>
    /// </summary>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="timezone">Time zone, e.g. America/New_York.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TvSeriesListItem>> GetAiringTodayTvSeriesAsync(
        int page = 1,
        string? timezone = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: On The Air. <c>GET /3/tv/on_the_air</c>
    /// </summary>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="timezone">Time zone, e.g. America/New_York.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TvSeriesListItem>> GetOnTheAirTvSeriesAsync(
        int page = 1,
        string? timezone = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Popular. <c>GET /3/tv/popular</c>
    /// </summary>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TvSeriesListItem>> GetPopularTvSeriesAsync(
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Top Rated. <c>GET /3/tv/top_rated</c>
    /// </summary>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TvSeriesListItem>> GetTopRatedTvSeriesAsync(
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Latest. <c>GET /3/tv/latest</c>
    /// <para>Same response format as the details endpoint.</para>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesDetails> GetLatestTvSeriesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Aggregate Credits. <c>GET /3/tv/{series_id}/aggregate_credits</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesAggregateCredits> GetTvSeriesAggregateCreditsAsync(
        int seriesId,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Alternative Titles. <c>GET /3/tv/{series_id}/alternative_titles</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesAlternativeTitles> GetTvSeriesAlternativeTitlesAsync(
        int seriesId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Content Ratings. <c>GET /3/tv/{series_id}/content_ratings</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesContentRatings> GetTvSeriesContentRatingsAsync(
        int seriesId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Credits. <c>GET /3/tv/{series_id}/credits</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesCredits> GetTvSeriesCreditsAsync(
        int seriesId,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Episode Groups. <c>GET /3/tv/{series_id}/episode_groups</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesEpisodeGroups> GetTvSeriesEpisodeGroupsAsync(
        int seriesId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: External IDs. <c>GET /3/tv/{series_id}/external_ids</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesExternalIds> GetTvSeriesExternalIdsAsync(
        int seriesId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Keywords. <c>GET /3/tv/{series_id}/keywords</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesKeywords> GetTvSeriesKeywordsAsync(int seriesId, CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Recommendations. <c>GET /3/tv/{series_id}/recommendations</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TrendingTvSeriesItem>> GetTvSeriesRecommendationsAsync(
        int seriesId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Reviews. <c>GET /3/tv/{series_id}/reviews</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<Review>> GetTvSeriesReviewsAsync(
        int seriesId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Screened Theatrically. <c>GET /3/tv/{series_id}/screened_theatrically</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesScreenedTheatrically> GetTvSeriesScreenedTheatricallyAsync(
        int seriesId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Similar. <c>GET /3/tv/{series_id}/similar</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TvSeriesListItem>> GetTvSeriesSimilarAsync(
        int seriesId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Translations. <c>GET /3/tv/{series_id}/translations</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesTranslations> GetTvSeriesTranslationsAsync(
        int seriesId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Videos. <c>GET /3/tv/{series_id}/videos</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="includeVideoLanguage">Additional video languages, comma-separated.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesVideos> GetTvSeriesVideosAsync(
        int seriesId,
        string? includeVideoLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// TV Series: Watch Providers. <c>GET /3/tv/{series_id}/watch/providers</c>
    /// </summary>
    /// <param name="seriesId">The series_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<TvSeriesWatchProviders> GetTvSeriesWatchProvidersAsync(
        int seriesId,
        CancellationToken cancellationToken = default);
}
