using TmdbApi.Models;
using TmdbApi.Models.Lists;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<ListDetails> GetListDetailsAsync(
        int listId,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<ListDetails>($"list/{listId}{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ListCheckItemStatus> GetListCheckItemStatusAsync(
        int listId,
        int? movieId = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("movie_id", movieId)
            .Add("language", language ?? _options.Language);

        return GetAsync<ListCheckItemStatus>($"list/{listId}/item_status{query}", cancellationToken);
    }
}
