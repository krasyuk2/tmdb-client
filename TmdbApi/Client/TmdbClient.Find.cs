using TmdbApi.Models;
using TmdbApi.Models.Enums;
using TmdbApi.Models.Find;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<FindResults> FindByIdAsync(
        string externalId,
        ExternalSource externalSource,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(externalId);

        var query = new Query()
            .Add("external_source", externalSource)
            .Add("language", language);

        return GetAsync<FindResults>($"find/{Uri.EscapeDataString(externalId)}{query}", cancellationToken);
    }
}
