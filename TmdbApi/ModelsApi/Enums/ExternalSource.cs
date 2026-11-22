namespace TmdbApi.Models.Enums;

/// <summary>
/// external_source for find/{external_id}.
/// </summary>
public enum ExternalSource
{
    [Query("imdb_id")] ImdbId,
    [Query("facebook_id")] FacebookId,
    [Query("instagram_id")] InstagramId,
    [Query("tvdb_id")] TvdbId,
    [Query("tiktok_id")] TiktokId,
    [Query("twitter_id")] TwitterId,
    [Query("wikidata_id")] WikidataId,
    [Query("youtube_id")] YoutubeId
}
