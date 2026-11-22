using TmdbApi.Models.Reviews;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<ReviewDetails> GetReviewDetailsAsync(string reviewId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reviewId);

        return GetAsync<ReviewDetails>($"review/{Uri.EscapeDataString(reviewId)}", cancellationToken);
    }
}
