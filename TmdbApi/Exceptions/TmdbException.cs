using System.Net;

namespace TmdbApi.Exceptions;

/// <summary>
/// An error returned by TMDB.
/// </summary>
public class TmdbException : Exception
{
    /// <summary>The success field of the TMDB response (always false for errors).</summary>
    public bool Success { get; set; }

    /// <summary>TMDB error code (status_code), e.g. 7 — invalid API key, 34 — resource not found. 0 if the response body was not JSON.</summary>
    public int StatusCode { get; set; }

    /// <summary>HTTP status code of the response.</summary>
    public HttpStatusCode? HttpStatusCode { get; set; }

    public TmdbException(string message) : base(message) { }
}
