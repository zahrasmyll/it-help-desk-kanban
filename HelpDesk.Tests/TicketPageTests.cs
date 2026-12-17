using System;
using System.Linq;
using System.Threading.Tasks;
using HelpDesk.Web.Data;
using HelpDesk.Web.Pages.Tickets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HelpDesk.Tests;

public class TicketPageTests
{
    [Fact]
    public async Task ValidSubmission_SavesTicketAndRedirectsToDetails()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<HelpDeskDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new HelpDeskDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var page = new CreateModel(db)
        {
            Input = new CreateModel.TicketForm
            {
                Subject = "Wi-Fi issue",
                Description = "Cannot connect to Wi-Fi",
                Category = "Network"
            }
        };

        var result = await page.OnPostAsync();

        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal("./Details", redirect.PageName);

        db.ChangeTracker.Clear();
        var saved = await db.Tickets.SingleAsync();

        Assert.Equal("Wi-Fi issue", saved.Subject);
        Assert.Equal(saved.Id, Assert.IsType<Guid>(redirect.RouteValues!["id"]));
    }
    [Fact]
public async Task WhitespaceSubject_DoesNotCreateTicket()
{
    using var connection = new SqliteConnection("Data Source=:memory:");
    connection.Open();

    var options = new DbContextOptionsBuilder<HelpDeskDbContext>()
        .UseSqlite(connection)
        .Options;

    await using var db = new HelpDeskDbContext(options);
    await db.Database.EnsureCreatedAsync();

    var page = new CreateModel(db)
    {
        Input = new CreateModel.TicketForm
        {
            Subject = "   ",
            Description = "Cannot connect to Wi-Fi",
            Category = "Network"
        }
    };

    var result = await page.OnPostAsync();

    Assert.IsType<Microsoft.AspNetCore.Mvc.RazorPages.PageResult>(result);
    Assert.False(page.ModelState.IsValid);
    Assert.Equal(0, await db.Tickets.CountAsync());
}

    [Fact]
    public async Task InvalidCategory_ShowsErrorAndDoesNotCreateTicket()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<HelpDeskDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new HelpDeskDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var page = new CreateModel(db)
        {
            Input = new CreateModel.TicketForm
            {
                Subject = "Wi-Fi issue",
                Description = "Cannot connect to Wi-Fi",
                Category = "Printer"
            }
        };

        var result = await page.OnPostAsync();

        Assert.IsType<Microsoft.AspNetCore.Mvc.RazorPages.PageResult>(result);
        Assert.True(page.ModelState.ContainsKey("Input.Category"));
        Assert.Equal(0, await db.Tickets.CountAsync());
    }
}