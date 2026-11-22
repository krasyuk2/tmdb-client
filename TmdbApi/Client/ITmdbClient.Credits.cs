using TmdbApi.Models.Credits;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Credits: Details. <c>GET /3/credit/{credit_id}</c>
    /// </summary>
    /// <param name="creditId">The credit_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<CreditDetails> GetCreditDetailsAsync(string creditId, CancellationToken cancellationToken = default);
}
