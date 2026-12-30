namespace url_shortener.db;

public class databaseContext
{
    public string originalUrl { get; set; } = string.Empty;
    public string shortCode { get; set; } = string.Empty;
}