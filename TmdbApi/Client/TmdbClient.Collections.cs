using TmdbApi.Models;
using TmdbApi.Models.Collections;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<CollectionDetails> GetCollectionDetailsAsync(
        int collectionId,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<CollectionDetails>($"collection/{collectionId}{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<CollectionImages> GetCollectionImagesAsync(
        int collectionId,
        string? includeImageLanguage = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("include_image_language", includeImageLanguage)
            .Add("language", language);

        return GetAsync<CollectionImages>($"collection/{collectionId}/images{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<CollectionTranslations> GetCollectionTranslationsAsync(
        int collectionId,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<CollectionTranslations>($"collection/{collectionId}/translations", cancellationToken);
    }
}
