using TmdbApi.Models.Certifications;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Certifications: Movie Certifications. <c>GET /3/certification/movie/list</c>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<CertificationMovieList> GetMovieCertificationsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Certifications: TV Certifications. <c>GET /3/certification/tv/list</c>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<CertificationTvList> GetTvCertificationsAsync(CancellationToken cancellationToken = default);
}
