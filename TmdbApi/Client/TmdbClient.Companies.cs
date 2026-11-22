using TmdbApi.Models.Companies;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<CompanyDetails> GetCompanyDetailsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        return GetAsync<CompanyDetails>($"company/{companyId}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<CompanyAlternativeNames> GetCompanyAlternativeNamesAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<CompanyAlternativeNames>($"company/{companyId}/alternative_names", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<CompanyImages> GetCompanyImagesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        return GetAsync<CompanyImages>($"company/{companyId}/images", cancellationToken);
    }
}
