using TmdbApi.Models.Reviews;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Reviews: Details. <c>GET /3/review/{review_id}</c>
    /// </summary>
    /// <param name="reviewId">The review_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<ReviewDetails> GetReviewDetailsAsync(string reviewId, CancellationToken cancellationToken = default);
}
