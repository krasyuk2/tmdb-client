using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TmdbApi.Exceptions;
using TmdbApi.JsonSettings;
using TmdbApi.Options;

namespace TmdbApi;

/// <summary>
/// Default implementation of <see cref="ITmdbClient"/> that sends requests to the TMDB API over HTTP.
/// Methods are split by section into Client/TmdbClient.{Section}.cs.
/// </summary>
public partial class TmdbClient : ITmdbClient
{
    /// <summary>
    /// Serializer options are created once: System.Text.Json caches type metadata per options instance,
    /// so a new instance per request noticeably slows down deserialization.
    /// </summary>
    private static readonly JsonSerializerOptions JsonOptions = JsonSerializeOptions.GetJsonSerializeOptionsSnakeCase();

    /// <summary>
    /// The HTTP client used to send requests to the TMDB API.
    /// </summary>
    private readonly HttpClient _httpClient;

    private readonly TmdbClientOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="TmdbClient"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to send requests to the TMDB API.</param>
    /// <param name="options">Settings tmdb client.</param>
    public TmdbClient(HttpClient httpClient, IOptions<TmdbClientOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    private async Task<TResult> GetAsync<TResult>(string url, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw await CreateExceptionAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<TResult>(JsonOptions, cancellationToken)
               ?? throw new TmdbException($"TMDB returned an empty body for '{url}'.")
               {
                   HttpStatusCode = response.StatusCode
               };
    }

    private static async Task<TmdbException> CreateExceptionAsync(HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        TmdbError? error = null;
        try
        {
            error = await response.Content.ReadFromJsonAsync<TmdbError>(JsonOptions, cancellationToken);
        }
        catch (Exception e) when (e is JsonException or NotSupportedException)
        {
            // The body is not JSON (empty, an HTML page from a proxy, etc.) — only the HTTP status is available.
        }

        return new TmdbException(error?.StatusMessage
                                 ?? $"TMDB responded with {(int)response.StatusCode} {response.ReasonPhrase}.")
        {
            Success = false,
            StatusCode = error?.StatusCode ?? 0,
            HttpStatusCode = response.StatusCode
        };
    }
}
