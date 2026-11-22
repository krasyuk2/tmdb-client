using TmdbApi.Models.Networks;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Networks: Details. <c>GET /3/network/{network_id}</c>
    /// </summary>
    /// <param name="networkId">The network_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<NetworkDetails> GetNetworkDetailsAsync(int networkId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Networks: Alternative Names. <c>GET /3/network/{network_id}/alternative_names</c>
    /// </summary>
    /// <param name="networkId">The network_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<NetworkAlternativeNames> GetNetworkAlternativeNamesAsync(
        int networkId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Networks: Images. <c>GET /3/network/{network_id}/images</c>
    /// </summary>
    /// <param name="networkId">The network_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<NetworkImages> GetNetworkImagesAsync(int networkId, CancellationToken cancellationToken = default);
}
