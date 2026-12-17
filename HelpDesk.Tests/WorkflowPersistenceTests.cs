using HelpDesk.Web.Data;
using HelpDesk.Web.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Tests;

public class WorkflowPersistenceTests
{
    [Fact]
    public async Task FreshContextRestoresTimesHistoryAndResolution()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<HelpDeskDbContext>().UseSqlite(connection).Options;
        var start = new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.FromHours(3));
        var ticket = Ticket.Create("Wi-Fi", "No signal", "Network", start);
        await using (var db = new HelpDeskDbContext(options))
        {
            await db.Database.EnsureCreatedAsync();
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();
            ticket.Change(TicketStatus.InProgress, TicketRole.Staff, start.AddHours(1));
            ticket.Change(TicketStatus.Resolved, TicketRole.Staff, start.AddHours(3), "  Checked switch  ");
            await db.SaveChangesAsync();
        }
        await using var next = new HelpDeskDbContext(options);
        var saved = await next.Tickets.AsNoTracking().SingleAsync();
        Assert.Equal(ticket.Id, saved.Id);
        Assert.Equal(3, saved.History.Count);
        Assert.Equal(start.ToUniversalTime(), saved.CreatedUtc);
        Assert.Equal(TimeSpan.Zero, saved.CreatedUtc!.Value.Offset);
        Assert.Equal(start.AddHours(1), saved.FirstResponseUtc);
        Assert.Equal("Checked switch", saved.Resolution);
        Assert.Equal(start.AddHours(3), saved.ResolvedUtc);
        Assert.Equal(TicketStatus.Resolved, saved.Status);
    }
}
