using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.Keywords;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<KeywordDetails> GetKeywordDetailsAsync(int keywordId, CancellationToken cancellationToken = default)
    {
        return GetAsync<KeywordDetails>($"keyword/{keywordId}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<MovieListItem>> GetKeywordMoviesAsync(
        int keywordId,
        int page = 1,
        bool includeAdult = false,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("include_adult", includeAdult)
            .Add("language", language ?? _options.Language);

        return GetAsync<PageResponse<MovieListItem>>($"keyword/{keywordId}/movies{query}", cancellationToken);
    }
}
