using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.People;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<PersonDetails> GetPersonDetailsAsync(
        int personId,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<PersonDetails>($"person/{personId}{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PersonChanges> GetPersonChangesAsync(
        int personId,
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("end_date", endDate)
            .Add("start_date", startDate);

        return GetAsync<PersonChanges>($"person/{personId}/changes{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PersonImages> GetPersonImagesAsync(int personId, CancellationToken cancellationToken = default)
    {
        return GetAsync<PersonImages>($"person/{personId}/images", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PersonMovieCredits> GetPersonMovieCreditsAsync(
        int personId,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<PersonMovieCredits>($"person/{personId}/movie_credits{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PersonTvCredits> GetPersonTvCreditsAsync(
        int personId,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<PersonTvCredits>($"person/{personId}/tv_credits{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PersonCombinedCredits> GetPersonCombinedCreditsAsync(
        int personId,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<PersonCombinedCredits>($"person/{personId}/combined_credits{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PersonExternalIds> GetPersonExternalIdsAsync(int personId, CancellationToken cancellationToken = default)
    {
        return GetAsync<PersonExternalIds>($"person/{personId}/external_ids", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<TaggedImage>> GetPersonTaggedImagesAsync(
        int personId,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page);

        return GetAsync<PageResponse<TaggedImage>>($"person/{personId}/tagged_images{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PersonTranslations> GetPersonTranslationsAsync(
        int personId,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<PersonTranslations>($"person/{personId}/translations", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<PersonListItem>> GetPopularPeopleAsync(
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<PersonListItem>>($"person/popular{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PersonDetails> GetLatestPersonAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync<PersonDetails>("person/latest", cancellationToken);
    }
}
