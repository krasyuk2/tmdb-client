using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.People;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// People: Details. <c>GET /3/person/{person_id}</c>
    /// </summary>
    /// <param name="personId">The person_id path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PersonDetails> GetPersonDetailsAsync(
        int personId,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// People: Changes. <c>GET /3/person/{person_id}/changes</c>
    /// </summary>
    /// <param name="personId">The person_id path parameter.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="endDate">End of the period.</param>
    /// <param name="startDate">Start of the period (at most 14 days before endDate).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PersonChanges> GetPersonChangesAsync(
        int personId,
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// People: Images. <c>GET /3/person/{person_id}/images</c>
    /// </summary>
    /// <param name="personId">The person_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PersonImages> GetPersonImagesAsync(int personId, CancellationToken cancellationToken = default);

    /// <summary>
    /// People: Movie Credits. <c>GET /3/person/{person_id}/movie_credits</c>
    /// </summary>
    /// <param name="personId">The person_id path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PersonMovieCredits> GetPersonMovieCreditsAsync(
        int personId,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// People: TV Credits. <c>GET /3/person/{person_id}/tv_credits</c>
    /// </summary>
    /// <param name="personId">The person_id path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PersonTvCredits> GetPersonTvCreditsAsync(
        int personId,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// People: Combined Credits. <c>GET /3/person/{person_id}/combined_credits</c>
    /// </summary>
    /// <param name="personId">The person_id path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PersonCombinedCredits> GetPersonCombinedCreditsAsync(
        int personId,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// People: External IDs. <c>GET /3/person/{person_id}/external_ids</c>
    /// </summary>
    /// <param name="personId">The person_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PersonExternalIds> GetPersonExternalIdsAsync(int personId, CancellationToken cancellationToken = default);

    /// <summary>
    /// People: Tagged Images. <c>GET /3/person/{person_id}/tagged_images</c>
    /// </summary>
    /// <param name="personId">The person_id path parameter.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<TaggedImage>> GetPersonTaggedImagesAsync(
        int personId,
        int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// People: Translations. <c>GET /3/person/{person_id}/translations</c>
    /// </summary>
    /// <param name="personId">The person_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PersonTranslations> GetPersonTranslationsAsync(
        int personId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// People: Popular. <c>GET /3/person/popular</c>
    /// </summary>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<PersonListItem>> GetPopularPeopleAsync(
        int page = 1,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// People: Latest. <c>GET /3/person/latest</c>
    /// <para>Same response format as the details endpoint.</para>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PersonDetails> GetLatestPersonAsync(CancellationToken cancellationToken = default);
}
