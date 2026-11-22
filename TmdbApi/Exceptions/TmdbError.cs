namespace TmdbApi.Exceptions;

/// <summary>
/// TMDB error body: {"success": false, "status_code": 34, "status_message": "..."}.
/// </summary>
internal class TmdbError
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string? StatusMessage { get; set; }
}
