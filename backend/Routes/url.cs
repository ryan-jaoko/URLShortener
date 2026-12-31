using url_shortener.DTO;
using url_shortener.database;
using url_shortener.base62;
using Microsoft.EntityFrameworkCore;


namespace LinkEndpoints;

public static class LinkEndpoints
{
    public static WebApplication MapUrls(this WebApplication app)
    {
        var apiV1 = app.MapGroup("/api/v1");
        var urlGroup = apiV1.MapGroup("/Links").WithTags("shortener routes").WithDescription("URL shortener routes").RequireAuthorization("user_routes");
        // Create
        urlGroup.MapPost("/shorten", async (ShortenUrlRequest shortenUrl, ILogger<Program> logger, IDbContextFactory<databaseContext> databaseFactory) =>
        {
            if (!Uri.TryCreate(shortenUrl.url, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https") || string.IsNullOrWhiteSpace(uri.Host))
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    [nameof(shortenUrl.url)] = ["The string provided is not a valid http or https URL."]
                });
            }

            Urls item = new Urls { OriginalUrl = shortenUrl.url, ShortCode = "" };
            await using var db = await databaseFactory.CreateDbContextAsync();
            await db.urls.AddAsync(item);
            await db.SaveChangesAsync();
            item.ShortCode = Base62.Encode((ulong)item.Id);
            await db.SaveChangesAsync();

            return Results.Created($"/api/v1/{item.ShortCode}", new { item.ShortCode, item.OriginalUrl });
        });


        //Read 
        urlGroup.MapGet("/{shortcode}", async (string shortcode, IDbContextFactory<databaseContext> databaseFactory) =>
        {
            await using var db = await databaseFactory.CreateDbContextAsync();
            var match = await db.urls.FirstOrDefaultAsync(x => x.ShortCode == shortcode);

            return match is null ? Results.NotFound() : Results.Redirect(match.OriginalUrl);
        });


        //Edit a url
        urlGroup.MapPatch("/{shortcode}", async (string shortCode, IDbContextFactory<databaseContext> databaseFactory, EditUrlRequest request) =>
        {
            if (!Uri.TryCreate(request.newUrl, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https") || string.IsNullOrWhiteSpace(uri.Host))
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    [nameof(request.newUrl)] = ["The string provided is not a valid http or https URL."]
                });
            }
            await using var db = await databaseFactory.CreateDbContextAsync();

            var match = await db.urls.FirstOrDefaultAsync(x => x.ShortCode == shortCode);
            if (match is null)
            {
                return Results.NotFound();
            }

            match.OriginalUrl = request.newUrl;
            await db.SaveChangesAsync();

            return Results.NoContent();
        });


        // Delete 
        urlGroup.MapDelete("/{shortcode}", async (string shortCode, IDbContextFactory<databaseContext> databaseFactory) =>
        {
            await using var db = await databaseFactory.CreateDbContextAsync();
            var match = await db.urls.FirstOrDefaultAsync(x => x.ShortCode == shortCode);

            if (match is not null)
            {
                db.urls.Remove(match);
                await db.SaveChangesAsync();
            }
            return Results.NoContent();
        });
        return app;
    }
}

