using TmdbApi.Models.Authentication;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<AuthenticationCreateGuestSession> CreateGuestSessionAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync<AuthenticationCreateGuestSession>("authentication/guest_session/new", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<AuthenticationCreateRequestToken> CreateRequestTokenAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync<AuthenticationCreateRequestToken>("authentication/token/new", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<AuthenticationValidateKey> ValidateKeyAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync<AuthenticationValidateKey>("authentication", cancellationToken);
    }
}
