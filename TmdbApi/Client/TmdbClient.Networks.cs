using TmdbApi.Models.Networks;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<NetworkDetails> GetNetworkDetailsAsync(int networkId, CancellationToken cancellationToken = default)
    {
        return GetAsync<NetworkDetails>($"network/{networkId}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<NetworkAlternativeNames> GetNetworkAlternativeNamesAsync(
        int networkId,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<NetworkAlternativeNames>($"network/{networkId}/alternative_names", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<NetworkImages> GetNetworkImagesAsync(int networkId, CancellationToken cancellationToken = default)
    {
        return GetAsync<NetworkImages>($"network/{networkId}/images", cancellationToken);
    }
}
