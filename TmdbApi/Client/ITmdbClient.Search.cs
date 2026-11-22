using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.Search;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Search: Movie. <c>GET /3/search/movie</c>
    /// </summary>
    /// <param name="searchQuery">Search text.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="includeAdult">Include adult content.</param>
    /// <param name="primaryReleaseYear">Primary release year.</param>
    /// <param name="region">ISO 3166-1 region code (e.g. US).</param>
    /// <param name="year">Year (any release).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<MovieListItem>> SearchMoviesAsync(
        string searchQuery,
        int page = 1,
        bool includeAdult = false,
        int? primaryReleaseYear = null,
        string? region = null,
        int? year = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Search: TV. <c>GET /3/search/tv</c>
    /// </summary>
    /// <param name="searchQuery">Search text.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="firstAirDateYear">Year the first episode aired.</param>
    /// <param name="includeAdult">Include adult content.</param>
    /// <param name="year">Year (any release).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TvSeriesListItem>> SearchTvSeriesAsync(
        string searchQuery,
        int page = 1,
        int? firstAirDateYear = null,
        bool includeAdult = false,
        int? year = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Search: Multi. <c>GET /3/search/multi</c>
    /// </summary>
    /// <param name="searchQuery">Search text.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="includeAdult">Include adult content.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<MediaListItem>> SearchMultiAsync(
        string searchQuery,
        int page = 1,
        bool includeAdult = false,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Search: Person. <c>GET /3/search/person</c>
    /// </summary>
    /// <param name="searchQuery">Search text.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="includeAdult">Include adult content.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<PersonListItem>> SearchPeopleAsync(
        string searchQuery,
        int page = 1,
        bool includeAdult = false,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Search: Company. <c>GET /3/search/company</c>
    /// </summary>
    /// <param name="searchQuery">Search text.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<CompanyListItem>> SearchCompaniesAsync(
        string searchQuery,
        int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Search: Collection. <c>GET /3/search/collection</c>
    /// </summary>
    /// <param name="searchQuery">Search text.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="includeAdult">Include adult content.</param>
    /// <param name="region">ISO 3166-1 region code (e.g. US).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<CollectionListItem>> SearchCollectionsAsync(
        string searchQuery,
        int page = 1,
        bool includeAdult = false,
        string? region = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Search: Keyword. <c>GET /3/search/keyword</c>
    /// </summary>
    /// <param name="searchQuery">Search text.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<KeywordListItem>> SearchKeywordsAsync(
        string searchQuery,
        int page = 1,
        CancellationToken cancellationToken = default);
}
