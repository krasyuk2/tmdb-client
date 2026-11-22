using TmdbApi.Models;
using TmdbApi.Models.Common;
using TmdbApi.Models.Keywords;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Keywords: Details. <c>GET /3/keyword/{keyword_id}</c>
    /// </summary>
    /// <param name="keywordId">The keyword_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<KeywordDetails> GetKeywordDetailsAsync(int keywordId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Keywords: Movies. <c>GET /3/keyword/{keyword_id}/movies</c>
    /// </summary>
    /// <param name="keywordId">The keyword_id path parameter.</param>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="includeAdult">Include adult content.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<MovieListItem>> GetKeywordMoviesAsync(
        int keywordId,
        int page = 1,
        bool includeAdult = false,
        string? language = null,
        CancellationToken cancellationToken = default);
}
