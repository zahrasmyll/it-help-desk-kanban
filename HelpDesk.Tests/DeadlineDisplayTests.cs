using HelpDesk.Web.Domain;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HelpDesk.Tests;

// Review of PR #13: the "older ticket" note must appear only when there is no deadline.
public sealed class DeadlineDisplayTests : IDisposable
{
    private const string OlderTicketNote = "Creation time unavailable for this older ticket.";
    private readonly TicketTestDatabase _database = new();
    private readonly WebApplicationFactory<Ticket> _app;
    private readonly HttpClient _client;

    public DeadlineDisplayTests()
    {
        _app = _database.CreateApp();
        _client = _app.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
    }

    private Guid Add()
    {
        using var db = _database.CreateContext();
        var ticket = Ticket.Create("Wi-Fi", "No signal", "Network", priority: TicketPriority.High);
        db.Tickets.Add(ticket);
        db.SaveChanges();
        return ticket.Id;
    }

    [Fact]
    public async Task NewTicket_ShowsItsDeadlineWithoutTheOlderTicketNote()
    {
        var html = await _client.GetStringAsync($"/Tickets/Details/{Add()}");

        Assert.Contains("Due ", html);
        Assert.DoesNotContain(OlderTicketNote, html);
    }

    [Fact]
    public async Task TicketWithoutCreationTime_ShowsTheNoteAndNoDeadline()
    {
        // Tickets from before HD-08 have no creation event (step 0).
        var id = Add();
        using (var connection = _database.OpenConnection())
        using (var command = connection.CreateCommand())
        {
            command.CommandText = "DELETE FROM TicketEvents WHERE TicketId = $id AND Step = 0";
            command.Parameters.AddWithValue("$id", id);
            Assert.Equal(1, command.ExecuteNonQuery());
        }

        var html = await _client.GetStringAsync($"/Tickets/Details/{id}");

        Assert.Contains(OlderTicketNote, html);
        Assert.DoesNotContain("Due ", html);
    }

    public void Dispose()
    {
        _client.Dispose();
        _app.Dispose();
        _database.Dispose();
    }
}
