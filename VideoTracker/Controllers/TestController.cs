using Microsoft.AspNetCore.Mvc;
using TmdbApi;
using TmdbApi.Models;
using TmdbApi.Models.Common;

namespace VideoTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly ITmdbClient _tmdbClient;

    public TestController(ITmdbClient tmdbClient)
    {
        _tmdbClient = tmdbClient;
    }

    [HttpGet]
    public async Task<PageResponse<MediaListItem>> Get(string query)
    {
        return await _tmdbClient.GetSearchMulti(query);
    }
}