using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.Movies;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Movies: Details. <c>GET /3/movie/{movie_id}</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<MovieDetails> GetMovieDetailsAsync(
        int movieId,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Images. <c>GET /3/movie/{movie_id}/images</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="includeImageLanguage">Additional image languages, comma-separated, e.g. "en,null".</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<MovieImages> GetMovieImagesAsync(
        int movieId,
        string? includeImageLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Account States. <c>GET /3/movie/{movie_id}/account_states</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="sessionId">User session ID (session_id).</param>
    /// <param name="guestSessionId">Guest session ID (guest_session_id).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<MovieAccountStates> GetMovieAccountStatesAsync(
        int movieId,
        string? sessionId = null,
        string? guestSessionId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Alternative Titles. <c>GET /3/movie/{movie_id}/alternative_titles</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="country">ISO 3166-1 country code to return only that country's titles.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<MovieAlternativeTitles> GetMovieAlternativeTitlesAsync(
        int movieId,
        string? country = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Changes. <c>GET /3/movie/{movie_id}/changes</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="endDate">End of the period.</param>
    /// <param name="startDate">Start of the period (at most 14 days before endDate).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<MovieChanges> GetMovieChangesAsync(
        int movieId,
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Credits. <c>GET /3/movie/{movie_id}/credits</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<MovieCredits> GetMovieCreditsAsync(
        int movieId,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: External IDs. <c>GET /3/movie/{movie_id}/external_ids</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<MovieExternalIds> GetMovieExternalIdsAsync(int movieId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Keywords. <c>GET /3/movie/{movie_id}/keywords</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<MovieKeywords> GetMovieKeywordsAsync(int movieId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Lists. <c>GET /3/movie/{movie_id}/lists</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<UserListItem>> GetMovieListsAsync(
        int movieId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Recommendations. <c>GET /3/movie/{movie_id}/recommendations</c>
    /// <para>The TMDB docs show an empty example; the actual response matches tv/recommendations, but with movies.</para>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TrendingMovieItem>> GetMovieRecommendationsAsync(
        int movieId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Release Dates. <c>GET /3/movie/{movie_id}/release_dates</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<MovieReleaseDates> GetMovieReleaseDatesAsync(int movieId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Reviews. <c>GET /3/movie/{movie_id}/reviews</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<Review>> GetMovieReviewsAsync(
        int movieId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Similar. <c>GET /3/movie/{movie_id}/similar</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<MovieListItem>> GetMovieSimilarAsync(
        int movieId,
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Translations. <c>GET /3/movie/{movie_id}/translations</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<MovieTranslations> GetMovieTranslationsAsync(int movieId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Videos. <c>GET /3/movie/{movie_id}/videos</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<MovieVideos> GetMovieVideosAsync(
        int movieId,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Watch Providers. <c>GET /3/movie/{movie_id}/watch/providers</c>
    /// </summary>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<MovieWatchProviders> GetMovieWatchProvidersAsync(
        int movieId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Popular. <c>GET /3/movie/popular</c>
    /// </summary>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="region">ISO 3166-1 region code (e.g. US).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<MovieListItem>> GetPopularMoviesAsync(
        int page = 1,
        string? region = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Top Rated. <c>GET /3/movie/top_rated</c>
    /// </summary>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="region">ISO 3166-1 region code (e.g. US).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<MovieListItem>> GetTopRatedMoviesAsync(
        int page = 1,
        string? region = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Upcoming. <c>GET /3/movie/upcoming</c>
    /// </summary>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="region">ISO 3166-1 region code (e.g. US).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<DatedPageResponse<MovieListItem>> GetUpcomingMoviesAsync(
        int page = 1,
        string? region = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Now Playing. <c>GET /3/movie/now_playing</c>
    /// </summary>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="region">ISO 3166-1 region code (e.g. US).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<DatedPageResponse<MovieListItem>> GetNowPlayingMoviesAsync(
        int page = 1,
        string? region = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Movies: Latest. <c>GET /3/movie/latest</c>
    /// <para>Same response format as the details endpoint.</para>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<MovieDetails> GetLatestMovieAsync(CancellationToken cancellationToken = default);
}
