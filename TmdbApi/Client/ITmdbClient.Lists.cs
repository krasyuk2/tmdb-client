using TmdbApi.Models.Lists;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Lists: Details. <c>GET /3/list/{list_id}</c>
    /// </summary>
    /// <param name="listId">The list_id path parameter.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<ListDetails> GetListDetailsAsync(
        int listId,
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists: Check Item Status. <c>GET /3/list/{list_id}/item_status</c>
    /// </summary>
    /// <param name="listId">The list_id path parameter.</param>
    /// <param name="movieId">Movie ID to check for in the list.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<ListCheckItemStatus> GetListCheckItemStatusAsync(
        int listId,
        int? movieId = null,
        string? language = null,
        CancellationToken cancellationToken = default);
}
