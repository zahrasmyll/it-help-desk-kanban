using System.Threading.Tasks;
using HelpDesk.Web.Data;
using HelpDesk.Web.Domain;
using HelpDesk.Web.Pages.Tickets;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HelpDesk.Tests;

public class DashboardPageTests
{
    private static async Task<(SqliteConnection Connection, HelpDeskDbContext Db)> CreateDatabaseAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<HelpDeskDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new HelpDeskDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.Tickets.Add(Ticket.Create("Wi-Fi issue", "Cannot connect to Wi-Fi", "Network"));
        db.Tickets.Add(Ticket.Create("VPN down", "VPN does not connect", "Network"));
        db.Tickets.Add(Ticket.Create("Broken mouse", "Mouse does not work", "Hardware"));
        await db.SaveChangesAsync();

        return (connection, db);
    }

    [Fact]
    public async Task Dashboard_CountsTicketsPerStatus_IncludingZero()
    {
        var (connection, db) = await CreateDatabaseAsync();
        using var _ = connection;
        await using var __ = db;

        var page = new DashboardModel(db);
        await page.OnGetAsync();

        Assert.Equal(3, page.StatusCounts[TicketStatus.Open]);
        Assert.Equal(0, page.StatusCounts[TicketStatus.Closed]);
    }

    [Fact]
    public async Task Dashboard_CountsTicketsPerCategory_IncludingZero()
    {
        var (connection, db) = await CreateDatabaseAsync();
        using var _ = connection;
        await using var __ = db;

        var page = new DashboardModel(db);
        await page.OnGetAsync();

        Assert.Equal(2, page.CategoryCounts["Network"]);
        Assert.Equal(1, page.CategoryCounts["Hardware"]);
        Assert.Equal(0, page.CategoryCounts["Account"]);
        Assert.Equal(0, page.CategoryCounts["Software"]);
    }

    [Fact]
    public async Task Dashboard_WithoutFilter_ListsAllTickets()
    {
        var (connection, db) = await CreateDatabaseAsync();
        using var _ = connection;
        await using var __ = db;

        var page = new DashboardModel(db);
        await page.OnGetAsync();

        Assert.Equal(3, page.Tickets.Count);
    }

    [Fact]
    public async Task Dashboard_FiltersByCategory()
    {
        var (connection, db) = await CreateDatabaseAsync();
        using var _ = connection;
        await using var __ = db;

        var page = new DashboardModel(db) { Category = "Network" };
        await page.OnGetAsync();

        Assert.Equal(2, page.Tickets.Count);
        Assert.All(page.Tickets, ticket => Assert.Equal("Network", ticket.Category));
    }

    [Fact]
    public async Task Dashboard_FiltersByStatusAndCategory()
    {
        var (connection, db) = await CreateDatabaseAsync();
        using var _ = connection;
        await using var __ = db;

        var closedNetwork = new DashboardModel(db)
        {
            Status = TicketStatus.Closed,
            Category = "Network"
        };
        await closedNetwork.OnGetAsync();

        var openHardware = new DashboardModel(db)
        {
            Status = TicketStatus.Open,
            Category = "Hardware"
        };
        await openHardware.OnGetAsync();

        Assert.Empty(closedNetwork.Tickets);
        Assert.Single(openHardware.Tickets);
    }
}
