using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TmdbApi.Options;

namespace TmdbApi.Extensions;

/// <summary>
/// TMDB extension class for DI registration.
/// </summary>
public static class TmdbServiceCollectionExtension
{
    /// <summary>
    /// Add HTTP client.
    /// </summary>
    /// <param name="configure">Client configuration.</param>
    /// <param name="services"><see cref="IServiceCollection"/></param>
    /// <returns><see cref="IHttpClientBuilder"/></returns>
    public static IHttpClientBuilder AddTmdbClient(this IServiceCollection services,
        Action<TmdbClientOptions> configure)
    {
        services.AddOptions<TmdbClientOptions>()
            .Configure(configure)
            .Validate(o => !string.IsNullOrWhiteSpace(o.AccessToken), "Tmdb: AccessToken is not set.")
            .ValidateOnStart();

        return services.AddHttpClient<ITmdbClient, TmdbClient>((sp, http) =>
        {
            var o = sp.GetRequiredService<IOptions<TmdbClientOptions>>().Value;
            http.BaseAddress = new Uri(o.BaseUrl);
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", o.AccessToken);
        });
    }
}