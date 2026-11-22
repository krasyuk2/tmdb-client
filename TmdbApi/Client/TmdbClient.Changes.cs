using TmdbApi.Models;
using TmdbApi.Models.Changes;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<PageResponse<ChangedItem>> GetMovieChangeListAsync(
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("end_date", endDate)
            .Add("start_date", startDate);

        return GetAsync<PageResponse<ChangedItem>>($"movie/changes{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<ChangedItem>> GetTvSeriesChangeListAsync(
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("end_date", endDate)
            .Add("start_date", startDate);

        return GetAsync<PageResponse<ChangedItem>>($"tv/changes{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PageResponse<ChangedItem>> GetPersonChangeListAsync(
        int page = 1,
        DateOnly? endDate = null,
        DateOnly? startDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("page", page)
            .Add("end_date", endDate)
            .Add("start_date", startDate);

        return GetAsync<PageResponse<ChangedItem>>($"person/changes{query}", cancellationToken);
    }
}
