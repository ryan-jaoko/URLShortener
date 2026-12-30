using url_shortener.DTO;
using url_shortener.db;
using url_shortener.base62;

namespace Routes;

public static class Routes
{
    public static WebApplication MapUrls(this WebApplication app)
    {
        List<databaseContext> databaseContexts = new();

        var urlGroup = app.MapGroup("/api/v1/").WithTags("shortener routes").WithDescription("URL shortener routes");

        // Map main look up
        urlGroup.MapGet("/", () => "Hello world group works");

        // Create
        urlGroup.MapPost("/shorten", (ShortenUrlRequest shortenUrl, ILogger<Program> logger) =>
        {
            if (!Uri.TryCreate(shortenUrl.url, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https") || string.IsNullOrWhiteSpace(uri.Host))
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    [nameof(shortenUrl.url)] = ["The string provided is not a valid http or https URL."]
                });
            }

            databaseContext item = new databaseContext { originalUrl = shortenUrl.url };
            item.shortCode = Base62.Encode(12345);
            databaseContexts.Add(item);

            var payload = databaseContexts.ToArray();

            logger.LogInformation("Shortened {OriginalUrl} -> {ShortCode} (total: {Count})",
                item.originalUrl, item.shortCode, payload.Length);
            return Results.Ok(payload);
        });


        //Read 
        urlGroup.MapGet("/{shortcode}", (string shortcode) =>
        {
            var match = databaseContexts.Find(x => string.Equals(x.shortCode, shortcode, StringComparison.Ordinal));
            string originalUrl = string.Empty;
            if (match is not null)
            {
                originalUrl = match.originalUrl;
            }
            return Results.Redirect(originalUrl);
        });

        // Delete 

        urlGroup.MapPut("", () => { });
        urlGroup.MapDelete("/{shortcode}", (string shortCode) =>
        {
            var match = databaseContexts.Find(x => string.Equals(x.shortCode, shortCode, StringComparison.Ordinal));

            if (match is not null)
            {
                databaseContexts.Remove(match);
            }
            return Results.NoContent();
        });
        return app;
    }
}

