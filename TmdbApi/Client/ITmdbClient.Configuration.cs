using TmdbApi.Models.Configuration;

namespace TmdbApi;

public partial interface ITmdbClient
{
    /// <summary>
    /// Configuration: Details. <c>GET /3/configuration</c>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<ConfigurationDetails> GetConfigurationAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Configuration: Countries. <c>GET /3/configuration/countries</c>
    /// </summary>
    /// <param name="language">Language (ISO 639-1 with region, e.g. en-US). If null, the client options language is used.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<ConfigurationCountry[]> GetCountriesAsync(
        string? language = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Configuration: Jobs. <c>GET /3/configuration/jobs</c>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<ConfigurationJob[]> GetJobsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Configuration: Languages. <c>GET /3/configuration/languages</c>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<ConfigurationLanguage[]> GetLanguagesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Configuration: Primary Translations. <c>GET /3/configuration/primary_translations</c>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<string[]> GetPrimaryTranslationsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Configuration: Timezones. <c>GET /3/configuration/timezones</c>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<ConfigurationTimezone[]> GetTimezonesAsync(CancellationToken cancellationToken = default);
}
