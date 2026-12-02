using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskNest.API.Data;

namespace TaskNest.Tests.Helpers;

/// <summary>
/// Manages an isolated SQLite in-memory database whose lifetime matches the test.
/// </summary>
public sealed class SqliteTestDb : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _options;

    public AppDbContext Context { get; }

    public SqliteTestDb()
    {
        // SQLite in-memory databases exist only while the connection remains open.
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new AppDbContext(_options);
        Context.Database.EnsureCreated();
    }

    /// <summary>
    /// Creates a separate context against the same in-memory connection to verify persisted state.
    /// </summary>
    public AppDbContext CreateContext() => new(_options);

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
