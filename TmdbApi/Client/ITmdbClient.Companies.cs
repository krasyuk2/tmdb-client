using TmdbApi.Models.Companies;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Companies: Details. <c>GET /3/company/{company_id}</c>
    /// </summary>
    /// <param name="companyId">The company_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<CompanyDetails> GetCompanyDetailsAsync(int companyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Companies: Alternative Names. <c>GET /3/company/{company_id}/alternative_names</c>
    /// </summary>
    /// <param name="companyId">The company_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<CompanyAlternativeNames> GetCompanyAlternativeNamesAsync(
        int companyId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Companies: Images. <c>GET /3/company/{company_id}/images</c>
    /// </summary>
    /// <param name="companyId">The company_id path parameter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<CompanyImages> GetCompanyImagesAsync(int companyId, CancellationToken cancellationToken = default);
}
