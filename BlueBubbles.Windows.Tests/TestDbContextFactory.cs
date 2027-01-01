using BlueBubbles.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace BlueBubbles.Windows.Tests;

public class TestDbContextFactory : IDbContextFactory<BlueBubblesDbContext>
{
    private readonly DbContextOptions<BlueBubblesDbContext> _options;

    private TestDbContextFactory(DbContextOptions<BlueBubblesDbContext> options)
    {
        _options = options;
    }

    public BlueBubblesDbContext CreateDbContext() => new(_options);

    public static TestDbContextFactory Create()
    {
        // The in-memory database lives as long as this connection stays open; the options hold it.
        var connection = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<BlueBubblesDbContext>()
            .UseSqlite(connection)
            .Options;

        var factory = new TestDbContextFactory(options);
        using var db = factory.CreateDbContext();
        db.Database.EnsureCreated();
        return factory;
    }
}
