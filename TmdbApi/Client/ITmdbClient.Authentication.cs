using TmdbApi.Models.Authentication;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Authentication: Create Guest Session. <c>GET /3/authentication/guest_session/new</c>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<AuthenticationCreateGuestSession> CreateGuestSessionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Authentication: Create Request Token. <c>GET /3/authentication/token/new</c>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<AuthenticationCreateRequestToken> CreateRequestTokenAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Authentication: Validate Key. <c>GET /3/authentication</c>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<AuthenticationValidateKey> ValidateKeyAsync(CancellationToken cancellationToken = default);
}
