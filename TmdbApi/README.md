# tmdb-client

`tmdb-client` is an unofficial, typed C# client for [The Movie Database (TMDB) API v3](https://developer.themoviedb.org/docs/getting-started). It targets .NET 8 and .NET 10 and integrates with ASP.NET Core dependency injection through `AddTmdbClient`.

## Quick start

### 1. Add the library

Use the .NET 10 SDK when building the repository. Run these commands from the directory containing your application project folder, here named `MyApp`.

```bash
git clone https://github.com/krasyuk2/tmdb-client.git
dotnet add MyApp/MyApp.csproj reference tmdb-client/TmdbApi/TmdbApi.csproj
```

### 2. Set your TMDB token

Copy the **API Read Access Token** from [TMDB account settings](https://www.themoviedb.org/settings/api). Set `Tmdb__AccessToken` in the shell where you run your app. The client sends this value in the `Authorization: Bearer` header. Keep the token out of source control. See [TMDB application authentication](https://developer.themoviedb.org/docs/authentication-application).

```powershell
$env:Tmdb__AccessToken = 'YOUR_TMDB_READ_ACCESS_TOKEN'
```

```bash
export Tmdb__AccessToken='YOUR_TMDB_READ_ACCESS_TOKEN'
```

### 3. Register and use the client

This minimal ASP.NET Core `Program.cs` registers `ITmdbClient` and serves a paginated movie search at `/movies/search?query=Arrival`.

```csharp
using TmdbApi;
using TmdbApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTmdbClient(options =>
{
    options.AccessToken = builder.Configuration["Tmdb:AccessToken"]
        ?? throw new InvalidOperationException("Set Tmdb__AccessToken before starting the app.");
});

var app = builder.Build();

app.MapGet("/movies/search", async (
    string query, ITmdbClient tmdb, CancellationToken cancellationToken) =>
    await tmdb.SearchMoviesAsync(query, cancellationToken: cancellationToken));

app.Run();
```

Run `dotnet run --project MyApp/MyApp.csproj` from the same directory as in step 1. Use the local URL printed by ASP.NET Core and open `/movies/search?query=Arrival`.

You can inject `ITmdbClient` into a controller or service. For methods that accept a page, pass `page: 2` to request the second page. `PageResponse<T>` exposes `Page`, `Results`, `TotalPages`, and `TotalResults`. `Results` is nullable.

## Examples

These examples use an `ITmdbClient` instance named `tmdb`.

```csharp
using TmdbApi.Models.Discover;
using TmdbApi.Models.Enums;

var movie = await tmdb.GetMovieDetailsAsync(329865, language: "en-US");
var episode = await tmdb.GetTvEpisodeDetailsAsync(1399, seasonNumber: 1, episodeNumber: 1);
var trending = await tmdb.GetTrendingMoviesAsync(TimeWindow.Week);
var filtered = await tmdb.DiscoverMoviesAsync(new DiscoverMovieRequest
{
    Year = 2024,
    VoteCountGte = 200,
    Page = 1
});
```

## Supported API

| Area | Available operations |
| --- | --- |
| Movies | Details, credits, images, videos, reviews, recommendations, similar titles, watch providers, and popular, top-rated, upcoming, and now-playing lists |
| TV | Series, seasons, episodes and episode groups, credits, images, videos, recommendations, and watch providers for series and seasons |
| Search and discovery | Movie and TV filters, search across individual categories or multiple media types, and lookup by external ID |
| Trending and people | Daily and weekly trends, profiles, filmographies, and popular people |
| Account and sessions | Account details, favorites, watchlists, ratings, lists, request tokens, and guest sessions |
| Reference data | Collections, companies, networks, reviews, keywords, credits, genres, certifications, changes, provider catalogs, and TMDB configuration |

The client covers 134 of the 135 GET routes in the [TMDB v3 OpenAPI specification](https://developer.themoviedb.org/openapi). See the [client interfaces](https://github.com/krasyuk2/tmdb-client/tree/master/TmdbApi/Client) for exact signatures. The current API omits [lists containing a TV series](https://developer.themoviedb.org/reference/lists-copy), the `append_to_response` parameter, and write operations such as posting ratings or updating watchlists. Account reads such as `GetAccountFavoriteMoviesAsync` require a TMDB user session ID in addition to the application token.

## Configuration

Set these options in the callback passed to `AddTmdbClient`.

| Option | Default | Purpose |
| --- | --- | --- |
| `AccessToken` | Required | TMDB API Read Access Token |
| `Language` | `en-US` | Language for methods with a language parameter. Pass `language` to override it for one request. |
| `BaseUrl` | `https://api.themoviedb.org/3/` | Base URL for requests. Keep the trailing slash when overriding it. |

HTTP error responses raise `TmdbApi.Exceptions.TmdbException`. Inspect `HttpStatusCode` for the HTTP status and `StatusCode` for the TMDB error code when available. All client methods accept a `CancellationToken`.

## Build from source

Run these commands from the repository root with the .NET 10 SDK.

```bash
dotnet build TmdbApi/TmdbApi.csproj -c Release
dotnet pack TmdbApi/TmdbApi.csproj -c Release -o artifacts
```

## License and attribution

The package metadata declares MIT. The repository currently has no standalone license file. For TMDB data usage and branding, see the [TMDB API FAQ](https://developer.themoviedb.org/docs/faq). If your application displays streaming availability from TMDB watch-provider responses, credit [JustWatch as the data source](https://developer.themoviedb.org/reference/movie-watch-providers).

> This product uses the TMDB API but is not endorsed or certified by TMDB.
