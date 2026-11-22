using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.Search;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<PageResponse<MovieListItem>> SearchMoviesAsync(
        string searchQuery,
        int page = 1,
        bool includeAdult = false,
        int? primaryReleaseYear = null,
        string? region = null,
        int? year = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchQuery);

        var query = new Query()
            .Add("query", searchQuery)
            .Add("page", page)
            .Add("include_adult", includeAdult)
            .Add("primary_release_year", primaryReleaseYear)
            .Add("region", region)
            .Add("year", year)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<MovieListItem>>($"search/movie{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TvSeriesListItem>> SearchTvSeriesAsync(
        string searchQuery,
        int page = 1,
        int? firstAirDateYear = null,
        bool includeAdult = false,
        int? year = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchQuery);

        var query = new Query()
            .Add("query", searchQuery)
            .Add("page", page)
            .Add("first_air_date_year", firstAirDateYear)
            .Add("include_adult", includeAdult)
            .Add("year", year)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<TvSeriesListItem>>($"search/tv{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<MediaListItem>> SearchMultiAsync(
        string searchQuery,
        int page = 1,
        bool includeAdult = false,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchQuery);

        var query = new Query()
            .Add("query", searchQuery)
            .Add("page", page)
            .Add("include_adult", includeAdult)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<MediaListItem>>($"search/multi{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<PersonListItem>> SearchPeopleAsync(
        string searchQuery,
        int page = 1,
        bool includeAdult = false,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchQuery);

        var query = new Query()
            .Add("query", searchQuery)
            .Add("page", page)
            .Add("include_adult", includeAdult)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<PersonListItem>>($"search/person{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<CompanyListItem>> SearchCompaniesAsync(
        string searchQuery,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchQuery);

        var query = new Query()
            .Add("query", searchQuery)
            .Add("page", page);

        return GetAsync<PageResponse<CompanyListItem>>($"search/company{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<CollectionListItem>> SearchCollectionsAsync(
        string searchQuery,
        int page = 1,
        bool includeAdult = false,
        string? region = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchQuery);

        var query = new Query()
            .Add("query", searchQuery)
            .Add("page", page)
            .Add("include_adult", includeAdult)
            .Add("region", region)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<CollectionListItem>>($"search/collection{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<KeywordListItem>> SearchKeywordsAsync(
        string searchQuery,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchQuery);

        var query = new Query()
            .Add("query", searchQuery)
            .Add("page", page);

        return GetAsync<PageResponse<KeywordListItem>>($"search/keyword{query}", cancellationToken);
    }
}
