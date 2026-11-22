using TmdbApi.Models;
using TmdbApi.Models.Genres;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<GenreMovieList> GetMovieGenresAsync(
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<GenreMovieList>($"genre/movie/list{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<GenreTvList> GetTvGenresAsync(string? language = null, CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<GenreTvList>($"genre/tv/list{query}", cancellationToken);
    }
}
