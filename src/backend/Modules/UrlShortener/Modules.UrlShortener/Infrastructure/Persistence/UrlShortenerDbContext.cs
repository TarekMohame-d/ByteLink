using Microsoft.EntityFrameworkCore;
using Modules.UrlShortener.Domain;

namespace Modules.UrlShortener.Infrastructure.Persistence;

public class UrlShortenerDbContext(DbContextOptions<UrlShortenerDbContext> options) : DbContext(options)
{
    public const string Schema = "url_shortener";
    public DbSet<ShortUrl> ShortUrls => Set<ShortUrl>();
    public DbSet<ShortUrlClick> ShortUrlClicks => Set<ShortUrlClick>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UrlShortenerDbContext).Assembly);
    }
}
