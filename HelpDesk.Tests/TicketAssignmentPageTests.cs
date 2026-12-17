using System.Net;
using System.Text.RegularExpressions;
using HelpDesk.Web.Domain;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HelpDesk.Tests;

public sealed class TicketAssignmentPageTests : IDisposable
{
    private readonly TicketTestDatabase _database = new();
    private readonly WebApplicationFactory<Ticket> _app;
    private readonly HttpClient _client;
    private readonly Guid _id;

    public TicketAssignmentPageTests()
    {
        _app = _database.CreateApp();
        _client = _app.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        using var db = _database.CreateContext();
        var ticket = Ticket.Create("Wi-Fi", "No signal", "Network");
        db.Tickets.Add(ticket);
        db.SaveChanges();
        _id = ticket.Id;
    }

    [Fact]
    public async Task Assign_SavesOnlyTheSelectedTicket_AndDisplaysTheNameAfterReload()
    {
        var other = Ticket.Create("Mouse", "No response", "Hardware");
        using (var db = _database.CreateContext())
        {
            db.Tickets.Add(other);
            db.SaveChanges();
        }

        var details = $"/Tickets/Details/{_id}";
        var before = await _client.GetStringAsync(details);
        Assert.Contains("Unassigned", before);
        Assert.Contains("name=\"StaffName\"", before);

        using var response = await PostAssignment(_id, "Ada Kaya");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(details, response.Headers.Location?.OriginalString);

        // All requests and contexts use separate connections to the same SQLite file.
        using (var connection = _database.OpenConnection())
        using (var command = connection.CreateCommand())
        {
            command.CommandText = "SELECT AssignedStaff FROM Tickets WHERE Id = $id";
            command.Parameters.AddWithValue("$id", _id);
            Assert.Equal("Ada Kaya", command.ExecuteScalar());
        }

        var html = await _client.GetStringAsync(details);
        Assert.Contains("Assigned staff", html);
        Assert.Contains("Ada Kaya", html);
        Assert.Contains("Wi-Fi", html);
        Assert.DoesNotContain("Ada Kaya", await _client.GetStringAsync($"/Tickets/Details/{other.Id}"));

        using var fresh = _database.CreateContext();
        Assert.Equal(2, fresh.Tickets.Count());
        Assert.Null(fresh.Tickets.Single(t => t.Id == other.Id).AssignedStaff);
        var saved = fresh.Tickets.Single(t => t.Id == _id);
        Assert.Equal(("Ada Kaya", TicketStatus.Open, "Wi-Fi", "No signal", "Network"),
            (saved.AssignedStaff, saved.Status, saved.Subject, saved.Description, saved.Category));
    }

    [Fact]
    public async Task Assign_MissingTicket_ReturnsNotFoundAndPreservesExistingTicket()
    {
        using var result = await PostAssignment(Guid.NewGuid(), "Ada Kaya");
        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);

        using var db = _database.CreateContext();
        var ticket = Assert.Single(db.Tickets);
        Assert.Equal(_id, ticket.Id);
        Assert.Null(ticket.AssignedStaff);
    }

    private async Task<HttpResponseMessage> PostAssignment(Guid target, string name)
    {
        // Take a genuine antiforgery token from an open ticket, even for a stale URL.
        var html = await _client.GetStringAsync($"/Tickets/Details/{_id}");
        var token = Regex.Match(html, @"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""");
        Assert.True(token.Success, "Expected a protected assignment form on the ticket details page.");
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups[1].Value),
            ["StaffName"] = name
        });
        return await _client.PostAsync($"/Tickets/Details/{target}?handler=Assign", form);
    }

    public void Dispose()
    {
        _client.Dispose();
        _app.Dispose();
        _database.Dispose();
    }
}
