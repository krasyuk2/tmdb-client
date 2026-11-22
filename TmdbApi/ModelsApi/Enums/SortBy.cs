namespace TmdbApi.Models.Enums;

/// <summary>
/// sort_by for account and guest session lists (favorites, rated, watchlist).
/// </summary>
public enum SortByCreate
{
    [Query("created_at.asc")] CreatedAtAsc,
    [Query("created_at.desc")] CreatedAtDesc
}
