using TmdbApi.Models.Genres;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Genres: Movie List. <c>GET /3/genre/movie/list</c>
    /// </summary>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<GenreMovieList> GetMovieGenresAsync(
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Genres: TV List. <c>GET /3/genre/tv/list</c>
    /// </summary>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<GenreTvList> GetTvGenresAsync(string? language = null, CancellationToken cancellationToken = default);
}
