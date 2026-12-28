namespace Routes;

public static class Routes
{
    public static WebApplication MapUrls(this WebApplication app)
    {
        var urlGroup = app.MapGroup("/api/v1/");

        // Map main look up
        urlGroup.MapGet("/", () => "Hello world group works").WithTags("shortener routes").WithDescription("URL shortener routes");
        urlGroup.MapGet("/{shortcode}", (string shortCode) => shortCode);

        urlGroup.MapPost("", () => { });
        return app;
    }
}