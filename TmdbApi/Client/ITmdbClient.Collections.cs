using TmdbApi.Models.Collections;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Collections: Details. <c>GET /3/collection/{collection_id}</c>
    /// </summary>
    /// <param name="collectionId">The collection_id path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<CollectionDetails> GetCollectionDetailsAsync(
        int collectionId,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Collections: Images. <c>GET /3/collection/{collection_id}/images</c>
    /// </summary>
    /// <param name="collectionId">The collection_id path parameter.</param>
    /// <param name="includeImageLanguage">Additional image languages, comma-separated, e.g. "en,null".</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<CollectionImages> GetCollectionImagesAsync(
        int collectionId,
        string? includeImageLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Collections: Translations. <c>GET /3/collection/{collection_id}/translations</c>
    /// </summary>
    /// <param name="collectionId">The collection_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<CollectionTranslations> GetCollectionTranslationsAsync(
        int collectionId,
        CancellationToken cancellationToken = default);
}
