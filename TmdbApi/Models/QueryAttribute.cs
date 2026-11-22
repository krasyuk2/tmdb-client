namespace TmdbApi.Models;

/// <summary>
/// Name or value for a TMDB query string.
/// On an enum member: the string sent in the request (<c>[Query("created_at.asc")]</c>).
/// On a request model property: the parameter name (<c>[Query("vote_average.gte")]</c>).
/// </summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class QueryAttribute(string query) : Attribute
{
    public string Query { get; set; } = query;
}
