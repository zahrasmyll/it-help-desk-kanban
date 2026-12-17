using HelpDesk.Web.Data;
using HelpDesk.Web.Domain;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HelpDesk.Tests;

// Each test owns one real SQLite file. A new host can reopen the same file.
internal sealed class TicketTestDatabase : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.db");
    private string ConnectionString => new SqliteConnectionStringBuilder
    {
        DataSource = _path,
        Pooling = false
    }.ToString();

    public SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public HelpDeskDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<HelpDeskDbContext>().UseSqlite(ConnectionString).Options);

    public WebApplicationFactory<Ticket> CreateApp() => new TestApp(this);

    public void Dispose() => File.Delete(_path);

    private sealed class TestApp(TicketTestDatabase database) : WebApplicationFactory<Ticket>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<HelpDeskDbContext>();
                services.AddScoped(_ => database.CreateContext());
            });
        }
    }
}
