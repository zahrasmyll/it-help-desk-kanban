using HelpDesk.Web.Data;
using HelpDesk.Web.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Web.Pages.Tickets;

public class DashboardModel : PageModel
{
    private readonly HelpDeskDbContext _db;
    private readonly TimeProvider _clock;

    public DashboardModel(HelpDeskDbContext db, TimeProvider? clock = null)
    {
        _db = db;
        _clock = clock ?? TimeProvider.System;
    }

    public IReadOnlyList<Ticket> EscalatedTickets { get; private set; } = new List<Ticket>();

    public IReadOnlyDictionary<TicketStatus, int> StatusCounts { get; private set; } =
        new Dictionary<TicketStatus, int>();

    public IReadOnlyDictionary<string, int> CategoryCounts { get; private set; } =
        new Dictionary<string, int>();

    public IReadOnlyList<Ticket> Tickets { get; private set; } = new List<Ticket>();

    [BindProperty(SupportsGet = true)]
    public TicketStatus? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    public async Task OnGetAsync()
    {
        var tickets = await _db.Tickets
            .AsNoTracking()
            .ToListAsync();

        StatusCounts = Enum.GetValues<TicketStatus>()
            .ToDictionary(
                status => status,
                status => tickets.Count(ticket => ticket.Status == status));

        CategoryCounts = Ticket.Categories
            .ToDictionary(
                category => category,
                category => tickets.Count(ticket => ticket.Category == category));

        EscalatedTickets = Ticket.EscalationQueue(tickets, _clock.GetUtcNow());

        Tickets = tickets
            .Where(ticket => Status is null || ticket.Status == Status)
            .Where(ticket => string.IsNullOrEmpty(Category) || ticket.Category == Category)
            .OrderBy(ticket => ticket.Subject)
            .ToList();
    }
}
