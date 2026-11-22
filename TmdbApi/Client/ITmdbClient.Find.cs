using TmdbApi.Models.Enums;
using TmdbApi.Models.Find;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Find: Find By ID. <c>GET /3/find/{external_id}</c>
    /// </summary>
    /// <param name="externalId">The external_id path parameter.</param>
    /// <param name="externalSource">Source of the external ID.</param>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<FindResults> FindByIdAsync(
        string externalId,
        ExternalSource externalSource,
        string? language = null,
        CancellationToken cancellationToken = default);
}
