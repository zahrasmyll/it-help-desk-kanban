using System.Net;
using HelpDesk.Web.Data;
using HelpDesk.Web.Domain;
using HelpDesk.Web.Pages.Tickets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HelpDesk.Tests;

public class WorkflowPageTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
    private class Clock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class TestHost(string name) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = name;
        public string ApplicationName { get; set; } = "Test";
        public string ContentRootPath { get; set; } = ".";
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; }
            = new Microsoft.Extensions.FileProviders.NullFileProvider();
    }

    private static DetailsModel Page(HelpDeskDbContext db, IServiceProvider services, IPAddress remote)
    {
        var context = new DefaultHttpContext { RequestServices = services };
        context.Connection.RemoteIpAddress = remote;
        var page = new DetailsModel(db) { PageContext = new PageContext { HttpContext = context } };
        return page;
    }

    private static ServiceProvider Services(string environment = "Development") =>
        new ServiceCollection().AddSingleton<IHostEnvironment>(new TestHost(environment))
            .AddSingleton<TimeProvider>(new Clock()).BuildServiceProvider();

    [Fact]
    public async Task LegacyDatabaseCanRestartTwiceAndChangeWithoutInventingADeadline()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<HelpDeskDbContext>().UseSqlite(connection).Options;
        var id = Guid.NewGuid();
        await using var db = new HelpDeskDbContext(options);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE Tickets (Id TEXT PRIMARY KEY, Status TEXT, Category TEXT,
                Subject TEXT, Description TEXT, AssignedStaff TEXT);
            """);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO Tickets VALUES ({id}, 'Open', 'Network', 'Wi-Fi', 'No signal', 'Pat')
            """);
        db.EnsureWorkflowSchema();
        using var services = Services();
        var page = Page(db, services, IPAddress.Loopback);
        Assert.IsType<RedirectToPageResult>(await page.OnPostChangeAsync(
            id, TicketStatus.InProgress, TicketRole.Staff, 0, null));

        await using var fresh = new HelpDeskDbContext(options);
        fresh.EnsureWorkflowSchema();
        var saved = await fresh.Tickets.SingleAsync();
        Assert.Equal(TicketStatus.InProgress, saved.Status);
        Assert.Equal(Now, saved.FirstResponseUtc);
        Assert.Equal(ResponseState.Unknown, saved.ResponseAt(Now));
        Assert.Equal("Pat", await fresh.Database.SqlQueryRaw<string>(
            "SELECT AssignedStaff AS Value FROM Tickets").SingleAsync());
    }

    [Fact]
    public async Task StaleFormAndBlankResolutionLeaveStoredTicketAlone()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<HelpDeskDbContext>().UseSqlite(connection).Options;
        await using var db = new HelpDeskDbContext(options);
        await db.Database.EnsureCreatedAsync();
        var ticket = Ticket.Create("Printer", "Paper jam", "Hardware", Now);
        db.Add(ticket);
        await db.SaveChangesAsync();
        using var services = Services();
        var page = Page(db, services, IPAddress.Loopback);
        Assert.IsType<NotFoundResult>(await page.OnPostChangeAsync(
            Guid.NewGuid(), TicketStatus.InProgress, TicketRole.Staff, 1, null));
        Assert.IsType<RedirectToPageResult>(await page.OnPostChangeAsync(
            ticket.Id, TicketStatus.InProgress, TicketRole.Staff, 1, null));
        foreach (var (version, text) in new[] { (1, "Stale"), (2, "  ") })
        {
            var bad = Page(db, services, IPAddress.Loopback);
            Assert.IsType<PageResult>(await bad.OnPostChangeAsync(
                ticket.Id, TicketStatus.Resolved, TicketRole.Staff, version, text));
            Assert.False(bad.ModelState.IsValid);
        }
        var saved = await db.Tickets.AsNoTracking().SingleAsync();
        Assert.Equal(2, saved.History.Count);
        Assert.Equal(TicketStatus.InProgress, saved.Status);
        Assert.Null(saved.Resolution);
    }

    [Theory]
    [InlineData("Production", "127.0.0.1")]
    [InlineData("Development", "192.0.2.1")]
    public async Task PostedRoleDoesNotEnableRemoteOrProductionWrites(string environment, string address)
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<HelpDeskDbContext>().UseSqlite(connection).Options;
        await using var db = new HelpDeskDbContext(options);
        await db.Database.EnsureCreatedAsync();
        var ticket = Ticket.Create("Printer", "Paper jam", "Hardware", Now);
        db.Add(ticket);
        await db.SaveChangesAsync();
        using var services = Services(environment);
        var page = Page(db, services, IPAddress.Parse(address));
        var result = await page.OnPostChangeAsync(ticket.Id, TicketStatus.InProgress, TicketRole.Staff, 1, null);
        Assert.Equal(403, Assert.IsType<StatusCodeResult>(result).StatusCode);
        Assert.Equal(TicketStatus.Open, (await db.Tickets.AsNoTracking().SingleAsync()).Status);
    }
}
