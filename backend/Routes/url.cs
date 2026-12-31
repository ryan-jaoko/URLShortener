using url_shortener.DTO;
using url_shortener.database;
using url_shortener.base62;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Internal;
using System.Data;

namespace Routes;

public static class Routes
{
    public static WebApplication MapUrls(this WebApplication app)
    {
        var urlGroup = app.MapGroup("/api/v1/").WithTags("shortener routes").WithDescription("URL shortener routes");

        // Map main look up
        urlGroup.MapGet("/", () => "Hello world group works");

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

            return Results.Created();
        });


        //Read 
        urlGroup.MapGet("/{shortcode}", async (string shortcode, IDbContextFactory<databaseContext> databaseFactory) =>
        {
            await using var db = await databaseFactory.CreateDbContextAsync();
            var match = await db.urls.FirstOrDefaultAsync(x => x.ShortCode == shortcode);
            return match is null ? Results.NoContent() : Results.Redirect(match.OriginalUrl);
        });

        // Delete 

        urlGroup.MapPut("", () => { });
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

