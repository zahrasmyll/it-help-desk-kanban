using System.Net;
using System.Text.RegularExpressions;
using HelpDesk.Web.Domain;
using HelpDesk.Web.Pages.Tickets;
using Microsoft.AspNetCore.Mvc.RazorPages;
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

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Assign_BlankName_ShowsErrorAndKeepsTheSavedName(string name)
    {
        using (var db = _database.CreateContext())
        {
            db.Tickets.Single().AssignTo("Ece Demir");
            db.SaveChanges();
        }

        using var response = await PostAssignment(_id, name);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Staff name is required.", html);
        Assert.Contains("Ece Demir", html);
        CheckOriginalTicket(TicketStatus.Open, "Ece Demir");
    }

    [Fact]
    public async Task Assign_ClosedTicket_RejectsDirectPostAndKeepsAssignment()
    {
        // The form can be submitted after someone else closes the ticket.
        var token = await ReadToken();
        using (var db = _database.CreateContext())
        {
            var ticket = db.Tickets.Single();
            ticket.AssignTo("Ece Demir");
            db.Entry(ticket).Property(t => t.Status).CurrentValue = TicketStatus.Closed;
            db.SaveChanges();
        }

        using var result = await PostAssignment(_id, "Ada Kaya", token);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        var html = await result.Content.ReadAsStringAsync();
        Assert.Contains("Only open tickets can be assigned.", html);
        Assert.DoesNotContain("name=\"StaffName\"", html);
        CheckOriginalTicket(TicketStatus.Closed, "Ece Demir");
    }

    [Fact]
    public async Task Assign_ClosedAfterLookup_DoesNotSaveAStaleAssignment()
    {
        using var first = _database.CreateContext();
        await first.Tickets.FindAsync(_id);
        using (var second = _database.CreateContext())
        {
            var ticket = second.Tickets.Single();
            second.Entry(ticket).Property(t => t.Status).CurrentValue = TicketStatus.Closed;
            second.SaveChanges();
        }

        var page = new DetailsModel(first) { StaffName = "Ada Kaya" };
        Assert.IsType<PageResult>(await page.OnPostAssignAsync(_id));
        Assert.False(page.ModelState.IsValid);
        Assert.Equal(TicketStatus.Closed, page.SupportTicket!.Status);
        CheckOriginalTicket(TicketStatus.Closed, null);
    }

    private void CheckOriginalTicket(TicketStatus status, string? staff)
    {
        using var db = _database.CreateContext();
        var saved = Assert.Single(db.Tickets);
        Assert.Equal((_id, status, staff, "Wi-Fi", "No signal", "Network"),
            (saved.Id, saved.Status, saved.AssignedStaff, saved.Subject, saved.Description, saved.Category));
    }

    private async Task<string> ReadToken()
    {
        var html = await _client.GetStringAsync($"/Tickets/Details/{_id}");
        var token = Regex.Match(html, @"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""");
        Assert.True(token.Success, "Expected a protected assignment form on the ticket details page.");
        return WebUtility.HtmlDecode(token.Groups[1].Value);
    }

    private async Task<HttpResponseMessage> PostAssignment(Guid target, string name, string? token = null)
    {
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token ?? await ReadToken(),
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
