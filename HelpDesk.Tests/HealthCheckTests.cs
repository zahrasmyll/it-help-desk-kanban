using System.Net;
using HelpDesk.Web.Data;
using HelpDesk.Web.Domain;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HelpDesk.Tests;

// HD-12: an operational smoke check that reports whether the database can be reached.
public class HealthCheckTests
{
    [Fact]
    public async Task Health_ReportsHealthyWhenTheDatabaseIsReachable()
    {
        using var database = new TicketTestDatabase();
        using var app = new SwitchableApp(database);
        using var client = app.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Health_ReportsUnhealthyWithoutDetailsWhenTheDatabaseIsUnreachable()
    {
        using var database = new TicketTestDatabase();
        using var app = new SwitchableApp(database);
        using var client = app.CreateClient(); // starts the app with a working database

        app.Broken = true;
        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("Unhealthy", await response.Content.ReadAsStringAsync());
    }

    private sealed class SwitchableApp(TicketTestDatabase database) : WebApplicationFactory<Ticket>
    {
        private static readonly string Missing =
            Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}", "missing.db");

        public volatile bool Broken;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<HelpDeskDbContext>();
                services.AddScoped(_ => Broken
                    ? new HelpDeskDbContext(new DbContextOptionsBuilder<HelpDeskDbContext>()
                        .UseSqlite($"Data Source={Missing};Mode=ReadOnly").Options)
                    : database.CreateContext());
            });
        }
    }
}
