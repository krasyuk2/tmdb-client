using TmdbApi.Models;
using TmdbApi.Models.Changes;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Changes: Movie List. <c>GET /3/movie/changes</c>
    /// </summary>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="endDate">End of the period.</param>
    /// <param name="startDate">Start of the period (at most 14 days before endDate).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<ChangedItem>> GetMovieChangeListAsync(
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes: TV List. <c>GET /3/tv/changes</c>
    /// </summary>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="endDate">End of the period.</param>
    /// <param name="startDate">Start of the period (at most 14 days before endDate).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<ChangedItem>> GetTvSeriesChangeListAsync(
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes: People List. <c>GET /3/person/changes</c>
    /// </summary>
    /// <param name="page">Page number (starting from 1).</param>
    /// <param name="endDate">End of the period.</param>
    /// <param name="startDate">Start of the period (at most 14 days before endDate).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<PageResponse<ChangedItem>> GetPersonChangeListAsync(
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default);
}
