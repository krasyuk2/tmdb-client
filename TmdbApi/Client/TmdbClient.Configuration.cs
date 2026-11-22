using TmdbApi.Models;
using TmdbApi.Models.Configuration;

namespace TmdbApi;

public partial class TmdbClient
{
    /// <inheritdoc/>
    public Task<ConfigurationDetails> GetConfigurationAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync<ConfigurationDetails>("configuration", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ConfigurationCountry[]> GetCountriesAsync(
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var query = new Query()
            .Add("language", language ?? _options.Language);

        return GetAsync<ConfigurationCountry[]>($"configuration/countries{query}", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ConfigurationJob[]> GetJobsAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync<ConfigurationJob[]>("configuration/jobs", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ConfigurationLanguage[]> GetLanguagesAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync<ConfigurationLanguage[]>("configuration/languages", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<string[]> GetPrimaryTranslationsAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync<string[]>("configuration/primary_translations", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ConfigurationTimezone[]> GetTimezonesAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync<ConfigurationTimezone[]>("configuration/timezones", cancellationToken);
    }
}
