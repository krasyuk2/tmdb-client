using TmdbApi.Models.Certifications;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<CertificationMovieList> GetMovieCertificationsAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync<CertificationMovieList>("certification/movie/list", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<CertificationTvList> GetTvCertificationsAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync<CertificationTvList>("certification/tv/list", cancellationToken);
    }
}
