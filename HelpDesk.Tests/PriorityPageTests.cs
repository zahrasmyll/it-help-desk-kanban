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

// HD-11: priority on the create form, the details page and the dashboard.
public class PriorityPageTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly HelpDeskDbContext _db;

    public PriorityPageTests()
    {
        _connection.Open();
        _db = new HelpDeskDbContext(new DbContextOptionsBuilder<HelpDeskDbContext>()
            .UseSqlite(_connection).Options);
        _db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    private sealed class Clock : TimeProvider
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

    private DetailsModel Details(string environment, IPAddress remote)
    {
        var services = new ServiceCollection()
            .AddSingleton<IHostEnvironment>(new TestHost(environment))
            .AddSingleton<TimeProvider>(new Clock())
            .BuildServiceProvider();
        var context = new DefaultHttpContext { RequestServices = services };
        context.Connection.RemoteIpAddress = remote;
        return new DetailsModel(_db) { PageContext = new PageContext { HttpContext = context } };
    }

    private Ticket Add(string subject, DateTimeOffset created, TicketPriority priority)
    {
        var ticket = Ticket.Create(subject, "Synthetic", "Network", created, priority);
        _db.Tickets.Add(ticket);
        _db.SaveChanges();
        _db.ChangeTracker.Clear();
        return ticket;
    }

    [Fact]
    public async Task CreateForm_StoresTheSelectedPriority()
    {
        var page = new CreateModel(_db)
        {
            Input = new CreateModel.TicketForm
            {
                Subject = "Server down", Description = "No response", Category = "Network",
                Priority = TicketPriority.High
            }
        };

        Assert.IsType<RedirectToPageResult>(await page.OnPostAsync());

        _db.ChangeTracker.Clear();
        Assert.Equal(TicketPriority.High, (await _db.Tickets.SingleAsync()).Priority);
    }

    [Fact]
    public async Task CreateForm_RejectsAnUnknownPriorityAndStoresNothing()
    {
        var page = new CreateModel(_db)
        {
            Input = new CreateModel.TicketForm
            {
                Subject = "Server down", Description = "No response", Category = "Network",
                Priority = (TicketPriority)99
            }
        };

        Assert.IsType<PageResult>(await page.OnPostAsync());

        Assert.True(page.ModelState.ContainsKey("Input.Priority"));
        Assert.Empty(_db.Tickets);
    }

    [Fact]
    public async Task Dashboard_ListsEscalatedTicketsHighPriorityFirst()
    {
        var medium = Add("Mail bounce", Now.AddHours(-30), TicketPriority.Medium);
        var high = Add("Server down", Now.AddHours(-5), TicketPriority.High);
        Add("Printer jam", Now.AddHours(-30), TicketPriority.Low); // due in 72 hours

        var page = new DashboardModel(_db, new Clock());
        await page.OnGetAsync();

        Assert.Equal([high.Id, medium.Id], page.EscalatedTickets.Select(t => t.Id));
    }

    [Fact]
    public async Task Details_StaffCanRaisePriorityInTheLocalDemo()
    {
        var ticket = Add("Printer jam", Now, TicketPriority.Low);

        var result = await Details("Development", IPAddress.Loopback)
            .OnPostPriorityAsync(ticket.Id, TicketPriority.High, TicketRole.Staff);

        Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal(TicketPriority.High, (await _db.Tickets.AsNoTracking().SingleAsync()).Priority);
    }

    [Fact]
    public async Task Details_RejectedPriorityChangeLeavesTicketAlone()
    {
        var ticket = Add("Printer jam", Now, TicketPriority.Low);

        var page = Details("Development", IPAddress.Loopback);
        var result = await page.OnPostPriorityAsync(ticket.Id, TicketPriority.High, TicketRole.Requester);

        Assert.IsType<PageResult>(result);
        Assert.False(page.ModelState.IsValid);
        Assert.Equal(TicketPriority.Low, (await _db.Tickets.AsNoTracking().SingleAsync()).Priority);
    }

    [Theory]
    [InlineData("Production", "127.0.0.1")]
    [InlineData("Development", "192.0.2.1")]
    public async Task Details_PriorityChangeIsForbiddenOutsideTheLocalDemo(string environment, string address)
    {
        var ticket = Add("Printer jam", Now, TicketPriority.Low);

        var result = await Details(environment, IPAddress.Parse(address))
            .OnPostPriorityAsync(ticket.Id, TicketPriority.High, TicketRole.Staff);

        Assert.Equal(403, Assert.IsType<StatusCodeResult>(result).StatusCode);
        Assert.Equal(TicketPriority.Low, (await _db.Tickets.AsNoTracking().SingleAsync()).Priority);
    }
}
