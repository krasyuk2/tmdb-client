using TmdbApi.Models.Credits;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<CreditDetails> GetCreditDetailsAsync(string creditId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(creditId);

        return GetAsync<CreditDetails>($"credit/{Uri.EscapeDataString(creditId)}", cancellationToken);
    }
}
