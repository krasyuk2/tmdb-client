namespace TmdbApi.Models.Enums;

/// <summary>
/// Time window for trending.
/// </summary>
public enum TimeWindow
{
    [Query("day")] Day,
    [Query("week")] Week
}
