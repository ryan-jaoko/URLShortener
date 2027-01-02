using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;

namespace url_shortener.database;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public DbSet<Urls> urls { get; set; }
    public DbSet<Clicks> clicks { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseInMemoryDatabase("MyDatabase");
    }
}

public class Urls
{
    public int Id { get; set; }
    public required string OriginalUrl { get; set; }
    public required string ShortCode { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int ClickCount { get; set; }

    public ICollection<Clicks> Clicks { get; set; } = new List<Clicks>();
}


public class Clicks
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public required int UrlId { get; set; }
    // public Urls? Urls { get; set; }
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public required string Referrer { get; set; } = "";
    public string? Language { get; set; }
}